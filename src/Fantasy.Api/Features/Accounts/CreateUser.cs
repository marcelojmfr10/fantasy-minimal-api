using Fantasy.Api.Common.Mail;
namespace Fantasy.Api.Features.Accounts;

public static class CreateUser
{
    public static async Task<IResult> Handle(UserDTO model, ClaimsPrincipal caller, DataContext db,
        UserManager<User> users, IFileStorage storage, IMailHelper mail, IConfiguration configuration, HttpRequest request)
    {
        var country = await db.Countries.FindAsync(model.CountryId);
        if (country == null)
        {
            return ApiResults.BadRequest("ERR004");
        }

        // Solo se copian los campos de registro: Id, EmailConfirmed, etc. no los decide el cliente.
        var user = new User
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            UserName = string.IsNullOrEmpty(model.UserName) ? model.Email : model.UserName,
            PhoneNumber = model.PhoneNumber,
            // El rol tampoco: solo un administrador puede crear otro.
            UserType = caller.IsAdmin() ? model.UserType : UserType.User,
            Country = country
        };

        if (!string.IsNullOrEmpty(model.Photo))
        {
            user.Photo = await storage.SaveImageAsync(model.Photo, "users");
        }

        var result = await users.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors.FirstOrDefault());
        }

        await users.AddToRoleAsync(user, user.UserType.ToString());
        var response = await AccountEmails.SendConfirmationAsync(user, model.Language, users, mail, configuration, request);
        return response.WasSuccess ? Results.NoContent() : ApiResults.BadRequest(response.Message);
    }
}
