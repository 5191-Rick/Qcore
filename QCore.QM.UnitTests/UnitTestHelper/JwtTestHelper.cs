using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QCore.QM.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using QCore.QM.DAL.Implementation;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using TestingGrounds.DAL.Identity;

namespace QCore.QM.UnitTests.UnitTestHelper
{
    public static class JwtTestHelper
    {
        public static void EnsureReferenceData(QCoreContext context)
        {
            context.Database.EnsureCreated();
        }

        public static IConfiguration CreateMockConfiguration()
        {
            return new ConfigurationBuilder().Build();
        }

        public static IConfiguration CreateJwtConfiguration()
        {
            var settings = new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "QCoreUnitTestIssuer",
                ["Jwt:Audience"] = "QCoreUnitTestAudience",
                ["Jwt:SecretKey"] = "QCoreUnitTestSecretKey_MustBeAtLeast64BytesForHmacSha512_Algorithm_1234567890_ABCDEF"
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();
        }

        public static QCoreUserMgr CreateUserMgr(
            QCoreContext context,
            IQCoreModuleMgr? moduleMgr = null)
        {
            var store = new CustomUserStore(context);
            var logger = QueueTestHelper.CreateMockLogger<QCoreUserMgr>().Object;
            var options = Options.Create(new IdentityOptions
            {
                Password = new PasswordOptions
                {
                    RequireDigit = false,
                    RequireLowercase = false,
                    RequireUppercase = false,
                    RequireNonAlphanumeric = false,
                    RequiredLength = 4
                }
            });

            var moduleMgrInstance = moduleMgr ?? new QCoreModuleMgr(
                context,
                QueueTestHelper.CreateMockLogger<QCoreModuleMgr>().Object,
                Mock.Of<IQCoreAuditMgr>());

            return new QCoreUserMgr(
                context,
                logger,
                store,
                store,
                options,
                new PasswordHasher<User>(),
                Array.Empty<IUserValidator<User>>(),
                Array.Empty<IPasswordValidator<User>>(),
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                new ServiceCollection().BuildServiceProvider(),
                moduleMgrInstance);
        }

        public static async Task<User> SeedUserWithModulesAsync(
            QCoreContext context,
            params ModuleEnum[] modules)
        {
            var user = await QueueTestHelper.SeedUserAsync(context);

            if (modules.Length > 0)
            {
                var moduleEntities = await context.Modules
                    .Where(m => modules.Select(e => (int)e).Contains(m.Id))
                    .ToListAsync();

                user.Modules = moduleEntities;
                await context.SaveChangesAsync();
            }

            return user;
        }
    }
}
