using Fantasy.Api.Features.Groups;

namespace Fantasy.Api.Features.UserGroups;

public static class Create
{
    public static async Task<IResult> Handle(UserGroupDTO model, ClaimsPrincipal caller, DataContext db,
        UserManager<User> users, IRealtimeNotifier notifier)
    {
        if (!await caller.CanManageGroupAsync(model.GroupId, db))
        {
            return Results.Forbid();
        }

        var user = await users.FindWithCountryByIdAsync(model.UserId);
        if (user == null)
        {
            return ApiResults.BadRequest("ERR013");
        }

        var group = await db.Groups.FindAsync(model.GroupId);
        if (group == null)
        {
            return ApiResults.BadRequest("ERR014");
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
        await notifier.GroupsChangedAsync(user.Email!);
        return Results.Ok(member);
    }
}
