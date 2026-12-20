namespace Fantasy.Api.Features.UserGroups;

public static class GetById
{
    public static async Task<IResult> Handle(int id, DataContext db) =>
        await db.UserGroups.AsNoTracking().Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id) is { } member
            ? Results.Ok(member)
            : ApiResults.NotFound("ERR001");
}
