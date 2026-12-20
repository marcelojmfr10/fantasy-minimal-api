namespace Fantasy.Api.Features.Groups;

public static class GroupQueries
{
    // De los miembros solo se trae el Id: la UI únicamente usa MembersCount.
    public static IQueryable<Group> SelectForList(this IQueryable<Group> query) => query
        .Select(x => new Group
        {
            Id = x.Id,
            Name = x.Name,
            AdminId = x.AdminId,
            Admin = x.Admin,
            TournamentId = x.TournamentId,
            Tournament = x.Tournament,
            Code = x.Code,
            Image = x.Image,
            IsActive = x.IsActive,
            Remarks = x.Remarks,
            Members = x.Members!.Select(m => new UserGroup { Id = m.Id }).ToList()
        })
        .AsNoTracking()
        .AsSplitQuery();

    public static async Task<bool> CanManageGroupAsync(this ClaimsPrincipal user, int groupId, DataContext db)
    {
        var email = user.Email();
        return user.IsAdmin() || await db.Groups.AnyAsync(x => x.Id == groupId && x.Admin.Email == email);
    }
}
