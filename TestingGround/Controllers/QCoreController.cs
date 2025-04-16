using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCore;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO;

namespace TestingGround.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QCoreController : ControllerBase
    {
        private readonly QcoreContext _context;

        private readonly IQueueMgr _queueMgr;


        public QCoreController(QcoreContext context, IQueueMgr queueMgr)
        {
            _context = context;
            _queueMgr = queueMgr;

        }

        [HttpGet("GetVersion")]
        public string GetVersion()
        {
            return IQCoreEngine.Version();
        }

        [HttpGet("GetQueues")]
        public async Task<List<QueueDto>> GetQueues()
        {
            return await _queueMgr.GetQueues();
            // return _context.Queues.ToList();
        }

        [HttpPost("Register")]
        public async Task<ActionResult<QueueDto>> Register()
        {
            var result = await _queueMgr.AddQueue();
            return Ok(result);

        }

        [HttpPost("CallNext")]
        public async Task<ActionResult<QueueDto?>> CallNext()
        {
            var result = await _queueMgr.CallNextAsync();

            return Ok(result);
        }
    }
}
