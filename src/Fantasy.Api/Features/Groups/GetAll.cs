namespace Fantasy.Api.Features.Groups;

public static class GetAll
{
    public static async Task<IResult> Handle(DataContext db) => Results.Ok(await db.Groups
        .AsNoTracking()
        .Include(x => x.Admin)
        .Include(x => x.Tournament)
        .Where(x => x.IsActive)
        .OrderBy(x => x.Name)
        .ToListAsync());
}
