namespace Fantasy.Api.Features.Predictions;

public static class GetById
{
    public static async Task<IResult> Handle(int id, DataContext db) =>
        await db.Predictions.AsNoTracking().IncludeMatchTeams().FirstOrDefaultAsync(x => x.Id == id) is { } prediction
            ? Results.Ok(prediction)
            : ApiResults.NotFound("ERR001");
}
