using Microsoft.Extensions.Logging;
using QCore.QM.DAL.Interface;
using QCore.QM.Clock.Interface;
using Microsoft.Extensions.Configuration;
using QCore.QM.DTO.ServicePoint;
using MimeKit;
using MailKit.Net.Smtp;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using QCore.QM.Database;
using QCore.QM.Common;

namespace QCore.QM.DAL.Implementation
{
    public class SmtpEmailMgr : IEmailMgr
    {
        private readonly ILogger<SmtpEmailMgr> _logger;
        private readonly INodaClock _clock;
        private readonly IConfiguration _configuration;
        private readonly IQCoreAuditMgr _auditMgr;

        private readonly bool _isSSL;
        private readonly bool _sendEmail;
        private readonly int _smtpPort;
        private readonly string _emailHost;
        private readonly string _emailUsername;
        private readonly string _emailPassword;
        private readonly string _senderName;
        private readonly string _senderEmail;

        public SmtpEmailMgr(ILogger<SmtpEmailMgr> logger, IConfiguration configuration, INodaClock clock, IQCoreAuditMgr auditMgr)
        {
            _logger = logger;
            _clock = clock;
            _configuration = configuration;
            _auditMgr = auditMgr;

            _isSSL = _configuration.GetValue<bool>("EmailData:IsSSL");
            _sendEmail = _configuration.GetValue<bool>("NotificationChecks:SendEmail");
            _smtpPort = _configuration.GetValue<int>("EmailData:SmtpPort");
            _emailHost = _configuration.GetValue<string>("EmailData:Host") ?? "Missing Host";
            _emailUsername = _configuration.GetValue<string>("EmailData:Username") ?? "Missing Username";
            _emailPassword = _configuration.GetValue<string>("EmailData:Password") ?? "Missing Password";
            _senderName = _configuration.GetValue<string>("EmailData:SenderName") ?? "Missing Sender Name";
            _senderEmail = _configuration.GetValue<string>("EmailData:SenderEmail") ?? "Missing Sender Email";
        }

        public async Task SendEmailAsync(SendEmailDto model)
        {
            _logger.LogInformation($"Sending email to:{model.To}");

            if(!_sendEmail)
            {
                await _auditMgr.RecordNotificationAuditAndSaveAsync<EmailAudit>(EmailAudit.CreateInstance(
                        "Email not sent due to system configuration value",
                        AuditTypeEnum.SendEmail,
                        _clock,
                        model.Body,
                        false,
                        model.To,
                        model.CcEmail,
                        model.BccEmail,
                        model.Subject));
                return;
            }

            var emailSuccess = true;
            var emailFailureMessage = "";
            var mimeMessage = new MimeMessage();

            mimeMessage.From.Add(new MailboxAddress(_senderName, _senderEmail));

            if (!string.IsNullOrEmpty(model.To))
            {
                foreach (var to in model.To.Split(','))
                {
                    if(!string.IsNullOrWhiteSpace(to))
                        mimeMessage.To.Add(new MailboxAddress(string.Empty, to.Trim()));
                }
            }

            if (!string.IsNullOrEmpty(model.CcEmail))
            {
                foreach (var ccEmail in model.CcEmail.Split(','))
                {
                    if(!string.IsNullOrWhiteSpace(ccEmail))
                        mimeMessage.Cc.Add(new MailboxAddress(string.Empty, ccEmail.Trim()));
                }
            }

            if (!string.IsNullOrEmpty(model.BccEmail))
            {
                foreach (var bccEmail in model.BccEmail.Split(','))
                {
                    if(!string.IsNullOrWhiteSpace(bccEmail))
                        mimeMessage.Bcc.Add(new MailboxAddress(String.Empty, bccEmail.Trim()));
                }
            }

            mimeMessage.Subject = model.Subject;

            var builder = new BodyBuilder { TextBody = model.Body };
            if (model.Attachments != null)
            {
                foreach (var attachment in model.Attachments)
                {
                    builder.Attachments.Add(attachment.Filename, attachment.Data);
                }
            }

            mimeMessage.Body = builder.ToMessageBody();

            try
            {
                using (var client = new SmtpClient())
                {
                    // The third parameter is useSSL (true if the client should make an SSL-wrapped
                    // connection to the server; otherwise, false).
                    await client.ConnectAsync(_emailHost, _smtpPort);

                    // Note: only needed if the SMTP server requires authentication
                    await client.AuthenticateAsync(_emailUsername, _emailPassword);

                    await client.SendAsync(mimeMessage);

                    await client.DisconnectAsync(true);
                    
                    _logger.LogInformation("Email sent successfully.");
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                emailSuccess = false;
                emailFailureMessage = e.Message;

                throw;
            }
            finally
            {
                await _auditMgr.RecordNotificationAuditAndSaveAsync<EmailAudit>(EmailAudit.CreateInstance(
                        emailSuccess ? "Email Sent!" : emailFailureMessage,
                        AuditTypeEnum.SendEmail,
                        _clock,
                        model.Body,
                        emailSuccess,
                        model.To,
                        model.CcEmail,
                        model.BccEmail,
                        model.Subject));
            }
        }
    }
}
