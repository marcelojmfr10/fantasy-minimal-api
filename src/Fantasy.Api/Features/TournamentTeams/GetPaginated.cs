namespace Fantasy.Api.Features.TournamentTeams;

public static class GetPaginated
{
    public static async Task<IResult> Handle(Paging paging, DataContext db) => Results.Ok(await Filter(db, paging)
        .AsNoTracking()
        .Include(x => x.Team)
        .OrderBy(x => x.Team.Name)
        .Paginate(paging)
        .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await Filter(db, paging).CountAsync());

    private static IQueryable<TournamentTeam> Filter(DataContext db, PaginationDTO paging)
    {
        var query = db.TournamentTeams.Where(x => x.TournamentId == paging.Id);
        return string.IsNullOrWhiteSpace(paging.Filter) ? query : query.Where(x => x.Team.Name.Contains(paging.Filter));
    }
}
