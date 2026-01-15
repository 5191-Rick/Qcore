using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Microsoft.Extensions.Hosting;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using QCore.QM.DAL.Interface;
using QCore.QM.Common;
using QCore.QM.Clock.Interface;
using NodaTime;
using NodaTime.Text;
using System.Globalization;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.SignalR;

namespace QCore.BackgroundServices
{
    public sealed class QCoreCleanupQueuesAndServicesAtEodBackgroundService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly ILogger<QCoreCleanupQueuesAndServicesAtEodBackgroundService> _logger;
        private readonly IServiceScopeFactory _serviceScopedFactory;
        private readonly IHubContext<DisplayHub, IDisplayHub> _displayHub;

        private bool _recheckVariables;
        private Instant _nextRecheckTime;
        private Instant _nextCleanupTime;
        private Instant _startOfNextDay;

        //private bool _recheckSystemVariablesTime = true;

        public QCoreCleanupQueuesAndServicesAtEodBackgroundService(
            IHubContext<DisplayHub, IDisplayHub> displayHub,
            ILogger<QCoreCleanupQueuesAndServicesAtEodBackgroundService> logger, 
            IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _serviceScopedFactory = serviceScopeFactory;
            _displayHub = displayHub;
        }

        private async Task RetrieveEndOutstandingQueuesTimeAsync(IQCoreServerConfigMgr serverConfigMgr, INodaClock clock)
        {
            var archivingTime = (await serverConfigMgr.GetCleanupQueuesAndServicesTime());

            var culture = (CultureInfo) CultureInfo.InvariantCulture.Clone();
            var pattern = LocalTimePattern.Create("HH:mm", culture);
            var retrievedTime = pattern.Parse(archivingTime.ToString("HH:mm")).Value;

            var newInstant = clock.ToInstant(clock.LocalNow.Date.At(retrievedTime)).GetValueOrDefault();

            if (newInstant != _nextCleanupTime)
            {
                if (clock.Now < newInstant)
                {
                    //Just set archiving time to upcoming time today
                    _nextCleanupTime = newInstant;
                }
                else
                {
                    //Time has already passed for the day
                    //Set it to the upcoming time tmr
                    _nextCleanupTime = newInstant.PlusDays(1);
                }
            }

            //Set next time to recheck variable to next midnight
            _nextRecheckTime = clock.ToInstant(clock.LocalNow.PlusDays(1).Date.AtMidnight()).GetValueOrDefault();
            _recheckVariables = false;
        }

        public async Task RecheckTime()
        {
            _recheckVariables = true;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                using IServiceScope scope = _serviceScopedFactory.CreateScope();

                var clock = scope
                    .ServiceProvider
                    .GetRequiredService<INodaClock>();

                //IQCoreServerConfigMgr serverConfigMgr,

                var queueMgr = scope
                    .ServiceProvider
                    .GetRequiredService<IQCoreQueueMgr>();

                var serverConfigMgr = scope
                    .ServiceProvider
                    .GetRequiredService<IQCoreServerConfigMgr>();

                await RetrieveEndOutstandingQueuesTimeAsync(serverConfigMgr, clock);

                while (!stoppingToken.IsCancellationRequested)
                {
                    Instant now = clock.Now;

                    if(_recheckVariables || now > _nextRecheckTime)
                    {
                        await RetrieveEndOutstandingQueuesTimeAsync(serverConfigMgr, clock);
                    }

                    if(_nextCleanupTime < now)
                    {
                        _logger.LogInformation("Cleaning up Queues and Services...");

                        try
                        {
                            await queueMgr.CleanupQueuesAndServicesAsync();
                        }
                        catch (Exception ex) {
                            _logger.LogError(ex.Message);

                            if (ex.InnerException is not null)
                                _logger.LogError(ex.InnerException.Message);
                        }
                        finally
                        {
                            _nextCleanupTime = _nextCleanupTime.Plus(Duration.FromDays(1));
                        }

                        _logger.LogInformation("Cleanup of Queues and Services for the day completed!");
                    }

                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                // When the stopping token is canceled, for example, a call made from services.msc,
                // we shouldn't exit with a non-zero exit code. In other words, this is expected...
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Message}", ex.Message);
                throw;
            }
        }
    }
}

