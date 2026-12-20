namespace Fantasy.Api.Features.Predictions;

public static class Create
{
    public static async Task<IResult> Handle(PredictionDTO model, DataContext db, UserManager<User> users)
    {
        var user = await users.FindWithCountryByIdAsync(model.UserId);
        if (user == null)
        {
            return ApiResults.BadRequest("ERR013");
        }

        var group = await db.Groups.FindAsync(model.GroupId);
        if (group == null)
        {
            return ApiResults.BadRequest("ERR014");
        }

        var tournament = await db.Tournaments.FindAsync(model.TournamentId);
        if (tournament == null)
        {
            return ApiResults.BadRequest("ERR009");
        }

        var match = await db.Matches.FindAsync(model.MatchId);
        if (match == null)
        {
            return ApiResults.BadRequest("ERR012");
        }

        var prediction = new Prediction
        {
            GoalsLocal = model.GoalsLocal,
            GoalsVisitor = model.GoalsVisitor,
            Group = group,
            Tournament = tournament,
            Match = match,
            User = user
        };
        db.Add(prediction);
        return await db.SaveAndReturnAsync(prediction);
    }
}
