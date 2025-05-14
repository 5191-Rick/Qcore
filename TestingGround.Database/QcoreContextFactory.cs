using Castle.Core.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.Helper;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using TestingGround.Database;

namespace TestingGround.Database
{
    public class QcoreContextFactory : IDesignTimeDbContextFactory<QCoreContext>
    {
        public QCoreContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("dotnetMigration.json")
               .Build();
            var connectionString = configuration.GetConnectionString("QCore");

            var optionsBuilder = new DbContextOptionsBuilder<QCoreContextBase>();
            optionsBuilder.UseSqlServer(connectionString,
                                         x => x.UseNodaTime()
                                       );
                          //.UseSeeding(SeedFunc)
                          //.UseAsyncSeeding(SeedFuncAsync);

            QCoreContext ctx = new QCoreContext(optionsBuilder.Options);

            return ctx;
        }

        #region UseSeeding UseSeedingAsync implementation
        //Disabled due to use of UseData, but use this for seeding data that
        //requires database checks etc
        /*
        private void SeedFunc(QcoreContext ctx, bool storeManagementPerformed)
        {
            SeedQueueStatus(ctx, storeManagementPerformed);
        }

        private async Task SeedFuncAsync(QcoreContext ctx, bool storeManagementPerformed, CancellationToken token)
        {
            await SeedQueueStatusAsync(ctx, storeManagementPerformed, token);
        }

        //Note this has to be similar to the asynchronous version
        private void SeedQueueStatus(QcoreContext ctx, bool storeManagementPerformed)
        {
            //Seed queue statuses
            List<int> queueStatusEnumIdList = GetQueueStatusListFromEnum();

            var queueStatusIdList = ctx.QueueStatuses.Select(x => x.Id).ToList();
            var missingQueueStatuses = queueStatusEnumIdList.Except(queueStatusIdList).ToList();

            foreach (var queueStatusId in missingQueueStatuses)
            {
                AddQueueStatus((QueueStatusEnum)queueStatusId, ctx);
            }

            if (missingQueueStatuses.Any())
                IdentityHelpers.SaveChangesWithIdentityInsert<QueueStatus>(ctx);
        }

        //Note this has to be similar to the synchronous version
        private async Task SeedQueueStatusAsync(QcoreContext ctx, bool storeManagementPerformed, CancellationToken token)
        {
            List<int> queueStatusEnumIdList = GetQueueStatusListFromEnum();

            var queueStatusIdList = await ctx.QueueStatuses.Select(x => x.Id).ToListAsync();
            var missingQueueStatuses = queueStatusEnumIdList.Except(queueStatusIdList).ToList();

            foreach (var queueStatusId in missingQueueStatuses)
            {
                await AddQueueStatusAsync((QueueStatusEnum)queueStatusId, ctx);
            }

            if (missingQueueStatuses.Any())
                await IdentityHelpers.SaveChangesWithIdentityInsertAsync<QueueStatus>(ctx);
        }

        private List<int> GetQueueStatusListFromEnum()
        {
            return Enum.GetValues(typeof(QueueStatusEnum))
                .Cast<QueueStatusEnum>()
                .Select(v => (int)v)
                .ToList();
        }
        private QueueStatus CreateQueueStatusEntity(QueueStatusEnum queueStatusEnum)
        {
            // Creates a TextInfo based on the "en-US" culture.
            TextInfo myTI = new CultureInfo("en-US",false).TextInfo;

            string name = myTI.ToTitleCase(queueStatusEnum.ToString());
            string description = "Description for " + name;

            QueueStatus queueStatus = new QueueStatus()
            {
                Id = (int)queueStatusEnum,
                Name = name,
                Description = description
            };
            return queueStatus;
        }


        private void AddQueueStatus(QueueStatusEnum queueStatusEnum, QcoreContext ctx)
        {
            QueueStatus queueStatus = CreateQueueStatusEntity(queueStatusEnum);

            ctx.QueueStatuses.Add(queueStatus);
        }

        private async Task AddQueueStatusAsync(QueueStatusEnum queueStatusEnum, QcoreContext ctx)
        {
            QueueStatus queueStatus = CreateQueueStatusEntity(queueStatusEnum);

            await ctx.QueueStatuses.AddAsync(queueStatus);
        }
        */
        #endregion
    }
}



//This code is needed to create a Migration script and also update the database 