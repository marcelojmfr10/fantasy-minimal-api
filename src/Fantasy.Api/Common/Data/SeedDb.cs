namespace Fantasy.Api.Common.Data;

/// <summary>Aplica las migraciones y siembra países y roles. Sin usuarios ni datos de prueba.</summary>
public class SeedDb(DataContext db, RoleManager<IdentityRole> roles)
{
    public async Task SeedAsync()
    {
        await db.Database.MigrateAsync();

        if (!await db.Countries.AnyAsync())
        {
            var script = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Data", "Countries.sql"));
            await db.Database.ExecuteSqlRawAsync(script);
        }

        foreach (var role in Enum.GetNames<UserType>())
        {
            if (!await roles.RoleExistsAsync(role))
            {
                await roles.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
