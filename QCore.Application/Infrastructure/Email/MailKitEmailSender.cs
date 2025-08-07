

using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;
using MailKit;
using System.Threading.Tasks;

namespace QCore.Infrastructure.Email
{
    //Currently implemented email sender, this should be moved to DAL
    public class MailKitEmailSender : IEmailSender
    {
        private readonly MailKitEmailSenderOptions _settings;

        public MailKitEmailSender(IOptions<MailKitEmailSenderOptions> options)
        {
            _settings = options.Value;
        }

        public Task SendEmailAsync(string email, string subject, string message)
        {
            return Execute(email, subject, message);
        }

        private Task Execute(string to, string subject, string body)
        {
            var email = new MimeMessage();
            email.Sender = MailboxAddress.Parse(_settings.Sender_EMail);
            email.From.Add(new MailboxAddress(_settings.Sender_Name, _settings.Sender_EMail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart(TextFormat.Html) { Text = body };

            using (var smtp = new SmtpClient())
            {
                smtp.Connect(_settings.Host_Address, _settings.Host_Port, SecureSocketOptions.StartTls);
                smtp.Authenticate(_settings.Sender_EMail, _settings.Host_Password);
                smtp.Send(email);
                smtp.Disconnect(true);
            }

            return Task.FromResult(true);
        }
    }
}
