using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QCore.BackgroundServices;
using QCore.QM.Clock.Implementation;
using QCore.QM.Clock.Interface;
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
            //var helloTechBaseAddress = builder.Configuration.GetValue<string>("HelloTech:BaseAddress");
            services.AddHttpClient<ISmsMgr, HelloTechSmsMgr>(client =>
            {
                //client.BaseAddress = new Uri(helloTechBaseAddress);
            });


            //register your services here
            services.AddScoped<IQCoreQueueMgr, QCoreQueueMgr>();
            services.AddScoped<IQCoreQueueStatusMgr, QCoreQueueStatusMgr>();
            services.AddScoped<IQCoreDisplayMgr, QCoreDisplayMgr>();
            services.AddScoped<IQCoreServiceMgr, QCoreServiceMgr>();
            services.AddScoped<IQCoreServicePointMgr, QCoreServicePointMgr>();
            services.AddScoped<IQCoreKioskMgr, QCoreKioskMgr>();
            services.AddScoped<IQCoreUserMgr, QCoreUserMgr>();
            services.AddScoped<IQCoreServerConfigMgr, QCoreServerConfigMgr>();
            services.AddScoped<IQCoreAuditMgr, QCoreAuditMgr>();
            services.AddScoped<IQCoreGreeterMgr, QCoreGreeterMgr>();
            services.AddScoped<IQCoreModuleMgr, QCoreModuleMgr>();
            services.AddScoped<IQCoreReportMgr, QCoreReportMgr>();
            services.AddScoped<INodaClock, NodaClock>();
            services.AddScoped<IJwtTokenMgr, JwtTokenMgr>();
            services.AddScoped<IEmailMgr, SmtpEmailMgr>();
            services.AddScoped<ISmsMgr, HelloTechSmsMgr>();
            services.AddScoped<IOtpMgr, OtpMgr>();
            services.AddScoped<IPhoneNumberMgr, PhoneNumberMgr>();
            services.AddScoped<IQCoreAppointmentMgr, QCoreAppointmentMgr>();
            services.AddScoped<IQCoreAppointmentSettingMgr, QCoreAppointmentSettingMgr>();
            services.AddScoped<IQCoreMediaMgr, QCoreMediaMgr>();


            services.AddAutoMapper(typeof(QueueProfile));
            services.AddAutoMapper(typeof(DisplayProfile));
            services.AddAutoMapper(typeof(KioskProfile));
            services.AddAutoMapper(typeof(ServiceProfile));
            services.AddAutoMapper(typeof(ServicePointProfile));
            services.AddAutoMapper(typeof(ModuleProfile));
            services.AddAutoMapper(typeof(UserProfile));
            services.AddAutoMapper(typeof(OtpProfile));
            services.AddAutoMapper(typeof(AppointmentProfile));
            services.AddAutoMapper(typeof(MediaProfile));


            // Add background services that runs automatically
            //services.AddSingleton<DailyEndOfDayCheckerBackgroundService>(); //This is needed to get changes when config is made
            //services.AddHostedService(p => p.GetRequiredService<DailyEndOfDayCheckerBackgroundService>());
            services.AddHostedService<QCoreQueueArchiveBackgroundService>();
            services.AddHostedService<QCoreCleanupQueuesAndServicesAtEodBackgroundService>();
        }


        /// <summary>
        /// Registers a <typeparamref name="TService"/> decorator on top of the previous registration of that type.
        /// </summary>
        /// <param name="decoratorFactory">Constructs a new instance based on the the instance to decorate and the <see cref="IServiceProvider"/>.</param>
        /// <param name="lifetime">If no lifetime is provided, the lifetime of the previous registration is used.</param>
        public static IServiceCollection AddDecorator<TService>(
            this IServiceCollection services,
            Func<IServiceProvider, TService, TService> decoratorFactory,
            ServiceLifetime? lifetime = null)
            where TService : class
        {
            // By convention, the last registration wins
            var previousRegistration = services.LastOrDefault(
                descriptor => descriptor.ServiceType == typeof(TService));

            if (previousRegistration is null)
                throw new InvalidOperationException($"Tried to register a decorator for type {typeof(TService).Name} when no such type was registered.");

            // Get a factory to produce the original implementation
            var decoratedServiceFactory = previousRegistration.ImplementationFactory;
            if (decoratedServiceFactory is null && previousRegistration.ImplementationInstance != null)
                decoratedServiceFactory = _ => previousRegistration.ImplementationInstance;
            if (decoratedServiceFactory is null && previousRegistration.ImplementationType != null)
                decoratedServiceFactory = serviceProvider => ActivatorUtilities.CreateInstance(
                    serviceProvider, previousRegistration.ImplementationType, Array.Empty<object>());

            if (decoratedServiceFactory is null) // Should be impossible
                throw new Exception($"Tried to register a decorator for type {typeof(TService).Name}, but the registration being wrapped specified no implementation at all.");

            var registration = new ServiceDescriptor(
                typeof(TService), CreateDecorator, lifetime ?? previousRegistration.Lifetime);

            services.Add(registration);

            return services;

            // Local function that creates the decorator instance
            TService CreateDecorator(IServiceProvider serviceProvider)
            {
                var decoratedInstance = (TService)decoratedServiceFactory(serviceProvider);
                var decorator = decoratorFactory(serviceProvider, decoratedInstance);
                return decorator;
            }
        }

        /// <summary>
        /// Registers a <typeparamref name="TService"/> decorator on top of the previous registration of that type.
        /// </summary>
        /// <param name="lifetime">If no lifetime is provided, the lifetime of the previous registration is used.</param>
        public static IServiceCollection AddDecorator<TService, TImplementation>(
            this IServiceCollection services,
            ServiceLifetime? lifetime = null)
            where TService : class
            where TImplementation : TService
        {
            return AddDecorator<TService>(
                services,
                (serviceProvider, decoratedInstance) =>
                    ActivatorUtilities.CreateInstance<TImplementation>(serviceProvider, decoratedInstance),
                lifetime);
        }
    }
}
