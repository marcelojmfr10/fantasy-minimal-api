namespace Fantasy.Api.Features.Countries;

public static class GetAll
{
    public static async Task<IResult> Handle(DataContext db) =>
        Results.Ok(await db.Countries.AsNoTracking().OrderBy(x => x.Name).SelectWithTeamIds().ToListAsync());
}
