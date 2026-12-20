using Fantasy.Api.Common.Mail;
namespace Fantasy.Api.Features.Accounts;

public static class ResendToken
{
    public static async Task<IResult> Handle(EmailDTO model, UserManager<User> users, IMailHelper mail,
        IConfiguration configuration, HttpRequest request)
    {
        var user = await users.FindWithCountryAsync(model.Email);
        if (user == null)
        {
            return Results.NotFound();
        }

        var response = await AccountEmails.SendConfirmationAsync(user, model.Language, users, mail, configuration, request);
        return response.WasSuccess ? Results.NoContent() : ApiResults.BadRequest(response.Message);
    }
}
