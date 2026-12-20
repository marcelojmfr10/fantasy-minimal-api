namespace Fantasy.Api.Features.Teams;

public static class GetPaginated
{
    public static async Task<IResult> Handle(Paging paging, DataContext db) => Results.Ok(await Filter(db, paging)
        .AsNoTracking()
        .Include(x => x.Country)
        .OrderBy(x => x.Name)
        .Paginate(paging)
        .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await Filter(db, paging).CountAsync());

    // El filtro es por país.
    private static IQueryable<Team> Filter(DataContext db, PaginationDTO paging) =>
        string.IsNullOrWhiteSpace(paging.Filter)
            ? db.Teams
            : db.Teams.Where(x => x.Country!.Name.Contains(paging.Filter));
}
