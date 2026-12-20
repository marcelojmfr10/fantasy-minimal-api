using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace Fantasy.Api.Common.Endpoints;

/// <summary>Excepción a <see cref="ApiGroupExtensions.MapApiGroup"/>: el endpoint valida él mismo al dueño.</summary>
public sealed class OwnerWriteMetadata;

public static class ApiGroupExtensions
{
    /// <summary>
    /// Grupo /api/{name}: exige token y, para todo lo que no sea lectura, rol Admin
    /// (salvo los endpoints marcados con <see cref="OwnerWrite{T}"/>).
    /// </summary>
    public static RouteGroupBuilder MapApiGroup(this IEndpointRouteBuilder app, string name)
    {
        var group = app.MapGroup($"/api/{name}").WithTags(name).RequireAuthorization();
        group.AddValidation();

        ((IEndpointConventionBuilder)group).Finally(endpoint =>
        {
            var methods = endpoint.Metadata.OfType<HttpMethodMetadata>().LastOrDefault()?.HttpMethods ?? [];
            var isRead = methods.All(x => HttpMethods.IsGet(x) || HttpMethods.IsHead(x) || HttpMethods.IsOptions(x));
            if (!isRead && !endpoint.Metadata.OfType<OwnerWriteMetadata>().Any())
            {
                endpoint.Metadata.Add(new AuthorizeAttribute(Policies.Admin));
            }
        });

        return group;
    }

    public static T OwnerWrite<T>(this T builder) where T : IEndpointConventionBuilder =>
        builder.WithMetadata(new OwnerWriteMetadata());

    /// <summary>Aplica las DataAnnotations de entidades y DTOs, como hacía [ApiController].</summary>
    public static void AddValidation(this RouteGroupBuilder group) => group.AddEndpointFilter(async (context, next) =>
    {
        foreach (var argument in context.Arguments)
        {
            if (argument?.GetType().Assembly != typeof(PaginationDTO).Assembly)
            {
                continue;
            }

            var errors = new List<ValidationResult>();
            if (!Validator.TryValidateObject(argument, new ValidationContext(argument), errors, validateAllProperties: true))
            {
                return Results.ValidationProblem(errors
                    .GroupBy(x => x.MemberNames.FirstOrDefault() ?? string.Empty)
                    .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage ?? string.Empty).ToArray()));
            }
        }

        return await next(context);
    });
}
