namespace Fantasy.Api.Features.TournamentTeams;

public static class Create
{
    public static async Task<IResult> Handle(TournamentTeamDTO model, DataContext db)
    {
        var tournament = await db.Tournaments.FindAsync(model.TournamentId);
        if (tournament == null)
        {
            return ApiResults.BadRequest("ERR009");
        }

        var team = await db.Teams.FindAsync(model.TeamId);
        if (team == null)
        {
            return ApiResults.BadRequest("ERR005");
        }

        var tournamentTeam = new TournamentTeam { Tournament = tournament, Team = team };
        db.Add(tournamentTeam);
        return await db.SaveAndReturnAsync(tournamentTeam);
    }
}
