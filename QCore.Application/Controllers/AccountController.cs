using EMS.API.Hubs.IHubs;
using EMS.API.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using QCore.QM.Clock.Interface;

namespace QCore.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AccountController : ControllerBase
    {
        private readonly IQCoreUserMgr _userMgr;
        private readonly ILogger<AccountController> _logger;
        private readonly IJwtTokenMgr _jwtTokenMgr;
        private readonly SignInManager<User> _signInMgr;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;

       
        public AccountController(IQCoreUserMgr userMgr, ILogger<AccountController> logger, IJwtTokenMgr jwtTokenMgr, SignInManager<User> signInManager, INodaClock clock, IQCoreAuditMgr auditMgr)
        {
            _logger = logger;
            _userMgr = userMgr;
            _jwtTokenMgr = jwtTokenMgr;
            _auditMgr = auditMgr;
            _clock = clock;
            _signInMgr = signInManager;
        }

        [HttpGet("IsAuthenticated")]
        [AllowAnonymous]
        public async Task<bool> IsAuthenticated()
        {
            try
            {
                var user = await GetContextUser();
                if(user == null) 
                    return false;

                return true;
            }
            catch(Exception ex) 
            {
                return false;
            }
        }

        [HttpGet("IsSuperAdmin")]
        public async Task<bool> IsSuperAdmin()
        {
            var user = await GetContextUser();

            return user.IsSuperAdmin;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<Results<Ok<AccessTokenResponse>, EmptyHttpResult, ProblemHttpResult>> Login([FromBody] LoginRequestDto login, [FromQuery] bool? useSessionCookies)
        {
            var isPersistent = (useSessionCookies != true);
            _signInMgr.AuthenticationScheme = IdentityConstants.ApplicationScheme;

            var result = await _signInMgr.PasswordSignInAsync(login.UserName, login.Password, isPersistent, lockoutOnFailure: true);
    
            if (!result.Succeeded){
                await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Failure to log in as {login.UserName}", QM.Common.AuditTypeEnum.Login, _clock, QM.Common.ModuleEnum.Login, null ));
                return TypedResults.Problem(result.ToString(), statusCode: StatusCodes.Status401Unauthorized);
            }

            var user = await _userMgr.FindByUsernameAsync(login.UserName);

            if (user.IsDeleted)
            {
                await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Failure to log in as {login.UserName}", QM.Common.AuditTypeEnum.Login, _clock, QM.Common.ModuleEnum.Login, null ));
                return TypedResults.Problem(result.ToString(), statusCode: StatusCodes.Status401Unauthorized);
            }

            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance("User has logged in", QM.Common.AuditTypeEnum.Login, _clock, QM.Common.ModuleEnum.Login, user ));

            // The signInManager already produced the needed response in the form of a cookie or bearer token.
            return TypedResults.Empty;
        }


        [HttpPost("logout")]
        public async Task<Results<Ok<AccessTokenResponse>, EmptyHttpResult, ProblemHttpResult>> Logout()
        {
            await _signInMgr.SignOutAsync();

            // The signInManager already produced the needed response in the form of a cookie or bearer token.
            return TypedResults.Empty;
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

