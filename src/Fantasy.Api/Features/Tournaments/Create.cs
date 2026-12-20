namespace Fantasy.Api.Features.Tournaments;

public static class Create
{
    public static async Task<IResult> Handle(TournamentDTO model, DataContext db, IFileStorage storage)
    {
        var tournament = new Tournament
        {
            IsActive = model.IsActive,
            Name = model.Name,
            Remarks = model.Remarks,
            TournamentTeams = []
        };
        if (!string.IsNullOrEmpty(model.Image))
        {
            tournament.Image = await storage.SaveImageAsync(model.Image, "tournaments");
        }

        db.Add(tournament);
        return await db.SaveAndReturnAsync(tournament);
    }
}
