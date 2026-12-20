namespace Fantasy.Api.Features.Predictions;

public static class PredictionQueries
{
    public static IQueryable<Prediction> IncludeMatchTeams(this IQueryable<Prediction> query) => query
        .Include(x => x.Match).ThenInclude(x => x.Local)
        .Include(x => x.Match).ThenInclude(x => x.Visitor);

    public static IQueryable<Prediction> FilterByTeam(this IQueryable<Prediction> query, string? filter) =>
        string.IsNullOrWhiteSpace(filter)
            ? query
            : query.Where(x => x.Match.Local.Name.Contains(filter) || x.Match.Visitor.Name.Contains(filter));

    public static IQueryable<Prediction> FilterByUser(this IQueryable<Prediction> query, string? filter) =>
        string.IsNullOrWhiteSpace(filter)
            ? query
            : query.Where(x => x.User.FirstName.Contains(filter) || x.User.LastName.Contains(filter));
}
