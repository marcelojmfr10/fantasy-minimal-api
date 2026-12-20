namespace Fantasy.Api.Features.UserGroups;

public static class GetPaginated
{
    public static async Task<IResult> Handle(Paging paging, DataContext db) => Results.Ok(await Filter(db, paging)
        .AsNoTracking()
        .Include(x => x.User)
        .OrderBy(x => x.User.FirstName)
        .ThenBy(x => x.User.LastName)
        .Paginate(paging)
        .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await Filter(db, paging).CountAsync());

    private static IQueryable<UserGroup> Filter(DataContext db, PaginationDTO paging)
    {
        var query = db.UserGroups.Where(x => x.GroupId == paging.Id);
        return string.IsNullOrWhiteSpace(paging.Filter)
            ? query
            : query.Where(x => x.User.FirstName.Contains(paging.Filter) || x.User.LastName.Contains(paging.Filter));
    }
}
