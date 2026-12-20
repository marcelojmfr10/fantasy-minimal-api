namespace Fantasy.Api.Features.Predictions;

public static class GetAllPredictions
{
    public static async Task<IResult> Handle(Paging paging, DataContext db) => Results.Ok(await Filter(db, paging)
        .AsNoTracking()
        .IncludeMatchTeams()
        .Include(x => x.User)
        .OrderBy(x => x.User.FirstName)
        .ThenBy(x => x.User.LastName)
        .Paginate(paging)
        .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await Filter(db, paging).CountAsync());

    // Id = grupo, Id2 = partido.
    private static IQueryable<Prediction> Filter(DataContext db, PaginationDTO paging) => db.Predictions
        .Where(x => x.GroupId == paging.Id && x.MatchId == paging.Id2)
        .FilterByUser(paging.Filter);
}
