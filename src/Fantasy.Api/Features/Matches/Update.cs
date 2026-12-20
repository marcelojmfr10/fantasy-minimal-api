namespace Fantasy.Api.Features.Matches;

/// <summary>Cargar ambos marcadores cierra el partido y asigna los puntos.</summary>
public static class Update
{
    public static async Task<IResult> Handle(MatchDTO model, DataContext db, IRealtimeNotifier notifier)
    {
        var match = await db.Matches.FindAsync(model.Id);
        if (match == null)
        {
            return ApiResults.BadRequest("ERR012");
        }

        var (references, error) = await MatchReferences.FindAsync(model, db);
        if (references == null)
        {
            return error!;
        }

        match.Local = references.Local;
        match.Visitor = references.Visitor;
        match.GoalsLocal = model.GoalsLocal;
        match.GoalsVisitor = model.GoalsVisitor;
        match.Date = model.Date;
        match.IsActive = model.IsActive;

        var isFinished = match.GoalsLocal != null && match.GoalsVisitor != null;
        if (isFinished)
        {
            match.IsClosed = true;
        }

        try
        {
            // Partido y puntos en una sola transacción (compatible con EnableRetryOnFailure).
            await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                await using var transaction = await db.Database.BeginTransactionAsync();
                await db.SaveChangesAsync(acceptAllChangesOnSuccess: false);
                if (isFinished)
                {
                    await AssignPointsAsync(db, match);
                }
                await transaction.CommitAsync();
                db.ChangeTracker.AcceptAllChanges();
            });
        }
        catch (Exception exception)
        {
            return ApiResults.BadRequest(exception.Message);
        }

        await notifier.MatchChangedAsync(model.TournamentId, model.Id);
        return Results.Ok(match);
    }

    // 10 puntos por marcador exacto, 0 en cualquier otro caso. Un solo UPDATE.
    private static Task<int> AssignPointsAsync(DataContext db, Match match)
    {
        var goalsLocal = match.GoalsLocal;
        var goalsVisitor = match.GoalsVisitor;

        return db.Predictions
            .Where(x => x.MatchId == match.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                x => x.Points,
                x => x.GoalsLocal == goalsLocal && x.GoalsVisitor == goalsVisitor ? 10 : 0));
    }
}
