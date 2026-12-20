namespace Fantasy.Api.Features.Predictions;

public static class GetPositions
{
    public static async Task<IResult> Handle(Paging paging, DataContext db)
    {
        // Se agrupa por UserId (no por la entidad completa) y solo se traen las columnas que se muestran.
        var totals = Filter(db, paging)
            .GroupBy(x => x.UserId)
            .Select(g => new { UserId = g.Key, Points = g.Sum(x => x.Points ?? 0) });

        var rows = await totals
            .Join(db.Users, t => t.UserId, u => u.Id,
                (t, u) => new { u.Id, u.FirstName, u.LastName, u.Email, u.Photo, t.Points })
            .OrderByDescending(x => x.Points)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ThenBy(x => x.Id)
            .Paginate(paging)
            .ToListAsync();

        return Results.Ok(rows.Select(x => new PositionDTO
        {
            User = new User { Id = x.Id, FirstName = x.FirstName, LastName = x.LastName, Email = x.Email, Photo = x.Photo },
            Points = x.Points
        }).ToList());
    }

    public static async Task<IResult> TotalRecords(Paging paging, DataContext db) =>
        Results.Ok(await Filter(db, paging).Select(x => x.UserId).Distinct().CountAsync());

    private static IQueryable<Prediction> Filter(DataContext db, PaginationDTO paging) => db.Predictions
        .Where(x => x.GroupId == paging.Id && x.Points.HasValue)
        .FilterByUser(paging.Filter);
}
