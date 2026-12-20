namespace Fantasy.Api.Features.TournamentTeams;

public static class GetCombo
{
    public static async Task<IResult> Handle(int tournamentId, DataContext db) => Results.Ok(await db.TournamentTeams
        .AsNoTracking()
        .Include(x => x.Team)
        .Where(x => x.TournamentId == tournamentId)
        .OrderBy(x => x.Team.Name)
        .ToListAsync());
}
