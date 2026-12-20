namespace Fantasy.Api.Features.Accounts;

public static class GetCurrentUser
{
    public static async Task<IResult> Handle(ClaimsPrincipal caller, UserManager<User> users) =>
        Results.Ok(await users.FindWithCountryAsync(caller.Email()));
}
