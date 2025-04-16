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
            var connectionString = configuration.GetConnectionString("ConnectionString");


            var optionsBuilder = new DbContextOptionsBuilder<QcoreContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new QcoreContext(optionsBuilder.Options);

          
        }
    }
}



//This code is needed to create a Migration script and also update the database 
//else will have this error. Unable to create a 'DbContext' of type 'RuntimeType'. The exception 'Unable to resolve service for type
//'Microsoft.EntityFrameworkCore.DbContextOptions`1[QCore.QM.Database.QcoreContext]' while attempting to activate 'QCore.QM.Database.QcoreContext'.'
//was thrown while attempting to create an instance. For the different patterns supported at design time, see https://go.microsoft.com/fwlink/?linkid=851728