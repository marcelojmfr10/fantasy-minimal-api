namespace Fantasy.Api.Features.Matches;

public record MatchReferences(Tournament Tournament, Team Local, Team Visitor)
{
    public static async Task<(MatchReferences? References, IResult? Error)> FindAsync(MatchDTO model, DataContext db)
    {
        var tournament = await db.Tournaments.FindAsync(model.TournamentId);
        if (tournament == null)
        {
            return (null, ApiResults.BadRequest("ERR009"));
        }

        var local = await db.Teams.FindAsync(model.LocalId);
        if (local == null)
        {
            return (null, ApiResults.BadRequest("ERR010"));
        }

        var visitor = await db.Teams.FindAsync(model.VisitorId);
        return visitor == null
            ? (null, ApiResults.BadRequest("ERR011"))
            : (new MatchReferences(tournament, local, visitor), null);
    }
}
