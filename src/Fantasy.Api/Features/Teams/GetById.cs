namespace Fantasy.Api.Features.Teams;

public static class GetById
{
    public static async Task<IResult> Handle(int id, DataContext db) =>
        await db.Teams.AsNoTracking().Include(x => x.Country).FirstOrDefaultAsync(x => x.Id == id) is { } team
            ? Results.Ok(team)
            : ApiResults.NotFound("ERR001");
}
