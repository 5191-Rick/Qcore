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
        public static void QCoreInit(this IServiceCollection services, string qEngineConnectionString)
        {
            // register your services here
            services.AddDbContext<QcoreContext>(options =>
                options.UseSqlServer(qEngineConnectionString));

            services.AddScoped<IQCoreEngine, QCoreEngine>();
            services.AddScoped<IRegisterQueue, RegisterQueue>();
            services.AddScoped<ICallQueue, CallQueue>();

            services.AddAutoMapper(typeof(QueueProfile));
        }
    }
}
