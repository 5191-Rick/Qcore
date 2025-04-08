using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace QCore.Interface
{
    internal interface IQCoreEngine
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
        public bool Init(IServiceCollection service, IConfiguration Configuration);

        //Functionalities
        public Task<List<QCore.Database.Queue>> GetQueues();
    }
}
