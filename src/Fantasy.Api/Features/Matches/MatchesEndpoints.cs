namespace Fantasy.Api.Features.Matches;

public class MatchesEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapApiGroup("matches");
        group.MapCrud<Match>(getById: false, delete: false);
        group.MapGet("{id:int}", GetById.Handle);
        group.MapDelete("{id:int}", Delete.Handle);
        group.MapGet("paginated", GetPaginated.Handle);
        group.MapGet("totalRecordsPaginated", GetPaginated.TotalRecords);
        group.MapPost("full", Create.Handle);
        group.MapPut("full", Update.Handle);
    }
}
