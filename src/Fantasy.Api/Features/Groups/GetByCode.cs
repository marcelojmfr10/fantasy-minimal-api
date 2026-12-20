namespace Fantasy.Api.Features.Groups;

public static class GetByCode
{
    public static async Task<IResult> Handle(string code, DataContext db) =>
        await db.Groups.AsNoTracking().FirstOrDefaultAsync(x => x.Code == code) is { } group
            ? Results.Ok(group)
            : ApiResults.NotFound("ERR001");
}
