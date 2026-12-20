namespace Fantasy.Api.Features.Matches;

public static class GetPaginated
{
    public static async Task<IResult> Handle(Paging paging, DataContext db) => Results.Ok(await Filter(db, paging)
        .AsNoTracking()
        .Include(x => x.Tournament)
        .Include(x => x.Local)
        .Include(x => x.Visitor)
        .OrderBy(x => x.IsClosed)
        .ThenBy(x => x.Date)
        .Paginate(paging)
        .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await Filter(db, paging).CountAsync());

    private static IQueryable<Match> Filter(DataContext db, PaginationDTO paging)
    {
        var query = db.Matches.Where(x => x.TournamentId == paging.Id);
        return string.IsNullOrWhiteSpace(paging.Filter)
            ? query
            : query.Where(x => x.Local.Name.Contains(paging.Filter) || x.Visitor.Name.Contains(paging.Filter));
    }
}
