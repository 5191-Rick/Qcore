using Microsoft.Extensions.Configuration;
using Moq;
using QCore.QM.Clock.Interface;
using QCore.QM.DAL.Implementation;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.ServicePoint;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{

    public class NotificationMgrTests
    {
        private readonly INodaClock _clock = AppointmentTestHelper.CreateRealClock();
        private readonly Mock<IQCoreAuditMgr> _auditMgr = new();

        public NotificationMgrTests()
        {
            _auditMgr.Setup(a => a.RecordNotificationAuditAndSaveAsync(It.IsAny<EmailAudit>()))
                .ReturnsAsync((EmailAudit e) => e);
            _auditMgr.Setup(a => a.RecordNotificationAuditAndSaveAsync(It.IsAny<SmsAudit>()))
                .ReturnsAsync((SmsAudit s) => s);
        }

        private static IConfiguration BuildConfig(Dictionary<string, string?> values)
        {
            return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        }

        [Fact]
        public async Task SmtpEmailMgr_WhenSendingDisabled_RecordsAuditAndReturns()
        {
            var config = BuildConfig(new Dictionary<string, string?>
            {
                ["NotificationChecks:SendEmail"] = "false"
            });
            var mgr = new SmtpEmailMgr(
                QueueTestHelper.CreateMockLogger<SmtpEmailMgr>().Object,
                config,
                _clock,
                _auditMgr.Object);

            await mgr.SendEmailAsync(new SendEmailDto
            {
                To = "user@test.com",
                Subject = "Hi",
                Body = "Body"
            });

            _auditMgr.Verify(a => a.RecordNotificationAuditAndSaveAsync(It.IsAny<EmailAudit>()), Times.Once);
        }

        [Fact]
        public async Task HelloTechSmsMgr_WhenSendingDisabled_RecordsAuditAndReturns()
        {
            var config = BuildConfig(new Dictionary<string, string?>
            {
                ["NotificationChecks:SendSms"] = "false",
                ["NotificationChecks:SmsUseWhiteList"] = "false",
                ["NotificationChecks:SmsWhiteList"] = ""
            });
            var mgr = new HelloTechSmsMgr(
                QueueTestHelper.CreateMockLogger<HelloTechSmsMgr>().Object,
                config,
                _auditMgr.Object,
                _clock,
                new HttpClient(),
                new HttpClient());

            await mgr.SendSmsAsync(new SendSmsDto { To = "+6591234567", Body = "Hi" });

            _auditMgr.Verify(a => a.RecordNotificationAuditAndSaveAsync(It.IsAny<SmsAudit>()), Times.Once);
        }

        [Fact]
        public async Task HelloTechSmsMgr_WhenNumberNotWhitelisted_RecordsAuditAndReturns()
        {
            var config = BuildConfig(new Dictionary<string, string?>
            {
                ["NotificationChecks:SendSms"] = "true",
                ["NotificationChecks:SmsUseWhiteList"] = "true",
                ["NotificationChecks:SmsWhiteList"] = "+6588888888"
            });
            var mgr = new HelloTechSmsMgr(
                QueueTestHelper.CreateMockLogger<HelloTechSmsMgr>().Object,
                config,
                _auditMgr.Object,
                _clock,
                new HttpClient(),
                new HttpClient());

            await mgr.SendSmsAsync(new SendSmsDto { To = "+6591234567", Body = "Hi" });

            _auditMgr.Verify(a => a.RecordNotificationAuditAndSaveAsync(It.IsAny<SmsAudit>()), Times.Once);
        }
    }
}
