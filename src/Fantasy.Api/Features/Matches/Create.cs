namespace Fantasy.Api.Features.Matches;

public static class Create
{
    public static async Task<IResult> Handle(MatchDTO model, DataContext db, IRealtimeNotifier notifier)
    {
        var (references, error) = await MatchReferences.FindAsync(model, db);
        if (references == null)
        {
            return error!;
        }

        var match = new Match
        {
            IsActive = model.IsActive,
            Date = model.Date,
            Tournament = references.Tournament,
            Local = references.Local,
            Visitor = references.Visitor
        };

        db.Add(match);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ApiResults.BadRequest("ERR003");
        }

        await notifier.MatchChangedAsync(model.TournamentId, match.Id);
        return Results.Ok(match);
    }
}
