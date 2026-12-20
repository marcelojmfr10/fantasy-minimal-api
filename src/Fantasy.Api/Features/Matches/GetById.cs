namespace Fantasy.Api.Features.Matches;

public static class GetById
{
    public static async Task<IResult> Handle(int id, DataContext db) =>
        await db.Matches
            .AsNoTracking()
            .Include(x => x.Tournament)
            .Include(x => x.Local)
            .Include(x => x.Visitor)
            .FirstOrDefaultAsync(x => x.Id == id) is { } match
            ? Results.Ok(match)
            : ApiResults.NotFound("ERR001");
}
