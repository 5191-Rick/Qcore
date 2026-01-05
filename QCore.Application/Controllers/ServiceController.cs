using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCore;
using QCore.Infrastructure.Filters;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.Security.Claims;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ServiceController : ControllerBase
    {
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;
        private readonly IQCoreUserMgr _userMgr;

        public ServiceController(IQCoreServiceMgr serviceMgr, IMapper mapper, IQCoreAuditMgr auditMgr, INodaClock clock, IQCoreUserMgr userMgr)
        {
            _serviceMgr = serviceMgr;
            _mapper = mapper;
            _auditMgr = auditMgr;
            _clock = clock;
            _userMgr = userMgr;
        }

        [HttpGet("Get/{guid}")]
        [Authorize]
        public async Task<QCoreServiceDto> Get(Guid guid)
        {
            Service service = await _serviceMgr.GetAsync(guid);
            var dto = _mapper.Map<QCoreServiceDto>(service);

            return dto;
        }


        [HttpGet("GetList")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<List<QCoreServiceDto>> GetList()
        {
            List<Service> services = await _serviceMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServiceDto>>(services);

            return dtoList;
        }

        [HttpPost("Create")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<QCoreServiceDto> Create(QCoreServiceCreateDto data)
        {
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, QCoreServiceCreateDto>(WebAudit.CreateInstance("Attempting to create new service...", AuditTypeEnum.CreationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            Service service = await _serviceMgr.CreateAsync(data);
            var dto = _mapper.Map<QCoreServiceDto>(service);

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, QCoreServiceDto>(WebAudit.CreateInstance("Service is created.", AuditTypeEnum.Create, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);

            return dto;
        }

        [HttpPut("Edit")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<QCoreServiceDto> Edit([FromBody] QCoreServiceEditDto data)
        {
            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, QCoreServiceEditDto>(WebAudit.CreateInstance("Attempting to edit service...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            var oldEntity = await _serviceMgr.GetAsync(data.Guid);
            var oldEntityDto = _mapper.Map<QCoreServiceDto>(oldEntity);

            Service service = await _serviceMgr.EditAsync(data);
            var dto = _mapper.Map<QCoreServiceDto>(service);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, QCoreServiceDto>(WebAudit.CreateInstance($"Service of GUID {service.Guid} has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, await GetContextUser()), oldEntityDto, dto);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to delete service of GUID {guid}...", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()));

            var entityToBeDeleted = await _serviceMgr.GetAsync(guid);
            var entityDeleted =  await _serviceMgr.DeleteAsync(guid);
            var dto = _mapper.Map<QCoreServiceDto>(entityToBeDeleted);

            if (entityDeleted)
            {
                await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, QCoreServiceDto>(WebAudit.CreateInstance("Service has been deleted.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);
            }

            return entityDeleted;
        }

        [NonAction]
        private async Task<User> GetContextUser()
        {
            var claims = HttpContext?.User?.Claims;

            if (claims == null)
                throw new ArgumentException("Claims is null!", nameof(claims));

            var idClaim = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            if (idClaim == null)
                throw new ArgumentException("Claims do not contain User Id!", nameof(claims));
            int id = int.Parse(idClaim.Value);

            return await _userMgr.GetAsync(id);
        }
    }
}

