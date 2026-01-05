using EMS.API.Hubs.IHubs;
using EMS.API.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.Identity;
using System.Security.Claims;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class QCoreController : ControllerBase
    {
        private readonly IQCoreUserMgr _userMgr;
        private readonly ILogger<QCoreController> _logger;
        private readonly IJwtTokenMgr _jwtTokenMgr;
       
        public QCoreController(IQCoreUserMgr userMgr, ILogger<QCoreController> logger, IJwtTokenMgr jwtTokenMgr)
        {
            _logger = logger;
            _userMgr = userMgr;
            _jwtTokenMgr = jwtTokenMgr;
        }

        [HttpGet("GetVersion")]
        [AllowAnonymous]
        public string GetVersion()
        {
            _logger.LogDebug($"Version: {IQCoreEngine.Version()}");

            return IQCoreEngine.Version();
        }

        [HttpGet("GetUserIp")]
        [AllowAnonymous]
        public string? GetUserIp()
        {
            return Request.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unable to retrieve IP address";
        }

        [HttpPost("CreateJwtToken")]
        [AllowAnonymous]
        public async Task<string> CreateJwtToken()
        {
            List<Tuple<string,string>> claims = new List<Tuple<string,string>>();
            claims.Add(Tuple.Create(ClaimTypes.Sid, "1"));
            claims.Add(Tuple.Create(ClaimTypes.Name, "Kiosk Name"));

            var jwt = await _jwtTokenMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromSeconds(10));
            return jwt;
        }

        [HttpPost("ValidateJwtToken")]
        [AllowAnonymous]
        public async Task<bool> ValidateJwtToken(string token)
        {
            var retrievedClaims = await _jwtTokenMgr.VerifyJwtTokenAsync(token);
            return true;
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


    }
}

