namespace Fantasy.Api.Features.UserGroups;

public class UserGroupsEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapApiGroup("userGroups");
        group.MapCrud<UserGroup>(getById: false);
        group.MapGet("{id:int}", GetById.Handle);
        group.MapGet("{groupId:int}/{email}", GetByEmail.Handle);
        group.MapGet("paginated", GetPaginated.Handle);
        group.MapGet("totalRecordsPaginated", GetPaginated.TotalRecords);

        // Cualquiera puede unirse con el código; gestionar miembros solo el admin del grupo (o un Admin).
        group.MapPost("join", Join.Handle).OwnerWrite();
        group.MapPost("full", Create.Handle).OwnerWrite();
        group.MapPut("full", Update.Handle).OwnerWrite();
    }
}
