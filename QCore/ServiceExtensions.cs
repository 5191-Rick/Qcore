using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QCore.QM.DAL.Implementation;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.Mapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore
{
    public static class ServicesExtensions
    {
        public static void QCoreServicesInit(this IServiceCollection services, string qEngineConnectionString)
        {
            //register your services here
            services.AddDbContext<QCoreContextBase>(options =>
                options.UseSqlServer(qEngineConnectionString, x => x.UseNodaTime()));

            services.AddScoped<IQueueMgr, QueueMgr>();
            services.AddScoped<INodaClock, NodaClock>();

            services.AddAutoMapper(typeof(QueueProfile));
        }

        /*
        public static void QCoreAppInit(this WebApplication app)
        {
            //app.MapIdentityApi<IdentityUser>();
        }
        */
    }
}
