namespace Fantasy.Api.Features.Tournaments;

public static class Update
{
    public static async Task<IResult> Handle(TournamentDTO model, DataContext db, IFileStorage storage)
    {
        var tournament = await db.Tournaments.FindAsync(model.Id);
        if (tournament == null)
        {
            return ApiResults.BadRequest("ERR009");
        }

        if (!string.IsNullOrEmpty(model.Image))
        {
            tournament.Image = await storage.SaveImageAsync(model.Image, "tournaments");
        }

        tournament.Name = model.Name;
        tournament.IsActive = model.IsActive;
        tournament.Remarks = model.Remarks;
        return await db.SaveAndReturnAsync(tournament);
    }
}
