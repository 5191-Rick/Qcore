using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QCore.Database;
using QCore.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace QCore.Interface
{
    public interface IQCoreEngine
    {
        //System stuff
        public static string Version()
        {
            AssemblyInformationalVersionAttribute infoVersion = (AssemblyInformationalVersionAttribute)Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false).FirstOrDefault();
            if (infoVersion != null)
            {
                return infoVersion.InformationalVersion;
            }

            return "Unknown";
        }
        public static void Init(IServiceCollection service, IConfiguration Configuration)
        {
            service.AddDbContext<QcoreContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("QCore")));

            service.AddScoped<IQCoreEngine, QCoreEngine>();

        }

        //Functionalities
        public Task<List<QCore.Database.Queue>> GetQueues();
    }
}
