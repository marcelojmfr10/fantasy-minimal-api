namespace Fantasy.Api.Features.Groups;

/// <summary>Crea los pronósticos vacíos que falten (miembros x partidos del torneo).</summary>
public static class CheckPredictionsForAllMatches
{
    public static async Task<IResult> Handle(int id, DataContext db)
    {
        var current = await db.Groups.Where(x => x.Id == id).Select(x => new { x.TournamentId }).FirstOrDefaultAsync();
        if (current == null)
        {
            return Results.Ok();
        }

        var userIds = await db.UserGroups.Where(x => x.GroupId == id).Select(x => x.UserId).ToListAsync();
        var matchIds = await db.Matches.Where(x => x.TournamentId == current.TournamentId).Select(x => x.Id).ToListAsync();

        // Una sola consulta con lo existente, en lugar de una por miembro y partido.
        var existing = (await db.Predictions
                .Where(x => x.GroupId == id)
                .Select(x => new { x.UserId, x.MatchId })
                .ToListAsync())
            .Select(x => (x.UserId, x.MatchId))
            .ToHashSet();

        var missing = (from userId in userIds
                       from matchId in matchIds
                       where !existing.Contains((userId, matchId))
                       select new Prediction
                       {
                           GroupId = id,
                           MatchId = matchId,
                           TournamentId = current.TournamentId,
                           UserId = userId
                       }).ToList();

        if (missing.Count == 0)
        {
            return Results.Ok();
        }

        db.AddRange(missing);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Otra petición simultánea ya las creó (índice único).
        }

        return Results.Ok();
    }
}
