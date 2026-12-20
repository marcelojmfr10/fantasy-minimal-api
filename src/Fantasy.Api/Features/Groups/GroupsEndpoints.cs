namespace Fantasy.Api.Features.Groups;

public class GroupsEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapApiGroup("groups");
        group.MapCrud<Group>(getById: false, delete: false);
        group.MapGet("all", GetAll.Handle).AllowAnonymous();
        group.MapGet("{id:int}", GetById.Handle).AllowAnonymous();
        group.MapGet("code/{code}", GetByCode.Handle);
        group.MapGet("CheckPredictionsForAllMatches/{id:int}", CheckPredictionsForAllMatches.Handle).AllowAnonymous();
        group.MapGet("paginated", GetPaginated.Handle);
        group.MapGet("totalRecordsPaginated", GetPaginated.TotalRecords);

        // Solo el administrador del grupo (o un Admin): lo valida cada handler.
        group.MapPost("full", Create.Handle).OwnerWrite();
        group.MapPut("full", Update.Handle).OwnerWrite();
        group.MapDelete("{id:int}", Delete.Handle).OwnerWrite();
    }
}
