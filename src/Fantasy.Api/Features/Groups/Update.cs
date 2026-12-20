namespace Fantasy.Api.Features.Groups;

public static class Update
{
    public static async Task<IResult> Handle(GroupDTO model, ClaimsPrincipal caller, DataContext db, IFileStorage storage)
    {
        if (!await caller.CanManageGroupAsync(model.Id, db))
        {
            return Results.Forbid();
        }

        var group = await db.Groups.FindAsync(model.Id);
        if (group == null)
        {
            return ApiResults.BadRequest("ERR014");
        }

        if (!string.IsNullOrEmpty(model.Image))
        {
            group.Image = await storage.SaveImageAsync(model.Image, "groups");
        }

        group.Name = model.Name;
        group.IsActive = model.IsActive;
        group.Remarks = model.Remarks;
        return await db.SaveAndReturnAsync(group);
    }
}
