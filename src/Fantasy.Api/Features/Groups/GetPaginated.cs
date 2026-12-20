namespace Fantasy.Api.Features.Groups;

public static class GetPaginated
{
    // El correo sale siempre del token: cada uno ve sus grupos.
    public static async Task<IResult> Handle(Paging paging, ClaimsPrincipal user, DataContext db) =>
        Results.Ok(await Filter(db, paging, user.Email())
            .OrderBy(x => x.Name)
            .Paginate(paging)
            .SelectForList()
            .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, ClaimsPrincipal user, DataContext db) =>
        Results.Ok(await Filter(db, paging, user.Email()).CountAsync());

    private static IQueryable<Group> Filter(DataContext db, PaginationDTO paging, string email)
    {
        var query = db.Groups.Where(x => x.Members!.Any(m => m.User.Email == email));
        return string.IsNullOrWhiteSpace(paging.Filter) ? query : query.Where(x => x.Name.Contains(paging.Filter));
    }
}
