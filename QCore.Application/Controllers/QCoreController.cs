using EMS.API.Hubs.IHubs;
using EMS.API.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.Identity;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QCoreController : ControllerBase
    {
        private readonly QCoreContext _context;
        private readonly IQCoreUserMgr _userMgr;
        private readonly IQCoreQueueMgr _queueMgr;
        private readonly IHubContext<DisplayHub, IDisplayHub> _displayHub;
        private readonly ILogger<QCoreController> _logger;
       


        public QCoreController(QCoreContext context, IQCoreQueueMgr queueMgr, IHubContext<DisplayHub, IDisplayHub> displayHub, IQCoreUserMgr userMgr, ILogger<QCoreController> logger)
        {
            _context = context;
            _queueMgr = queueMgr;
            _displayHub = displayHub;
            _logger = logger;
            _userMgr = userMgr;
            _context = context;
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


    }
}

