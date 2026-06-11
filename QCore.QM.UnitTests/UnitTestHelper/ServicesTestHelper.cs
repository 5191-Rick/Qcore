using Microsoft.Extensions.Options;
using Moq;
using NodaTime;
using QCore.QM.Clock.Interface;
using QCore.QM.Common.QM.Options;
using QCore.QM.DAL.Implementation;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.UnitTests.UnitTestHelper
{
    public static class ServicesTestHelper
    {
        public readonly record struct QueueStack(
            QCoreQueueMgr QueueMgr,
            QCoreServiceMgr ServiceMgr,
            QCoreQueueStatusMgr QueueStatusMgr);

        public static readonly Instant DefaultInstant = Instant.FromUtc(2025, 4, 24, 11, 0);

        public static QueueStack CreateQueueStack(QCoreContext context, Instant? fixedInstant = null)
        {
            JwtTestHelper.EnsureReferenceData(context);
            QueueTestHelper.SeedDefaultStatuses(context);

            var instant = fixedInstant ?? DefaultInstant;
            var queueStatusMgr = new QCoreQueueStatusMgr(
                context, QueueTestHelper.CreateMockLogger<QCoreQueueStatusMgr>().Object);
            var queueMgr = new QCoreQueueMgr(
                context,
                queueStatusMgr,
                QueueTestHelper.CreateMockLogger<QCoreQueueMgr>().Object,
                QueueTestHelper.CreateMockClock(instant).Object);
            var serviceMgr = new QCoreServiceMgr(
                context, QueueTestHelper.CreateMockLogger<QCoreServiceMgr>().Object);

            return new QueueStack(queueMgr, serviceMgr, queueStatusMgr);
        }

        public static QCoreServiceCreateDto ValidServiceCreateDto(
            string name = "Enquiry",
            string prefix = "A",
            string start = "0001",
            string end = "0099")
        {
            return new QCoreServiceCreateDto
            {
                Name = name,
                QueuePrefix = prefix,
                QueueStartRange = start,
                QueueEndRange = end,
                AllowAppointments = false
            };
        }

        public static async Task<Kiosk> SeedKioskWithServiceAsync(
            QCoreContext context,
            Service service,
            string code = "K001",
            bool isEKiosk = false)
        {
            var kiosk = new Kiosk
            {
                Guid = Guid.NewGuid(),
                Name = "Test Kiosk",
                Code = code,
                SecretKey = Guid.NewGuid().ToString(),
                IsEKiosk = isEKiosk,
                IsDeleted = false,
                Services = new List<Service> { service }
            };

            await context.Kiosks.AddAsync(kiosk);
            await context.SaveChangesAsync();
            return kiosk;
        }

        public static QCoreDisplayMgr CreateDisplayMgr(
            QCoreContext context,
            IQCoreServicePointMgr? servicePointMgr = null,
            IQCoreAuditMgr? auditMgr = null,
            INodaClock? clock = null)
        {
            var media = Options.Create(new MediaOptions
            {
                PhysicalPath = Path.Combine(Path.GetTempPath(), "QCoreUnitTestMedia", Guid.NewGuid().ToString("N")),
                RequestPath = "/media",
                BaseUrl = "http://localhost",
                MaxVideoFilesToKeep = 5
            });

            return new QCoreDisplayMgr(
                context,
                QueueTestHelper.CreateMockLogger<QCoreDisplayMgr>().Object,
                servicePointMgr ?? Mock.Of<IQCoreServicePointMgr>(),
                media,
                auditMgr ?? Mock.Of<IQCoreAuditMgr>(),
                clock ?? QueueTestHelper.CreateMockClock(DefaultInstant).Object);
        }
    }
}
