namespace Fantasy.Api.Features.Groups;

public static class Delete
{
    public static async Task<IResult> Handle(int id, ClaimsPrincipal caller, DataContext db) =>
        await caller.CanManageGroupAsync(id, db)
            ? await CrudEndpoints.DeleteAsync<Group>(id, db)
            : Results.Forbid();
}
