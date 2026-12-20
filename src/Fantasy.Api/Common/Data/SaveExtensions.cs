namespace Fantasy.Api.Common.Data;

public static class SaveExtensions
{
    /// <summary>Guarda y responde con la entidad, o con el código de error que entiende el frontend.</summary>
    public static async Task<IResult> SaveAndReturnAsync(this DataContext db, object result)
    {
        try
        {
            await db.SaveChangesAsync();
            return Results.Ok(result);
        }
        catch (DbUpdateException)
        {
            return ApiResults.BadRequest("ERR003");
        }
        catch (Exception exception)
        {
            return ApiResults.BadRequest(exception.Message);
        }
    }
}
