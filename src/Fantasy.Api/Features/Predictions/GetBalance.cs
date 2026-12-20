namespace Fantasy.Api.Features.Predictions;

public static class GetBalance
{
    public static async Task<IResult> Handle(Paging paging, DataContext db) => Results.Ok(await Filter(db, paging)
        .AsNoTracking()
        .IncludeMatchTeams()
        .Include(x => x.User)
        .OrderBy(x => x.Match.Date)
        .ThenBy(x => x.Id)
        .Paginate(paging)
        .ToListAsync());

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await Filter(db, paging).CountAsync());

    // El correo viene de la query: desde posiciones se consulta el balance de otros miembros.
    private static IQueryable<Prediction> Filter(DataContext db, PaginationDTO paging) => db.Predictions
        .Where(x => x.Match.GoalsLocal != null && x.Match.GoalsVisitor != null)
        .Where(x => x.GroupId == paging.Id && x.User.Email == paging.Email)
        .FilterByTeam(paging.Filter);
}
