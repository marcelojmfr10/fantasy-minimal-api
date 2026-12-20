namespace Fantasy.Api.Features.Groups;

public static class GetById
{
    public static async Task<IResult> Handle(int id, DataContext db) =>
        await db.Groups.Where(x => x.Id == id).SelectForList().FirstOrDefaultAsync() is { } group
            ? Results.Ok(group)
            : ApiResults.NotFound("ERR001");
}
