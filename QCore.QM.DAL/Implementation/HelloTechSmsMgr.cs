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
using static Org.BouncyCastle.Math.EC.ECCurve;
using Azure.Core;
using Newtonsoft.Json.Linq;
using QCore.QM.Common.Helper;
using System.Net.Http.Headers;
using System.Text;
using QCore.QM.Database;

namespace QCore.QM.DAL.Implementation
{
    public class HelloTechSmsMgr : ISmsMgr
    {
        private readonly ILogger<HelloTechSmsMgr> _logger;
        private readonly INodaClock _clock;
        private readonly IConfiguration _configuration;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly HttpClient _client;

        private readonly bool _sendSms;
        private readonly string _hellotechBaseAddress;
        private readonly string _hellotechSenderId;
        private readonly string _hellotechPassword;

        private string _accessToken;

        public HelloTechSmsMgr(ILogger<HelloTechSmsMgr> logger, IConfiguration configuration, IQCoreAuditMgr auditMgr, INodaClock clock, HttpClient client)
        {
            _logger = logger;
            _clock = clock;
            _configuration = configuration;

            _sendSms = _configuration.GetValue<bool>("NotificationChecks:SendSms");
            _hellotechBaseAddress = _configuration.GetValue<string>("HelloTechData:BaseAddress") ?? "Missing HelloTech Base Address";
            _hellotechSenderId = _configuration.GetValue<string>("HelloTechData:SenderId") ?? "Missing HelloTech Sender Id";
            _hellotechPassword = _configuration.GetValue<string>("HelloTechData:Password") ?? "Missing HelloTech Password";
            _client = client;
            _auditMgr = auditMgr;

            _client.BaseAddress = new Uri(_hellotechBaseAddress);
        }

        public async Task SendSmsAsync(SendSmsDto model)
        {
            _logger.LogInformation($"Sending SMS to:{model.To}");

            if(!_sendSms)
            {
                await _auditMgr.RecordNotificationAuditAndSaveAsync(SmsAudit.CreateInstance(
                    "SMS not sent due to configuration value",
                    Common.AuditTypeEnum.SendSms,
                    _clock,
                    model.To,
                    model.Body,
                    false
                ));
                return;
            }

            var smsSuccess = true;
            var mimeMessage = new MimeMessage();

            await SendSmsViaHelloTech(model);
        }

        private async Task<string> GetAccessToken()
        {
            if(_accessToken == null)
            {
                var contentBody = new
                {
                    password = _hellotechPassword
                };
                var jsonString = JObject.FromObject(contentBody).ToString();

                var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("accesstoken", content);

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    var accessTokenBody = JObject.Parse(responseBody);
                    if (accessTokenBody.ContainsKey("accessToken"))
                        _accessToken = accessTokenBody["accessToken"].ToString();
                }
                else
                {
                    string failureReason = "Unable to retrieve access token for SMS.";
                    _logger.LogError(failureReason);
                }
            }

            return _accessToken;
        }

        private async Task<bool> SendSmsViaHelloTech(SendSmsDto model)
        {
            //TODO After HelloTech updates, retrieve accessToken whenever it 
            //returns a bad access token failure instead
            var internationPhoneNumber = "+65" + model.To.Trim();

            //Check if mobile num is e164 compliant
            if (!HelperFunctions.IsSingaporeMobileNumber(model.To))
            {
                await _auditMgr.RecordNotificationAuditAndSaveAsync(SmsAudit.CreateInstance(
                    $"Mobile number {model.To} is not a Singapore number.",
                    Common.AuditTypeEnum.SendSms,
                    _clock,
                    internationPhoneNumber,
                    model.Body,
                    false
                ));
                return false;
            }

            try
            {
                var accessToken = await GetAccessToken();
                if (accessToken == null)
                {
                    await _auditMgr.RecordNotificationAuditAndSaveAsync(SmsAudit.CreateInstance(
                        $"Access token for SMS system is null",
                        Common.AuditTypeEnum.SendSms,
                        _clock,
                        internationPhoneNumber,
                        model.Body,
                        false
                    ));
                    return false;
                }
            }
            catch (Exception ex)
            {
                await _auditMgr.RecordNotificationAuditAndSaveAsync(SmsAudit.CreateInstance(
                    $"Failed to retrieve HelloTech Access Token. {ex.Message}",
                    Common.AuditTypeEnum.SendSms,
                    _clock,
                    internationPhoneNumber,
                    model.Body,
                    false
                ));
                throw;
            }

            var contentBody = new
            {
                SMSMessage = new
                {
                    textMessage = model.Body,
                    validity = 5,
                    senderAddress = _hellotechSenderId,
                    type = "text",
                },
                messageContact = new
                {
                    userContact = internationPhoneNumber
                }
            };

            var jsonString = JObject.FromObject(contentBody).ToString();
            var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            var response = await _client.PostAsync("messages", content);

            if (response.IsSuccessStatusCode)
            {
                string responseBody = await response.Content.ReadAsStringAsync();
                var accessTokenBody = JObject.Parse(responseBody);
                if (!accessTokenBody.ContainsKey("status") ||
                    accessTokenBody["status"].ToString() != "success")
                {
                    if (accessTokenBody.ContainsKey("failureReason"))
                    {
                        await _auditMgr.RecordNotificationAuditAndSaveAsync(SmsAudit.CreateInstance(
                            $"HelloTech failed to send: {accessTokenBody["failureReason"].ToString()}",
                            Common.AuditTypeEnum.SendSms,
                            _clock,
                            internationPhoneNumber,
                            model.Body,
                            false
                        ));
                    }
                    else
                    {
                        await _auditMgr.RecordNotificationAuditAndSaveAsync(SmsAudit.CreateInstance(
                            $"HelloTech failed to send but did not provide a reason.",
                            Common.AuditTypeEnum.SendSms,
                            _clock,
                            internationPhoneNumber,
                            model.Body,
                            false
                        ));
                    }

                    return false;
                }
            }
            else
            {
                await _auditMgr.RecordNotificationAuditAndSaveAsync(SmsAudit.CreateInstance(
                    $"Unable to send SMS to HelloTech API.",
                    Common.AuditTypeEnum.SendSms,
                    _clock,
                    internationPhoneNumber,
                    model.Body,
                    false
                ));
                return false;

            }

            return true;
        }
    }
}
