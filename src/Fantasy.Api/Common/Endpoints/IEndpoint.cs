using System.Reflection;

namespace Fantasy.Api.Common.Endpoints;

/// <summary>Cada feature registra aquí sus rutas; Program.cs las descubre solo.</summary>
public interface IEndpoint
{
    static abstract void Map(IEndpointRouteBuilder app);
}

public static class EndpointExtensions
{
    public static void MapFeatures(this IEndpointRouteBuilder app)
    {
        var features = typeof(EndpointExtensions).Assembly.GetTypes()
            .Where(x => !x.IsAbstract && x.IsAssignableTo(typeof(IEndpoint)));

        foreach (var feature in features)
        {
            feature.GetMethod(nameof(IEndpoint.Map), BindingFlags.Public | BindingFlags.Static)!.Invoke(null, [app]);
        }
    }
}
