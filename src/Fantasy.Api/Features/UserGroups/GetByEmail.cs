namespace Fantasy.Api.Features.UserGroups;

public static class GetByEmail
{
    public static async Task<IResult> Handle(int groupId, string email, DataContext db) =>
        await db.UserGroups.AsNoTracking().Include(x => x.User)
            .FirstOrDefaultAsync(x => x.GroupId == groupId && x.User.Email == email) is { } member
            ? Results.Ok(member)
            : ApiResults.NotFound("ERR001");
}
