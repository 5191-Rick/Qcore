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

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IQCoreUserMgr _userMgr;
        private readonly ILogger<UserController> _logger;
        private readonly IJwtTokenMgr _jwtTokenMgr;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly IMapper _mapper;
        private readonly INodaClock _clock;
        private readonly UserManager<User> _identityUserMgr;
        private readonly IUserStore<User> _userStore;
       
        public UserController(IQCoreUserMgr userMgr, 
                                  ILogger<UserController> logger, 
                                  IJwtTokenMgr jwtTokenMgr, 
                                  IQCoreAuditMgr auditMgr, 
                                  INodaClock clock,
                                  UserManager<User> identityUserMgr,
                                  IUserStore<User> userStore,
                                  IMapper mapper )
        {
            _logger = logger;
            _userMgr = userMgr;
            _jwtTokenMgr = jwtTokenMgr;
            _auditMgr = auditMgr;
            _mapper = mapper;
            _clock = clock;
            _identityUserMgr = identityUserMgr;
            _userStore = userStore;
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
        [Authorize]
        public async Task<List<UserDto>> GetList()
        {
            List<User> users = await _userMgr.GetListAsync();
            var dtoList = _mapper.Map<List<UserDto>>(users);

            return dtoList;
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<UserDto> Create([FromBody] RegisterRequestDto data)
        {
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, RegisterRequestDto>(WebAudit.CreateInstance("Attempting to create new user...", AuditTypeEnum.CreationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            var username = data.UserName;

            if (string.IsNullOrEmpty(username))
            {
                throw new ArgumentException("Invalid user name!");
            }

            var user = new User();
            await _userStore.SetUserNameAsync(user, username, CancellationToken.None);
            var result = await _identityUserMgr.CreateAsync(user, data.Password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(result.ToString());
            }

            var dto = _mapper.Map<UserDto>(user);
            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance("User is created.", AuditTypeEnum.Create, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);

            return dto;
        }

        [HttpPut("Edit")]
        [Authorize]
        public async Task<UserDto> Edit([FromBody] EditUserRequestDto data)
        {

            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, EditUserRequestDto>(WebAudit.CreateInstance("Attempting to edit service point...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            var user = await _userMgr.GetAsync(data.Guid);
            var oldEntityDto = _mapper.Map<UserDto>(user);
            await _identityUserMgr.SetUserNameAsync(user, data.UserName);

            var editedUser = await _userMgr.GetAsync(data.Guid);
            var dto = _mapper.Map<UserDto>(editedUser);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance($"User of GUID {editedUser.Guid} has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, await GetContextUser()), oldEntityDto, dto);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to delete user of GUID {guid}...", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()));

            var entityToBeDeleted = await _userMgr.GetAsync(guid);

            var user = await _userMgr.GetAsync(guid);
            var result = await _identityUserMgr.DeleteAsync(user);

            if (!result.Succeeded)
            {
                return false;
            }

            var dto = _mapper.Map<UserDto>(user);

            await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance("User has been deleted.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);

            return true;
        }

        [HttpPut("AdminChangePassword")]
        [Authorize]
        public async Task<UserDto> AdminChangePassword([FromBody] AdminChangePasswordDto data)
        {
            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, AdminChangePasswordDto>(WebAudit.CreateInstance("Attempting to change user password...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            var user = await _userMgr.GetAsync(data.Guid);
            var oldEntityDto = _mapper.Map<UserDto>(user);
            var token = await _identityUserMgr.GeneratePasswordResetTokenAsync(user);
            var result = await _identityUserMgr.ResetPasswordAsync(user, token, data.NewPassword);

            var editedUser = await _userMgr.GetAsync(data.Guid);
            var dto = _mapper.Map<UserDto>(editedUser);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, UserDto>(WebAudit.CreateInstance($"Password of User of GUID {editedUser.Guid} has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, await GetContextUser()), oldEntityDto, dto);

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
                Username = user.UserName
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

