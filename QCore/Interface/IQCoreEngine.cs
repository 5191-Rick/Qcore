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
        public static IServiceCollection Init(IServiceCollection service, string qEngineConnectionString)
        {
            service.AddDbContext<QcoreContext>(options =>
                options.UseSqlServer(qEngineConnectionString));

            service.AddScoped<IQCoreEngine, QCoreEngine>();

            return service;
        }

        //Functionalities
        public Task<List<QCore.Database.Queue>> GetQueues();
    }
}
