namespace Fantasy.Api.Features.Teams;

public static class Update
{
    public static async Task<IResult> Handle(TeamDTO model, DataContext db, IFileStorage storage)
    {
        var team = await db.Teams.FindAsync(model.Id);
        if (team == null)
        {
            return ApiResults.BadRequest("ERR005");
        }

        var country = await db.Countries.FindAsync(model.CountryId);
        if (country == null)
        {
            return ApiResults.BadRequest("ERR004");
        }

        if (!string.IsNullOrEmpty(model.Image))
        {
            team.Image = await storage.SaveImageAsync(model.Image, "teams");
        }

        team.Country = country;
        team.Name = model.Name;
        team.IsImageSquare = model.IsImageSquare;
        return await db.SaveAndReturnAsync(team);
    }
}
