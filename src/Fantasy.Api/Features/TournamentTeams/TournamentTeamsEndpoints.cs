namespace Fantasy.Api.Features.TournamentTeams;

public class TournamentTeamsEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapApiGroup("tournamentTeams");
        group.MapCrud<TournamentTeam>();
        group.MapGet("combo/{tournamentId:int}", GetCombo.Handle);
        group.MapGet("paginated", GetPaginated.Handle);
        group.MapGet("totalRecordsPaginated", GetPaginated.TotalRecords);
        group.MapPost("full", Create.Handle);
    }
}
