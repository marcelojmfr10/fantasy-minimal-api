namespace Fantasy.Api.Features.Tournaments;

public static class GetById
{
    public static async Task<IResult> Handle(int id, DataContext db) =>
        await db.Tournaments
            .AsNoTracking()
            .Include(x => x.TournamentTeams!)
            .ThenInclude(x => x.Team)
            .FirstOrDefaultAsync(x => x.Id == id) is { } tournament
            ? Results.Ok(tournament)
            : ApiResults.NotFound("ERR001");
}
