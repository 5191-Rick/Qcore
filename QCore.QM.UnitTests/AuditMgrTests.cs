using Microsoft.EntityFrameworkCore;
using Moq;
using NodaTime;
using QCore.QM.Common;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class AuditMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreAuditMgr _auditMgr;
        private readonly Instant _fixedInstant = Instant.FromUtc(2025, 4, 24, 11, 0);

        public AuditMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            JwtTestHelper.EnsureReferenceData(_context);

            var logger = QueueTestHelper.CreateMockLogger<QCoreAuditMgr>().Object;
            var configuration = JwtTestHelper.CreateMockConfiguration();
            _auditMgr = new QCoreAuditMgr(_context, logger, configuration);
        }

        private WebAudit CreateWebAudit(AuditTypeEnum auditType, string description = "Test audit")
        {
            var clock = QueueTestHelper.CreateMockClock(_fixedInstant).Object;
            return WebAudit.CreateInstance(
                description,
                auditType,
                clock,
                ModuleEnum.Login,
                user: null);
        }

        [Fact]
        public async Task RecordActivityAuditAndSaveAsync_PersistsWebAudit()
        {
            var audit = CreateWebAudit(AuditTypeEnum.Login);

            var result = await _auditMgr.RecordActivityAuditAndSaveAsync(audit);

            Assert.True(result.Id > 0);
            Assert.NotNull(result.TrackingGuid);

            var fromDb = await _context.WebAudits.SingleAsync(a => a.Id == result.Id);
            Assert.Equal("Test audit", fromDb.Description);
            Assert.Equal((int)AuditTypeEnum.Login, fromDb.AuditTypeId);
        }

        [Fact]
        public async Task RecordCreatedActivityAuditAsync_WithWrongAuditType_Throws()
        {
            var audit = CreateWebAudit(AuditTypeEnum.Modify);
            var created = new Service { Name = "New Service", QueuePrefix = "Z" };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _auditMgr.RecordCreatedActivityAuditAsync<WebAudit, Service>(audit, created));
        }

        [Fact]
        public async Task RecordCreatedActivityAuditAsync_AppendsObjectDetails()
        {
            var audit = CreateWebAudit(AuditTypeEnum.Create, "Created service");
            var created = new Service
            {
                Name = "Billing",
                QueuePrefix = "B",
                QueueStartRange = "001",
                QueueEndRange = "100"
            };

            var result = await _auditMgr.RecordCreatedActivityAuditAsync<WebAudit, Service>(audit, created);

            Assert.Contains("Billing", result.Description);
            Assert.Contains("Created service", result.Description);
        }

        [Fact]
        public async Task RecordModifiedActivityAuditAsync_AppendsChangeDetails()
        {
            var audit = CreateWebAudit(AuditTypeEnum.Modify, "Updated service");
            var oldValue = new Service { Name = "Old", QueuePrefix = "A" };
            var newValue = new Service { Name = "New", QueuePrefix = "A" };

            var result = await _auditMgr.RecordModifiedActivityAuditAsync<WebAudit, Service>(
                audit, oldValue, newValue);

            Assert.Contains("Updated service", result.Description);
            Assert.Contains("Old", result.Description);
            Assert.Contains("New", result.Description);
        }

        [Fact]
        public async Task RecordDeletedActivityAuditAndSaveAsync_PersistsAudit()
        {
            var audit = CreateWebAudit(AuditTypeEnum.Delete, "Deleted service");
            var deleted = new Service { Name = "Removed", QueuePrefix = "R" };

            var result = await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, Service>(
                audit, deleted);

            Assert.True(await _context.WebAudits.AnyAsync(a => a.Id == result.Id));
            Assert.Contains("Removed", result.Description);
        }

        [Fact]
        public async Task RecordNotificationAuditAndSaveAsync_PersistsEmailAudit()
        {
            var clock = QueueTestHelper.CreateMockClock(_fixedInstant).Object;
            var audit = EmailAudit.CreateInstance(
                "Sent email",
                AuditTypeEnum.SendEmail,
                clock,
                content: "body",
                messageSent: true,
                toList: "a@test.com",
                ccList: null,
                bccList: null,
                title: "Hello");

            var result = await _auditMgr.RecordNotificationAuditAndSaveAsync(audit);

            Assert.True(result.Id > 0);
            Assert.True(await _context.Set<EmailAudit>().AnyAsync(a => a.Id == result.Id));
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
