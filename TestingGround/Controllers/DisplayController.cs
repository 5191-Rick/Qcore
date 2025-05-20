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
    public class DisplayController : ControllerBase
    {
        private readonly QCoreContext _context;

        private readonly IQCoreQueueMgr _queueMgr;


        public DisplayController(QCoreContext context, IQCoreQueueMgr queueMgr)
        {
            _context = context;
            _queueMgr = queueMgr;

        }

        
        [HttpGet("GetQueues")]
        [AllowAnonymous]
        public async Task<List<QCoreQueueDto>> GetQueues()
        {
            var queues = await _queueMgr.GetQueues();
            return queues;
            // return _context.Queues.ToList();
        }
    }
}

