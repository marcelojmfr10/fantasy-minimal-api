using Fantasy.Shared.Responses;
using MailKit.Net.Smtp;
using MimeKit;

namespace Fantasy.Api.Common.Mail;

public interface IMailHelper
{
    Task<ActionResponse<string>> SendMailAsync(string toName, string toEmail, string subject, string body, string language);
}

public class MailHelper(IConfiguration configuration) : IMailHelper
{
    public async Task<ActionResponse<string>> SendMailAsync(string toName, string toEmail, string subject, string body, string language)
    {
        try
        {
            var from = configuration["Mail:From"];
            var name = configuration[language == "es" ? "Mail:NameEs" : "Mail:NameEn"];

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(name, from!));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = body }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(configuration["Mail:Smtp"]!, int.Parse(configuration["Mail:Port"]!), false);
            await client.AuthenticateAsync(from!, configuration["Mail:Password"]!);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            return new ActionResponse<string> { WasSuccess = true };
        }
        catch (Exception exception)
        {
            return new ActionResponse<string> { WasSuccess = false, Message = exception.Message };
        }
    }
}
