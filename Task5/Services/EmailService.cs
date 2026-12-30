
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Task5.Controllers;

namespace Task5.Services;

public static class EmailService
{
    public static async Task<bool> SendMessage(IConfiguration configuration, ILogger<AccountController> logger, string email, string subject, string message)
    {
        try
        {
            var senderEmail = configuration["EmailConfiguration:SenderEmail"];
            var login = configuration["EmailConfiguration:Login"];
            var smtpUrl = configuration["EmailConfiguration:SmtpUrl"];
            var password =  configuration["EmailConfiguration:Password"];
            var port =  configuration["EmailConfiguration:SmtpPort"];
            using var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("The App", senderEmail));
            emailMessage.To.Add(new MailboxAddress("", email));
            emailMessage.Subject = subject;
            emailMessage.Body = new TextPart("plain")
            {
                Text = message
            };
            
            var isParsed = int.TryParse(port, out var portNumber);
            
            if (!isParsed)
            {
                logger.LogError("Invalid port number");
                return false;
            }
            
            using var client = new SmtpClient();
            await client.ConnectAsync(smtpUrl, portNumber, SecureSocketOptions.SslOnConnect);
            await client.AuthenticateAsync(login, password);
            await client.SendAsync(new SendRequest(emailMessage));
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
        }
        
        return true;
    }
}