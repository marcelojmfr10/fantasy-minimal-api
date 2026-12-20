namespace Fantasy.Api.Features.Countries;

public static class CountryQueries
{
    public static IQueryable<Country> Filter(this IQueryable<Country> query, PaginationDTO paging) =>
        string.IsNullOrWhiteSpace(paging.Filter) ? query : query.Where(x => x.Name.Contains(paging.Filter));

    // De los equipos solo el Id: la UI únicamente usa TeamsCount.
    public static IQueryable<Country> SelectWithTeamIds(this IQueryable<Country> query) => query
        .Select(x => new Country
        {
            Id = x.Id,
            Name = x.Name,
            Teams = x.Teams!.Select(t => new Team { Id = t.Id }).ToList()
        })
        .AsSplitQuery();
}
