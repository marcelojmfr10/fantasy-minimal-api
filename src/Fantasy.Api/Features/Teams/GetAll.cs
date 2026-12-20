namespace Fantasy.Api.Features.Teams;

public static class GetAll
{
    public static async Task<IResult> Handle(DataContext db) =>
        Results.Ok(await db.Teams.AsNoTracking().Include(x => x.Country).OrderBy(x => x.Name).ToListAsync());
}
