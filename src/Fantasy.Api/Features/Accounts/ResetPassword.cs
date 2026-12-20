namespace Fantasy.Api.Features.Accounts;

public static class ResetPassword
{
    public static async Task<IResult> Handle(ResetPasswordDTO model, UserManager<User> users)
    {
        var user = await users.FindWithCountryAsync(model.Email);
        if (user == null)
        {
            return Results.NotFound();
        }

        var result = await users.ResetPasswordAsync(user, model.Token ?? string.Empty, model.NewPassword);
        return result.Succeeded ? Results.NoContent() : ApiResults.BadRequest(result.Errors.FirstOrDefault()?.Description);
    }
}
