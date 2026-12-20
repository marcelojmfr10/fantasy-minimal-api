namespace Fantasy.Api.Features.UserGroups;

public static class Update
{
    public static async Task<IResult> Handle(UserGroupDTO model, ClaimsPrincipal caller, DataContext db,
        IRealtimeNotifier notifier)
    {
        // El grupo se busca por la membresía: el GroupId del DTO no es de fiar.
        var email = caller.Email();
        if (!caller.IsAdmin() &&
            !await db.UserGroups.AnyAsync(x => x.Id == model.Id && x.Group.Admin.Email == email))
        {
            return Results.Forbid();
        }

        var member = await db.UserGroups.FindAsync(model.Id);
        if (member == null)
        {
            return ApiResults.BadRequest("ERR015");
        }

        member.IsActive = model.IsActive;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ApiResults.BadRequest("ERR003");
        }

        await notifier.MembersChangedAsync(member.GroupId);
        return Results.Ok(member);
    }
}
