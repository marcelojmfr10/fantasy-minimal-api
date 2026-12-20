namespace Fantasy.Api.Features.Matches;

public static class Delete
{
    public static async Task<IResult> Handle(int id, DataContext db, IRealtimeNotifier notifier)
    {
        // El torneo hay que leerlo antes de borrar el partido.
        var tournamentId = await db.Matches.Where(x => x.Id == id).Select(x => (int?)x.TournamentId).FirstOrDefaultAsync();
        var result = await CrudEndpoints.DeleteAsync<Match>(id, db);
        if (result is IStatusCodeHttpResult { StatusCode: StatusCodes.Status204NoContent } && tournamentId != null)
        {
            await notifier.MatchChangedAsync(tournamentId.Value, id);
        }
        return result;
    }
}
