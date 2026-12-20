using Fantasy.Api.Common.Mail;
using Fantasy.Shared.Responses;
namespace Fantasy.Api.Features.Accounts;

public static class AccountEmails
{
    public static async Task<ActionResponse<string>> SendConfirmationAsync(User user, string language,
        UserManager<User> users, IMailHelper mail, IConfiguration configuration, HttpRequest request)
    {
        var token = await users.GenerateEmailConfirmationTokenAsync(user);
        return await SendAsync("Confirmation", "ConfirmEmail", token, user, language, mail, configuration, request);
    }

    public static async Task<ActionResponse<string>> SendRecoveryAsync(User user, string language,
        UserManager<User> users, IMailHelper mail, IConfiguration configuration, HttpRequest request)
    {
        var token = await users.GeneratePasswordResetTokenAsync(user);
        return await SendAsync("Recovery", "ResetPassword", token, user, language, mail, configuration, request);
    }

    private static Task<ActionResponse<string>> SendAsync(string kind, string page, string token, User user,
        string language, IMailHelper mail, IConfiguration configuration, HttpRequest request)
    {
        var host = configuration["Url Frontend"] ?? request.Host.Value;
        var link = $"{request.Scheme}://{host}/api/accounts/{page}?userid={Uri.EscapeDataString(user.Id)}&token={Uri.EscapeDataString(token)}";
        var suffix = language == "es" ? "Es" : "En";

        return mail.SendMailAsync(user.FullName, user.Email!,
            configuration[$"Mail:Subject{kind}{suffix}"]!,
            string.Format(configuration[$"Mail:Body{kind}{suffix}"]!, link),
            language);
    }
}
