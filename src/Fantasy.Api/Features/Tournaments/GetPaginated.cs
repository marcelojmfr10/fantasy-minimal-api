namespace Fantasy.Api.Features.Tournaments;

public static class GetPaginated
{
    public static async Task<IResult> Handle(Paging paging, DataContext db) => Results.Ok(await Filter(db, paging)
        .AsNoTracking()
        .OrderBy(x => x.Name)
        .Paginate(paging)
        .Select(x => new Tournament
        {
            Id = x.Id,
            Name = x.Name,
            Image = x.Image,
            IsActive = x.IsActive,
            Remarks = x.Remarks,
            // Solo Ids: se usan para MatchesCount y TeamsCount.
            Matches = x.Matches!.Select(m => new Match { Id = m.Id }).ToList(),
            TournamentTeams = x.TournamentTeams!.Select(t => new TournamentTeam { Id = t.Id }).ToList()
        })
        .AsSplitQuery()
        .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await Filter(db, paging).CountAsync());

    private static IQueryable<Tournament> Filter(DataContext db, PaginationDTO paging) =>
        string.IsNullOrWhiteSpace(paging.Filter)
            ? db.Tournaments
            : db.Tournaments.Where(x => x.Name.Contains(paging.Filter));
}
