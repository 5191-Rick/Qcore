using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using Microsoft.Extensions.Logging;
using Moq;
using NodaTime;
using NodaTime.TimeZones;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.UnitTests.UnitTestHelper
{
    public static class QueueTestHelper
    {
        private static readonly DateTimeZone SingaporeZone =
            DateTimeZoneProviders.Tzdb["Asia/Singapore"];

        public static QCoreContext CreateInMemoryDbContext(string? dbName = "TestDb_Queue")
        {
            var options = new DbContextOptionsBuilder<QCoreContext>()
                .UseInMemoryDatabase(databaseName: dbName ?? Guid.NewGuid().ToString())
                .ReplaceService<IModelCustomizer, InMemoryUuidDefaultModelCustomizer>()
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            return new QCoreContext(options);
        }

        public static void SeedQueueStatusTypes(QCoreContext context)
        {
            if (context.QueueStatusTypes.Any())
                return;

            context.QueueStatusTypes.AddRange(
                new QueueStatusType { Id = (int)QueueStatusTypeEnum.QueueIsWaiting, Description = "Waiting" },
                new QueueStatusType { Id = (int)QueueStatusTypeEnum.QueueIsServing, Description = "Serving" },
                new QueueStatusType { Id = (int)QueueStatusTypeEnum.QueueIsCompleted, Description = "Completed" }
            );
            context.SaveChanges();
        }

        public static void SeedDefaultStatuses(QCoreContext context)
        {
            SeedQueueStatusTypes(context);

            if (context.QueueStatuses.Any())
                return;

            context.QueueStatuses.AddRange(
                new QueueStatus
                {
                    Id = (int)QueueStatusEnum.Waiting,
                    Name = "Waiting",
                    IsDeleted = false,
                    QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsWaiting
                },
                new QueueStatus
                {
                    Id = (int)QueueStatusEnum.Serving,
                    Name = "Serving",
                    IsDeleted = false,
                    QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsServing
                },
                new QueueStatus
                {
                    Id = (int)QueueStatusEnum.Ended,
                    Name = "Ended",
                    IsDeleted = false,
                    QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsCompleted
                },
                new QueueStatus
                {
                    Id = (int)QueueStatusEnum.Missed,
                    Name = "Missed",
                    IsDeleted = false,
                    QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsCompleted
                },
                new QueueStatus
                {
                    Id = (int)QueueStatusEnum.Stored,
                    Name = "Stored",
                    IsDeleted = false,
                    QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsCompleted
                }
            );

            context.SaveChanges();
        }

        public static async Task<Service> SeedServiceAsync(
            QCoreContext context,
            string name = "Enquiry",
            string queuePrefix = "A")
        {
            var service = new Service
            {
                Guid = Guid.NewGuid(),
                Name = name,
                QueuePrefix = queuePrefix,
                QueueStartRange = "001",
                QueueEndRange = "999",
                IsDeleted = false
            };

            await context.Services.AddAsync(service);
            await context.SaveChangesAsync();
            return service;
        }

        public static async Task<ServicePoint> SeedServicePointAsync(QCoreContext context, string name = "Teller1")
        {
            var servicePoint = new ServicePoint
            {
                Guid = Guid.NewGuid(),
                Name = name,
                IsDeleted = false
            };

            await context.ServicePoints.AddAsync(servicePoint);
            await context.SaveChangesAsync();
            return servicePoint;
        }

        public static async Task<User> SeedUserAsync(QCoreContext context, string displayName = "Test User")
        {
            var userName = $"user_{Guid.NewGuid():N}";
            var user = new User
            {
                Guid = Guid.NewGuid(),
                UserName = userName,
                NormalizedUserName = userName.ToUpperInvariant(),
                DisplayName = displayName,
                IsDeleted = false,
                CreatedTimeUTC = SystemClock.Instance.GetCurrentInstant()
            };

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            return user;
        }

        public static async Task<Kiosk> SeedKioskAsync(QCoreContext context, string name = "Kiosk1")
        {
            var kiosk = new Kiosk
            {
                Guid = Guid.NewGuid(),
                Name = name,
                SecretKey = "test-secret",
                IsDeleted = false
            };

            await context.Kiosks.AddAsync(kiosk);
            await context.SaveChangesAsync();
            return kiosk;
        }

        public static Mock<IMapper> CreateMockMapper(QCoreContext context)
        {
            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(m => m.Map<QCoreQueueDto>(It.IsAny<Queue>()))
                .Returns((Queue q) => new QCoreQueueDto
                {
                    QueueNumber = q.QueueNumber,
                    StatusId = q.StatusId,
                    StatusName = context.QueueStatuses.First(s => s.Id == q.StatusId).Name
                });

            return mockMapper;
        }

        public static Mock<ILogger<T>> CreateMockLogger<T>()
        {
            return new Mock<ILogger<T>>();
        }

        public static Mock<INodaClock> CreateMockClock(Instant fixedInstant)
        {
            var localNow = fixedInstant.InZone(SingaporeZone).LocalDateTime;

            var mockClock = new Mock<INodaClock>();
            mockClock.Setup(c => c.Now).Returns(fixedInstant);
            mockClock.Setup(c => c.LocalNow).Returns(localNow);
            mockClock.Setup(c => c.ToLocal(It.IsAny<Instant?>()))
                .Returns<Instant?>(instant =>
                    instant.HasValue ? instant.Value.InZone(SingaporeZone).LocalDateTime : null);

            return mockClock;
        }
    }

    internal sealed class InMemoryUuidDefaultModelCustomizer : ModelCustomizer
    {
        private const string DefaultValueSqlAnnotation = "Relational:DefaultValueSql";

        public InMemoryUuidDefaultModelCustomizer(ModelCustomizerDependencies dependencies)
            : base(dependencies)
        {
        }

        public override void Customize(ModelBuilder modelBuilder, DbContext context)
        {
            base.Customize(modelBuilder, context);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    var defaultValueSql = property.FindAnnotation(DefaultValueSqlAnnotation)?.Value as string;
                    if (defaultValueSql == null ||
                        !defaultValueSql.Contains("uuid()", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    property.RemoveAnnotation(DefaultValueSqlAnnotation);
                    property.ValueGenerated = ValueGenerated.OnAdd;

                    if (property.ClrType == typeof(Guid) || property.ClrType == typeof(Guid?))
                    {
                        property.SetValueGeneratorFactory((_, _) => new GuidValueGenerator());
                    }
                    else if (property.ClrType == typeof(string))
                    {
                        property.SetValueGeneratorFactory((_, _) => new UuidStringValueGenerator());
                    }
                }
            }
        }


        private sealed class UuidStringValueGenerator : ValueGenerator<string>
        {
            public override bool GeneratesTemporaryValues => false;

            public override string Next(EntityEntry entry) => Guid.NewGuid().ToString();
        }
    }
}
