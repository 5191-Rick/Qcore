using EMS.API.Hubs.IHubs;
using EMS.API.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.Identity;
using System.Security.Claims;
using AutoMapper;
using QCore.QM.Common;
using QCore.QM.Clock.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Diagnostics;
using QCore.Infrastructure.Filters;
using QCore.QM.DTO.DataModel;
using System.Net;
using QCore.QM.Common.Exceptions;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class UserController : ControllerBase
    {
        private readonly IQCoreUserMgr _userMgr;
        private readonly ILogger<UserController> _logger;
        private readonly IJwtTokenMgr _jwtTokenMgr;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly IQCoreModuleMgr _moduleMgr;
        private readonly IMapper _mapper;
        private readonly INodaClock _clock;
       
        public UserController(IQCoreUserMgr userMgr, 
                                  ILogger<UserController> logger, 
                                  IJwtTokenMgr jwtTokenMgr, 
                                  IQCoreAuditMgr auditMgr, 
                                  IQCoreModuleMgr moduleMgr, 
                                  INodaClock clock,
                                  IMapper mapper )
        {
            _logger = logger;
            _userMgr = userMgr;
            _jwtTokenMgr = jwtTokenMgr;
            _auditMgr = auditMgr;
            _moduleMgr = moduleMgr;
            _mapper = mapper;
            _clock = clock;
        }

        [HttpGet("Get/{guid}")]
        [Authorize]
        public async Task<UserDto> Get(Guid guid)
        {
            User user = await _userMgr.GetAsync(guid);
            var dto = _mapper.Map<UserDto>(user);

            return dto;
        }

        [HttpGet("GetList")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<List<UserDto>> GetList()
        {
            List<User> users = await _userMgr.GetListAsync();
            var dtoList = _mapper.Map<List<UserDto>>(users);

            return dtoList;
        }

        [HttpGet("GetAvailableUserModuleList")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<List<QCoreModuleDto>> GetAvailableUserModuleList()
        {
            var user = await GetContextUser();

            List<Module> modules = await _moduleMgr.GetAccessibleModulesAsync();
            var dtoList = _mapper.Map<List<QCoreModuleDto>>(modules);

            return dtoList;
        }

        [HttpPost("Create")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<ActionResult<UserDto>> Create([FromBody] RegisterRequestDto data)
        {
            var callingUser = await GetContextUser();
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, RegisterRequestDto>(WebAudit.CreateInstance("Attempting to create new user...", AuditTypeEnum.CreationData, _clock, ModuleEnum.Configuration, callingUser), data);

            if (!callingUser.IsSuperAdmin && data.IsSuperAdmin)
            {
                return BadRequest("SuperAdmins can only be created if calling user is a SuperAdmin as well.");
            }

            var user = await _userMgr.CreateAsync(data);

            var dto = _mapper.Map<UserDto>(user);
            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance("User is created.", AuditTypeEnum.Create, _clock, ModuleEnum.Configuration, callingUser), dto);

            return dto;
        }

        [HttpPut("Edit")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<ActionResult<UserDto>> Edit([FromBody] EditUserRequestDto data)
        {
            var callingUser = await GetContextUser();
            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, EditUserRequestDto>(WebAudit.CreateInstance("Attempting to edit service point...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, callingUser), data);

            if (!callingUser.IsSuperAdmin && data.IsSuperAdmin)
            {
                return BadRequest("SuperAdmins can only be edited if calling user is a SuperAdmin as well.");
            }

            var user = await _userMgr.GetAsync(data.Guid);
            var oldEntityDto = _mapper.Map<UserDto>(user);

            if (user.IsSuperAdmin && !data.IsSuperAdmin && !callingUser.IsSuperAdmin)
            {
                return BadRequest("SuperAdmin permission can only be removed if calling user is a SuperAdmin.");
            }

            var editedUser = await _userMgr.EditAsync(data);
            var dto = _mapper.Map<UserDto>(editedUser);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance($"User of GUID {editedUser.Guid} has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, callingUser), oldEntityDto, dto);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to delete user of GUID {guid}...", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()));

            var entityToBeDeleted = await _userMgr.GetAsync(guid);

            var success = await _userMgr.DeleteAsync(guid);

            var dto = _mapper.Map<UserDto>(entityToBeDeleted);
            if (success)
            {
                await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance("User has been deleted.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);
            }
            else
            { 
                await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance("Failed to delete user.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);
            }

            return true;
        }

        [HttpPut("ChangePassword")]
        [Authorize]
        public async Task<UserDto> ChangePassword([FromBody] ChangePasswordDto data)
        {
            var contextUser = await GetContextUser();
            //await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, ChangePasswordDto>(WebAudit.CreateInstance("Attempting to change user password...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, contextUser), data);

            var oldEntityDto = _mapper.Map<UserDto>(contextUser);

            var editedUser = await _userMgr.ChangePasswordAsync(contextUser, data);
            var dto = _mapper.Map<UserDto>(editedUser);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance($"Password of User of GUID {editedUser.Guid} has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, await GetContextUser()), oldEntityDto, dto);

            return dto;
        }

        [HttpPut("AdminChangePassword")]
        [Authorize]
        public async Task<ActionResult<UserDto>> AdminChangePassword([FromBody] AdminChangePasswordDto data)
        {
            var contextUser = await GetContextUser();
            if (!contextUser.IsSuperAdmin)
            {
                throw new ForbiddenAccessException("Only Super Admin can use this feature");
            }

            //await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, AdminChangePasswordDto>(WebAudit.CreateInstance("Attempting to change user password as a superadmin...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, contextUser), data);

            var user = await _userMgr.GetAsync(data.Guid);
            var oldEntityDto = _mapper.Map<UserDto>(user);

            var editedUser = await _userMgr.AdminChangePasswordAsync(data);
            var dto = _mapper.Map<UserDto>(editedUser);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance($"Password of User of GUID {editedUser.Guid} has been edited by a superadmin.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, contextUser), oldEntityDto, dto);

            return dto;
        }

        [HttpGet("UserContext")]
        [Authorize]
        public async Task<ActionResult<UserContextDto>> GetUserContext()
        {
            var user = await GetContextUser();
            return Ok(new UserContextDto 
            {
                Guid = user.Guid,
                Username = user.DisplayName
            });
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

        [NonAction]
        private ValidationProblem CreateValidationProblem(string errorCode, string errorDescription) =>
            TypedResults.ValidationProblem(new Dictionary<string, string[]> {
            { errorCode, [errorDescription] }
            });

        [NonAction]
        private ValidationProblem CreateValidationProblem(IdentityResult result)
        {
            // We expect a single error code and description in the normal case.
            // This could be golfed with GroupBy and ToDictionary, but perf! :P
            Debug.Assert(!result.Succeeded);
            var errorDictionary = new Dictionary<string, string[]>(1);

            foreach (var error in result.Errors)
            {
                string[] newDescriptions;

                if (errorDictionary.TryGetValue(error.Code, out var descriptions))
                {
                    newDescriptions = new string[descriptions.Length + 1];
                    Array.Copy(descriptions, newDescriptions, descriptions.Length);
                    newDescriptions[descriptions.Length] = error.Description;
                }
                else
                {
                    newDescriptions = [error.Description];
                }

                errorDictionary[error.Code] = newDescriptions;
            }

            return TypedResults.ValidationProblem(errorDictionary);
        }


    }
}

