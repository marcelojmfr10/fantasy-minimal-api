namespace Fantasy.Api.Features.Accounts;

public static class ChangePassword
{
    public static async Task<IResult> Handle(ChangePasswordDTO model, ClaimsPrincipal caller, UserManager<User> users)
    {
        var user = await users.FindWithCountryAsync(caller.Email());
        if (user == null)
        {
            return Results.NotFound();
        }

        var result = await users.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        return result.Succeeded ? Results.NoContent() : ApiResults.BadRequest(result.Errors.FirstOrDefault()?.Description);
    }
}
