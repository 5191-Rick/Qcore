using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DAL.Interface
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

        //Functionalities
        public Task<List<QCore.QM.Database.Queue>> GetQueues();
    }
}
