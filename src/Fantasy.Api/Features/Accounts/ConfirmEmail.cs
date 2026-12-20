namespace Fantasy.Api.Features.Accounts;

public static class ConfirmEmail
{
    public static async Task<IResult> Handle(string userId, string token, UserManager<User> users)
    {
        var user = await users.FindByIdAsync(userId);
        if (user == null)
        {
            return Results.NotFound();
        }

        var result = await users.ConfirmEmailAsync(user, token.Replace(" ", "+"));
        return result.Succeeded ? Results.NoContent() : Results.BadRequest(result.Errors.FirstOrDefault());
    }
}
