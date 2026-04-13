using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using NodaTime;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using QCore.QM.DTO.DataModel;
using QCore.QM.Common.Exceptions;
using QCore.QM.Common.Helper;
using PhoneNumbers;
using QCore.QM.DTO.ServicePoint;
using NodaTime.Extensions;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreAppointmentSettingMgr : IQCoreAppointmentSettingMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreAppointmentSettingMgr> _logger;
        private readonly INodaClock _clock;
        private readonly IConfiguration _configuration;
        private readonly IQCoreQueueMgr _queueMgr;
        private readonly IQCoreServiceMgr _serviceMgr;

        public QCoreAppointmentSettingMgr(QCoreContext context, ILogger<QCoreAppointmentSettingMgr> logger, IConfiguration configuration, INodaClock clock, IQCoreQueueMgr queueMgr, IQCoreServiceMgr serviceMgr)
        {
            _context = context;
            _logger = logger;
            _clock = clock;
            _configuration = configuration;
            _queueMgr = queueMgr;
            _serviceMgr = serviceMgr;
        }

        public async Task<AppointmentSetting> RetrieveAppropriateSettingsAsync(Service? service)
        {
            AppointmentSetting resultSetting = await _context.AppointmentSettings.SingleAsync(a => a.IsGlobalSetting);

            if (service != null)
            {
                var serviceAppointmentSetting = await _context.AppointmentSettings.SingleOrDefaultAsync(a => a.ServiceId == service.Id);

                if (serviceAppointmentSetting != null)
                {
                    resultSetting.StartTimeSG = serviceAppointmentSetting.StartTimeSG ?? resultSetting.StartTimeSG;
                    resultSetting.AppointmentPerSlot = serviceAppointmentSetting.AppointmentPerSlot ?? resultSetting.AppointmentPerSlot;
                    resultSetting.IntervalMins = serviceAppointmentSetting.IntervalMins ?? resultSetting.IntervalMins;
                    resultSetting.EarlyThresholdMins = serviceAppointmentSetting.EarlyThresholdMins ?? resultSetting.EarlyThresholdMins;
                    resultSetting.LateThresholdMins = serviceAppointmentSetting.LateThresholdMins ?? resultSetting.LateThresholdMins;
                    resultSetting.AvailableDaysAhead = serviceAppointmentSetting.AvailableDaysAhead ?? resultSetting.AvailableDaysAhead;
                    resultSetting.BlockOutDays = serviceAppointmentSetting.BlockOutDays ?? resultSetting.BlockOutDays;
                    resultSetting.TimeslotNumber = serviceAppointmentSetting.TimeslotNumber ?? resultSetting.TimeslotNumber;

                    //Filters
                    resultSetting.FilterMondays = serviceAppointmentSetting.FilterMondays ?? resultSetting.FilterMondays;
                    resultSetting.FilterTuesdays = serviceAppointmentSetting.FilterTuesdays ?? resultSetting.FilterTuesdays;
                    resultSetting.FilterWednesdays = serviceAppointmentSetting.FilterWednesdays ?? resultSetting.FilterWednesdays;
                    resultSetting.FilterThursdays = serviceAppointmentSetting.FilterThursdays ?? resultSetting.FilterThursdays;
                    resultSetting.FilterFridays = serviceAppointmentSetting.FilterFridays ?? resultSetting.FilterFridays;
                    resultSetting.FilterSaturdays = serviceAppointmentSetting.FilterSaturdays ?? resultSetting.FilterSaturdays;
                    resultSetting.FilterSundays = serviceAppointmentSetting.FilterSundays ?? resultSetting.FilterSundays;
                }
            }

            return resultSetting;
        }

        public async Task<AppointmentSetting> GetGlobalAppointmentSettingAsync()
        {
            AppointmentSetting globalSetting = await _context.AppointmentSettings.SingleAsync(a => a.IsGlobalSetting);

            return globalSetting;
        }

        public async Task<AppointmentSetting> GetServiceAppointmentSettingAsync(Guid serviceGuid)
        {
            var service = await _serviceMgr.GetAsync(serviceGuid);

            if (!service.AllowAppointments)
            {
                throw new ArgumentException("Provided service does not allow for appointments", nameof(serviceGuid));
            }

            AppointmentSetting? serviceSetting = await _context.AppointmentSettings.SingleOrDefaultAsync(a => a.ServiceId == service.Id );


            if (serviceSetting == null)
            {
                //service setting does not exists in db, return an empty appointment setting instead
                AppointmentSetting emptySetting = new AppointmentSetting
                {
                    Id = 0,
                    ServiceId = service.Id,
                };
                return emptySetting;
            }

            return serviceSetting;
        }

        public async Task<AppointmentSetting> EditGlobalAppointmentSettingAsync(EditGlobalAppointmentSettingDto input)
        {
            AppointmentSetting globalSetting = await _context.AppointmentSettings
                                                                 .AsTracking()
                                                                 .SingleAsync(a => a.IsGlobalSetting);

            globalSetting.StartTimeSG = input.StartTimeSG.ToLocalTime();
            globalSetting.AppointmentPerSlot = input.AppointmentPerSlot;
            globalSetting.IntervalMins = input.IntervalMins;
            globalSetting.EarlyThresholdMins = input.EarlyThresholdMins;
            globalSetting.LateThresholdMins = input.LateThresholdMins;
            globalSetting.AvailableDaysAhead = input.AvailableDaysAhead;
            globalSetting.BlockOutDays = input.BlockOutDays;
            globalSetting.TimeslotNumber = input.TimeslotNumber;

            //Filters
            globalSetting.FilterMondays = input.FilterMondays;
            globalSetting.FilterTuesdays = input.FilterTuesdays;
            globalSetting.FilterWednesdays = input.FilterWednesdays;
            globalSetting.FilterThursdays = input.FilterThursdays;
            globalSetting.FilterFridays = input.FilterFridays;
            globalSetting.FilterSaturdays = input.FilterSaturdays;
            globalSetting.FilterSundays = input.FilterSundays;

            _context.AppointmentSettings.Update(globalSetting);
            _context.SaveChanges();

            return globalSetting;
        }


        public async Task<AppointmentSetting> EditServiceAppointmentSettingAsync(EditServiceAppointmentSettingDto input)
        {
            var service = await _serviceMgr.GetAsync(input.ServiceGuid);

            AppointmentSetting? serviceSetting = await _context.AppointmentSettings.SingleOrDefaultAsync(a => a.ServiceId == service.Id
                                                                                                              && !a.IsGlobalSetting);

            if (!service.AllowAppointments)
            {
                throw new ArgumentException("Provided service does not allow for appointments", nameof(input.ServiceGuid));
            }

            bool settingNeedsToBeCreated = (serviceSetting == null);
            if (settingNeedsToBeCreated)
            {
                serviceSetting = new AppointmentSetting();
            }

            serviceSetting!.StartTimeSG = input.StartTimeSG?.ToLocalTime() ?? null;
            serviceSetting.AppointmentPerSlot = input.AppointmentPerSlot;
            serviceSetting.IntervalMins = input.IntervalMins;
            serviceSetting.EarlyThresholdMins = input.EarlyThresholdMins;
            serviceSetting.LateThresholdMins = input.LateThresholdMins;
            serviceSetting.AvailableDaysAhead = input.AvailableDaysAhead;
            serviceSetting.BlockOutDays = input.BlockOutDays;
            serviceSetting.TimeslotNumber = input.TimeslotNumber;

            //Filters
            serviceSetting.FilterMondays = input.FilterMondays;
            serviceSetting.FilterTuesdays = input.FilterTuesdays;
            serviceSetting.FilterWednesdays = input.FilterWednesdays;
            serviceSetting.FilterThursdays = input.FilterThursdays;
            serviceSetting.FilterFridays = input.FilterFridays;
            serviceSetting.FilterSaturdays = input.FilterSaturdays;
            serviceSetting.FilterSundays = input.FilterSundays;

            if(settingNeedsToBeCreated)
            {
                serviceSetting.ServiceId = service.Id;
                await _context.AppointmentSettings.AddAsync(serviceSetting);
            }
            else
                _context.AppointmentSettings.Update(serviceSetting);
            
            _context.SaveChanges();

            return serviceSetting;
        }

        public async Task<bool> DeleteServiceAppointmentSettingAsync(Guid serviceGuid)
        {
            var service = await _serviceMgr.GetAsync(serviceGuid);

            if (!service.AllowAppointments)
            {
                throw new ArgumentException("Provided service does not allow for appointments", nameof(serviceGuid));
            }

            AppointmentSetting? serviceSetting = await _context.AppointmentSettings.SingleOrDefaultAsync(a => a.ServiceId == service.Id && 
                                                                                                              !a.IsGlobalSetting);

            if (serviceSetting == null)
            {
                //service setting already does not exists in db
                //it's like it's already deleted
                return true;
            }

            _context.AppointmentSettings.Remove(serviceSetting);
            _context.SaveChanges();

            return true;
        }
    }
}
