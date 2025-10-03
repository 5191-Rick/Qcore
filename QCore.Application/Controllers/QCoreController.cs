using EMS.API.Hubs.IHubs;
using EMS.API.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QCoreController : ControllerBase
    {
        private readonly QCoreContext _context;

        private readonly IQCoreQueueMgr _queueMgr;
        private readonly IHubContext<DisplayHub, IDisplayHub> _displayHub;
        private readonly ILogger<QCoreController> _logger;


        public QCoreController(QCoreContext context, IQCoreQueueMgr queueMgr, IHubContext<DisplayHub, IDisplayHub> displayHub, ILogger<QCoreController> logger)
        {
            _context = context;
            _queueMgr = queueMgr;
            _displayHub = displayHub;
            _logger = logger;
        }

        [HttpGet("GetVersion")]
        [AllowAnonymous]
        public string GetVersion()
        {
            _logger.LogDebug($"Version: {IQCoreEngine.Version()}");

            return IQCoreEngine.Version();
        }


        /*
        [HttpPost("CallNext")]
        //[Authorize]
        public async Task<ActionResult<QCoreQueueDto?>> CallNext()
        {
            var result = await _queueMgr.CallNextAsync();

            await _displayHub.Clients.All.QueueStatusChanged();

            return Ok(result);
        }
        */

    }
}

