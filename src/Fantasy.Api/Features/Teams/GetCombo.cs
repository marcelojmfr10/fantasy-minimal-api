namespace Fantasy.Api.Features.Teams;

public static class GetCombo
{
    public static async Task<IResult> Handle(int countryId, DataContext db) => Results.Ok(await db.Teams
        .AsNoTracking()
        .Where(x => x.CountryId == countryId)
        .OrderBy(x => x.Name)
        .ToListAsync());
}
