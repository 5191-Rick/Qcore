using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace QCore.QM.Database
{
    public class QcoreContextFactory : IDesignTimeDbContextFactory<QcoreContext>
    {
    

        public QcoreContext CreateDbContext(string[] args)
        {
             IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("dotnetMigration.json")
                .Build();
            var connectionString = configuration.GetConnectionString("QCore");


            var optionsBuilder = new DbContextOptionsBuilder<QcoreContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new QcoreContext(optionsBuilder.Options);

          
        }
    }
}



//This code is needed to create a Migration script and also update the database 