namespace Fantasy.Api.Features.Accounts;

public static class UpdateCurrentUser
{
    public static async Task<IResult> Handle(User model, ClaimsPrincipal caller, UserManager<User> users,
        IFileStorage storage, TokenService tokens, DataContext db)
    {
        try
        {
            var user = await users.FindWithCountryAsync(caller.Email());
            if (user == null)
            {
                return Results.NotFound();
            }

            var country = await db.Countries.FindAsync(model.CountryId);
            if (country == null)
            {
                return ApiResults.BadRequest("ERR004");
            }

            if (!string.IsNullOrEmpty(model.Photo))
            {
                user.Photo = await storage.SaveImageAsync(model.Photo, "users");
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.Country = country;
            user.CountryId = country.Id;

            var result = await users.UpdateAsync(user);
            return result.Succeeded ? Results.Ok(tokens.Build(user)) : Results.BadRequest(result.Errors.FirstOrDefault());
        }
        catch (Exception exception)
        {
            return ApiResults.BadRequest(exception.Message);
        }
    }
}
