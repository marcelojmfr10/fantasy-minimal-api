namespace Fantasy.Api.Common.Auth;

public static class UserQueries
{
    /// <summary>Busca por NormalizedEmail (indexado; Email no) e incluye el país.</summary>
    public static Task<User?> FindWithCountryAsync(this UserManager<User> users, string email)
    {
        var normalized = users.NormalizeEmail(email);
        return users.Users.Include(x => x.Country).FirstOrDefaultAsync(x => x.NormalizedEmail == normalized);
    }

    public static Task<User?> FindWithCountryByIdAsync(this UserManager<User> users, string id) =>
        users.Users.Include(x => x.Country).FirstOrDefaultAsync(x => x.Id == id);
}
