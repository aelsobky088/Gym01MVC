using Gym01.MailHelpers;
using Gym01.Services.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Gym01.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        private readonly MailSettings _mailSettings;
        public MailService(IOptions<MailSettings> options)
        {
            _mailSettings = options.Value;
        }
        public async Task SendEmail(Email email)
        {
            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body }; //combined what i need to send

            //to send it
            var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);//talk to server
            await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);//person who will send from him(my email)
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
