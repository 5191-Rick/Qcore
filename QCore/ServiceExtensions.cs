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
        public static void QCoreServicesInit<TQueueMgr>(this IServiceCollection services, string qEngineConnectionString)
            where TQueueMgr : QCoreQueueMgr
        {
            //register your services here
            services.AddDbContext<QCoreContextBase>(options =>
            {
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                options.UseSqlServer(qEngineConnectionString, x => x.UseNodaTime());
            });


            services.AddScoped<IQCoreQueueMgr, TQueueMgr>();
            services.AddScoped<IQCoreQueueStatusMgr, QCoreQueueStatusMgr>();
            services.AddScoped<IQCoreDisplayMgr, QCoreDisplayMgr>();
            services.AddScoped<IQCoreServiceMgr, QCoreServiceMgr>();
            services.AddScoped<IQCoreServicePointMgr, QCoreServicePointMgr>();
            //services.AddScoped<IQCoreKioskMgr, QCoreKioskMgr>();
            services.AddScoped<INodaClock, NodaClock>();

            services.AddAutoMapper(typeof(QueueProfile));
            services.AddAutoMapper(typeof(DisplayProfile));
            services.AddAutoMapper(typeof(KioskProfile));
            services.AddAutoMapper(typeof(ServiceProfile));
            services.AddAutoMapper(typeof(ServicePointProfile));
        }

        public static void QCoreServicesInit(this IServiceCollection services, string qEngineConnectionString)
        {
            QCoreServicesInit<QCoreQueueMgr>(services, qEngineConnectionString);
        }

        /*
        public static void QCoreAppInit(this WebApplication app)
        {
            //app.MapIdentityApi<IdentityUser>();
        }
        */
    }
}
