namespace Fantasy.Api.Common.Endpoints;

/// <summary>CRUD genérico (los endpoints que antes heredaban de GenericController).</summary>
public static class CrudEndpoints
{
    public static void MapCrud<T>(this RouteGroupBuilder group, bool list = true, bool getById = true, bool delete = true)
        where T : class
    {
        if (list)
        {
            group.MapGet("", async (DataContext db) => Results.Ok(await db.Set<T>().AsNoTracking().ToListAsync()));
        }

        if (getById)
        {
            group.MapGet("{id:int}", async (int id, DataContext db) =>
                await db.Set<T>().FindAsync(id) is { } row ? Results.Ok(row) : Results.NotFound());
        }

        group.MapPost("", (T model, DataContext db) =>
        {
            db.Add(model);
            return db.SaveAndReturnAsync(model);
        });

        group.MapPut("", (T model, DataContext db) =>
        {
            db.Update(model);
            return db.SaveAndReturnAsync(model);
        });

        if (delete)
        {
            group.MapDelete("{id:int}", (int id, DataContext db) => DeleteAsync<T>(id, db));
        }

        group.MapGet("totalRecords", async (DataContext db) => Results.Ok(await db.Set<T>().CountAsync()));
    }

    public static async Task<IResult> DeleteAsync<T>(int id, DataContext db) where T : class
    {
        var row = await db.Set<T>().FindAsync(id);
        if (row == null)
        {
            return ApiResults.BadRequest("ERR001");
        }

        db.Remove(row);
        try
        {
            await db.SaveChangesAsync();
            return Results.NoContent();
        }
        catch
        {
            return ApiResults.BadRequest("ERR002");
        }
    }
}
