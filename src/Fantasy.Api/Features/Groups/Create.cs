namespace Fantasy.Api.Features.Groups;

public static class Create
{
    public static async Task<IResult> Handle(GroupDTO model, ClaimsPrincipal caller, DataContext db,
        UserManager<User> users, IFileStorage storage)
    {
        // El administrador es quien crea el grupo, nunca el que diga el DTO.
        var admin = await users.FindWithCountryAsync(caller.Email());
        if (admin == null)
        {
            return ApiResults.BadRequest("ERR013");
        }

        var tournament = await db.Tournaments.FindAsync(model.TournamentId);
        if (tournament == null)
        {
            return ApiResults.BadRequest("ERR009");
        }

        string code;
        do
        {
            code = Guid.NewGuid().ToString()[..6].ToUpper();
        } while (await db.Groups.AnyAsync(x => x.Code == code));

        var group = new Group
        {
            Admin = admin,
            Tournament = tournament,
            Code = code,
            IsActive = true,
            Name = model.Name,
            Remarks = model.Remarks,
            Members = [new UserGroup { User = admin, IsActive = true }]
        };

        if (!string.IsNullOrEmpty(model.Image))
        {
            group.Image = await storage.SaveImageAsync(model.Image, "groups");
        }

        db.Add(group);
        return await db.SaveAndReturnAsync(group);
    }
}
