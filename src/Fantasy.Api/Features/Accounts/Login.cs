namespace Fantasy.Api.Features.Accounts;

public static class Login
{
    public static async Task<IResult> Handle(LoginDTO model, UserManager<User> users,
        SignInManager<User> signIn, TokenService tokens)
    {
        var user = await users.FindWithCountryAsync(model.Email);
        if (user == null)
        {
            return ApiResults.BadRequest("ERR006");
        }

        var result = await signIn.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            return Results.Ok(tokens.Build(user));
        }

        return ApiResults.BadRequest(result.IsLockedOut ? "ERR007" : result.IsNotAllowed ? "ERR008" : "ERR006");
    }
}
