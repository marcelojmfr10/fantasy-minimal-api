namespace Fantasy.Api.Features.Countries;

public static class GetPaginated
{
    public static async Task<IResult> Handle(Paging paging, DataContext db) => Results.Ok(await db.Countries
        .AsNoTracking()
        .Filter(paging)
        .OrderBy(x => x.Name)
        .Paginate(paging)
        .SelectWithTeamIds()
        .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await db.Countries.Filter(paging).CountAsync());
}
