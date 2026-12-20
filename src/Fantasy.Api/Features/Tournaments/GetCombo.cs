namespace Fantasy.Api.Features.Tournaments;

public static class GetCombo
{
    public static async Task<IResult> Handle(DataContext db) => Results.Ok(await db.Tournaments
        .AsNoTracking()
        .Where(x => x.IsActive)
        .OrderBy(x => x.Name)
        .ToListAsync());
}
