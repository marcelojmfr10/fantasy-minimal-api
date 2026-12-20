namespace Fantasy.Api.Features.Accounts;

public static class GetUsers
{
    public static async Task<IResult> Paginated(Paging paging, DataContext db) => Results.Ok(await Filter(db, paging)
        .AsNoTracking()
        .Include(x => x.Country)
        .OrderBy(x => x.FirstName)
        .ThenBy(x => x.LastName)
        .Paginate(paging)
        .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await Filter(db, paging).CountAsync());

    private static IQueryable<User> Filter(DataContext db, PaginationDTO paging) =>
        string.IsNullOrWhiteSpace(paging.Filter)
            ? db.Users
            : db.Users.Where(x => x.FirstName.Contains(paging.Filter) || x.LastName.Contains(paging.Filter));
}
