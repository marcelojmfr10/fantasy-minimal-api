namespace Fantasy.Api.Features.UserGroups;

public static class Join
{
    public static async Task<IResult> Handle(JoinGroupDTO model, ClaimsPrincipal caller, DataContext db,
        UserManager<User> users, IRealtimeNotifier notifier)
    {
        var group = await db.Groups.FirstOrDefaultAsync(x => x.Code == model.Code);
        if (group == null)
        {
            return ApiResults.BadRequest("ERR017");
        }

        var user = await users.FindWithCountryAsync(caller.Email());
        if (user == null)
        {
            return ApiResults.BadRequest("ERR013");
        }

        var member = new UserGroup { Group = group, User = user };
        db.Add(member);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ApiResults.BadRequest("ERR003");
        }

        await notifier.MembersChangedAsync(group.Id);
        return Results.Ok(member);
    }
}
