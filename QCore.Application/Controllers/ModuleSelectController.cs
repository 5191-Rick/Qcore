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
    public class ModuleSelectController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;
        private readonly IQCoreModuleMgr _moduleMgr;
        private readonly IQCoreGreeterMgr _greeterMgr;
        private readonly IQCoreServicePointMgr _servicePointMgr;
        private readonly IQCoreUserMgr _userMgr;

        public ModuleSelectController(IMapper mapper, 
                                      IQCoreAuditMgr auditMgr, 
                                      INodaClock clock, 
                                      IQCoreServicePointMgr servicePointMgr, 
                                      IQCoreGreeterMgr greeterMgr, 
                                      IQCoreModuleMgr moduleMgr,
                                      IQCoreUserMgr userMgr)
        {
            _mapper = mapper;
            _auditMgr = auditMgr;
            _clock = clock;
            _greeterMgr = greeterMgr;
            _moduleMgr = moduleMgr;
            _servicePointMgr = servicePointMgr;
            _userMgr = userMgr;
        }

        [HttpGet("GetUserModuleList")]
        [Authorize]
        public async Task<List<QCoreModuleDto>> GetUserModuleList()
        {
            var user = await GetContextUser();

            List<Module> modules = await _moduleMgr.GetUserAccessibleModulesAsync(user);
            var dtoList = _mapper.Map<List<QCoreModuleDto>>(modules);

            return dtoList;
        }

        [HttpGet("GetServicePointList")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<List<QCoreServicePointDto>> GetServicePointList()
        {
            List<ServicePoint> servicePoint = await _servicePointMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServicePointDto>>(servicePoint);

            return dtoList;
        }


        /*
        [HttpGet("GetList")]
        [Authorize]
        public async Task<List<QCoreModuleDto>> GetList()
        {
            List<Module> modules = await _moduleMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreModuleDto>>(modules);

            return dtoList;
        }

        [HttpGet("GetServicePointList")]
        [Authorize]
        public async Task<List<QCoreServicePointDto>> GetServicePointList()
        {
            List<ServicePoint> servicePoints = await _servicePointMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServicePointDto>>(servicePoints);

            return dtoList;
        }
        */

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

