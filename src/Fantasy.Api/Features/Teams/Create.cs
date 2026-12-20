namespace Fantasy.Api.Features.Teams;

public static class Create
{
    public static async Task<IResult> Handle(TeamDTO model, DataContext db, IFileStorage storage)
    {
        var country = await db.Countries.FindAsync(model.CountryId);
        if (country == null)
        {
            return ApiResults.BadRequest("ERR004");
        }

        var team = new Team { Country = country, Name = model.Name, IsImageSquare = model.IsImageSquare };
        if (!string.IsNullOrEmpty(model.Image))
        {
            team.Image = await storage.SaveImageAsync(model.Image, "teams");
        }

        db.Add(team);
        return await db.SaveAndReturnAsync(team);
    }
}
