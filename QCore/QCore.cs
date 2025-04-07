using System.Reflection;

namespace QCore
{
    public class QCore
    {
        public bool Init()
        {
            Console.WriteLine("Test");

            return true;    
        }

        public static string Version()
        {
            AssemblyInformationalVersionAttribute infoVersion = (AssemblyInformationalVersionAttribute)Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false).FirstOrDefault();
            if (infoVersion != null)
            {
                return infoVersion.InformationalVersion;
            }

            return "Unknown";
        }
    }
}
