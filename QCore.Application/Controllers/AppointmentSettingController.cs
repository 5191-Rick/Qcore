using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using NuGet.Protocol;
using QCore.Infrastructure.Filters;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.Dto;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.ServicePoint;
using QCore.QM.Helpers;
using Swashbuckle.AspNetCore.Annotations;
using System.Buffers.Text;
using System.Reflection.Metadata.Ecma335;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AppointmentSettingController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreAppointmentSettingMgr _apptSettingMgr;
        private readonly IQCoreUserMgr _userMgr;

        private readonly INodaClock _clock;

        public AppointmentSettingController( 
                                        IQCoreAuditMgr auditMgr,
                                        IQCoreServiceMgr serviceMgr,
                                        IQCoreAppointmentSettingMgr apptSettingMgr,
                                        IQCoreUserMgr userMgr,
                                        IMapper mapper,
                                        INodaClock clock)
        {
            _mapper = mapper;
            _serviceMgr = serviceMgr;
            _apptSettingMgr = apptSettingMgr;
            _userMgr = userMgr;
            _clock = clock;
            _auditMgr = auditMgr;
        }

        [HttpGet("GetFromGlobal")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<AppointmentSettingDto> GetGlobalAppointmentSetting()
        {
            AppointmentSetting appSetting = await _apptSettingMgr.GetGlobalAppointmentSettingAsync();
            var dto = _mapper.Map<AppointmentSettingDto>(appSetting);
            return dto;
        }

        [HttpGet("GetFromService")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<AppointmentSettingDto> GetServiceAppointmentSetting(Guid serviceGuid)
        {
            AppointmentSetting appSetting = await _apptSettingMgr.GetServiceAppointmentSettingAsync(serviceGuid);
            var dto = _mapper.Map<AppointmentSettingDto>(appSetting);
            return dto;
        }

        [HttpPut("EditGlobal")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<AppointmentSettingDto> EditGlobal([FromBody] EditGlobalAppointmentSettingDto data)
        {
            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, EditGlobalAppointmentSettingDto>(WebAudit.CreateInstance("Attempting to edit global appointment setting...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            AppointmentSetting oldAppointmentSetting = await _apptSettingMgr.GetGlobalAppointmentSettingAsync();
            var oldDto = _mapper.Map<AppointmentSettingDto>(oldAppointmentSetting);

            AppointmentSetting appSetting = await _apptSettingMgr.EditGlobalAppointmentSettingAsync(data);
            var dto = _mapper.Map<AppointmentSettingDto>(appSetting);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, AppointmentSettingDto>(WebAudit.CreateInstance($"Global Appointment Setting has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, await GetContextUser()), oldDto, dto);

            return dto;
        }


        [HttpPut("EditService")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<AppointmentSettingDto> EditService([FromBody] EditServiceAppointmentSettingDto data)
        {
            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, EditServiceAppointmentSettingDto>(WebAudit.CreateInstance("Attempting to edit service appointment setting...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            AppointmentSetting oldAppointmentSetting = await _apptSettingMgr.GetServiceAppointmentSettingAsync(data.ServiceGuid);
            var oldDto = _mapper.Map<AppointmentSettingDto>(oldAppointmentSetting);

            AppointmentSetting appSetting = await _apptSettingMgr.EditServiceAppointmentSettingAsync(data);
            var dto = _mapper.Map<AppointmentSettingDto>(appSetting);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, AppointmentSettingDto>(WebAudit.CreateInstance($"Service Appointment Setting has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, await GetContextUser()), oldDto, dto);

            return dto;
        }

        [HttpDelete("DeleteFromService/{serviceGuid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<bool> Delete(Guid serviceGuid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to delete appointment setting for service of GUID {serviceGuid}...", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()));

            var appSettingToDelete = await _apptSettingMgr.GetServiceAppointmentSettingAsync(serviceGuid);
            var appSettingDeleted =  await _apptSettingMgr.DeleteServiceAppointmentSettingAsync(serviceGuid);
            var dto = _mapper.Map<AppointmentSettingDto>(appSettingToDelete);

            if (appSettingDeleted)
            {
                await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, AppointmentSettingDto>(WebAudit.CreateInstance("Service Appointment Setting has been deleted.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);
            }

            return appSettingDeleted;
        }

        [NonAction]
        private async Task<User> GetContextUser()
        {
            var claims = HttpContext?.User?.Claims;
            if (claims == null)
                throw new ArgumentException("Claims is null!", nameof(claims));
            
            var idClaim = claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
            if (idClaim == null)
                throw new ArgumentException("Claims do not contain User Id!", nameof(claims));
            
            int id = int.Parse(idClaim.Value);
            return await _userMgr.GetAsync(id);
        }
    }
}

