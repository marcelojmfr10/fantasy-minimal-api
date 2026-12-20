namespace Fantasy.Api.Features.Teams;

public class TeamsEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapApiGroup("teams");
        group.MapCrud<Team>(list: false, getById: false);
        group.MapGet("", GetAll.Handle);
        group.MapGet("{id:int}", GetById.Handle);
        group.MapGet("combo/{countryId:int}", GetCombo.Handle);
        group.MapGet("paginated", GetPaginated.Handle);
        group.MapGet("totalRecordsPaginated", GetPaginated.TotalRecords);
        group.MapPost("full", Create.Handle);
        group.MapPut("full", Update.Handle);
    }
}
