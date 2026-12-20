namespace Fantasy.Api.Features.Predictions;

/// <summary>Solo el dueño, activo en el grupo y hasta 10 minutos antes del partido.</summary>
public static class Update
{
    public static async Task<IResult> Handle(PredictionDTO model, ClaimsPrincipal caller, DataContext db)
    {
        // Un pronóstico ajeno se trata como inexistente.
        var email = caller.Email();
        var prediction = await db.Predictions
            .Include(x => x.Match)
            .FirstOrDefaultAsync(x => x.Id == model.Id && x.User.Email == email);
        if (prediction == null)
        {
            return ApiResults.BadRequest("ERR016");
        }

        var match = prediction.Match;
        if (match.GoalsLocal != null || match.GoalsVisitor != null || (match.Date - DateTime.UtcNow).TotalMinutes <= 10)
        {
            return ApiResults.BadRequest("ERR018");
        }

        var isActiveMember = await db.UserGroups.AnyAsync(x =>
            x.GroupId == prediction.GroupId && x.UserId == prediction.UserId && x.IsActive);
        if (!isActiveMember)
        {
            return ApiResults.BadRequest("ERR019");
        }

        prediction.GoalsLocal = model.GoalsLocal;
        prediction.GoalsVisitor = model.GoalsVisitor;
        return await db.SaveAndReturnAsync(prediction);
    }
}
