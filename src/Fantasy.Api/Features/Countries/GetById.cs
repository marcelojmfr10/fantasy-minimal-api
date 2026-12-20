namespace Fantasy.Api.Features.Countries;

public static class GetById
{
    public static async Task<IResult> Handle(int id, DataContext db) =>
        await db.Countries.AsNoTracking().Include(x => x.Teams).FirstOrDefaultAsync(x => x.Id == id) is { } country
            ? Results.Ok(country)
            : ApiResults.NotFound("ERR001");
}
