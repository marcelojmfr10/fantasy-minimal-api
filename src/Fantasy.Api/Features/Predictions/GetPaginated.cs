namespace Fantasy.Api.Features.Predictions;

public static class GetPaginated
{
    public static async Task<IResult> Handle(Paging paging, ClaimsPrincipal user, DataContext db) =>
        Results.Ok(await Filter(db, paging, user.Email())
            .AsNoTracking()
            .IncludeMatchTeams()
            .OrderBy(x => x.Match.IsClosed)
            .ThenBy(x => x.Match.Date)
            .Paginate(paging)
            .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, ClaimsPrincipal user, DataContext db) =>
        Results.Ok(await Filter(db, paging, user.Email()).CountAsync());

    private static IQueryable<Prediction> Filter(DataContext db, PaginationDTO paging, string email) => db.Predictions
        .Where(x => x.GroupId == paging.Id && x.User.Email == email)
        .FilterByTeam(paging.Filter);
}
