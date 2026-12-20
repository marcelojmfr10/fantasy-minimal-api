namespace Fantasy.Api.Features.Tournaments;

public class TournamentsEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapApiGroup("tournaments");
        group.MapCrud<Tournament>(getById: false);
        group.MapGet("{id:int}", GetById.Handle);
        group.MapGet("combo", GetCombo.Handle);
        group.MapGet("paginated", GetPaginated.Handle);
        group.MapGet("totalRecordsPaginated", GetPaginated.TotalRecords);
        group.MapPost("full", Create.Handle);
        group.MapPut("full", Update.Handle);
    }
}
