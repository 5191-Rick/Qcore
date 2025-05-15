using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCore;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO;
using TestingGround.Database;

namespace TestingGround.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QCoreController : ControllerBase
    {
        private readonly QCoreContext _context;

        private readonly IQueueMgr _queueMgr;


        public QCoreController(QCoreContext context, IQueueMgr queueMgr)
        {
            _context = context;
            _queueMgr = queueMgr;

        }

        [HttpGet("GetVersion")]
        [AllowAnonymous]
        public string GetVersion()
        {
            return IQCoreEngine.Version();
        }

        
        [HttpGet("GetQueues")]
        public async Task<List<QCoreQueueDto>> GetQueues()
        {
            var queues = await _queueMgr.GetQueues();
            return queues;
            // return _context.Queues.ToList();
        }

        [HttpPost("CreateQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> Register()
        {
            var result = await _queueMgr.AddQueue();
            return Ok(result);

        }

        [HttpPost("CallNext")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto?>> CallNext()
        {
            var result = await _queueMgr.CallNextAsync();

            return Ok(result);
        }

    }
}

