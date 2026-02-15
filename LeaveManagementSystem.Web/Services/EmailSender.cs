using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace LeaveManagementSystem.Web.Services;

public class EmailSender(IConfiguration configuration) : IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var fromAddress = configuration["EmailSettings:FromAddress"];
        var smtpHost = configuration["EmailSettings:Host"];
        var smtpPort = Convert.ToInt32(configuration["EmailSettings:Port"]);

        var message = new MailMessage()
        {
            From = new MailAddress(fromAddress),
            Subject = subject,
            Body = htmlMessage,
            IsBodyHtml = true
        };
        
        message.To.Add(new MailAddress(email));
        using var client = new SmtpClient(smtpHost, smtpPort);
        await client.SendMailAsync(message);
    }
}