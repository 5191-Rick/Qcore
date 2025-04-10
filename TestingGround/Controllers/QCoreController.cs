using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCore;
using QCore.Database;
using QCore.Implementation;
using QCore.Interface;

namespace Q_Template.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QCoreController : ControllerBase
    {
        private readonly QcoreContext _context;
        private readonly IQCoreEngine _coreEngine;

        public QCoreController(QcoreContext context, IQCoreEngine coreEngine)
        {
            _context = context;
            _coreEngine = coreEngine;
        }

        [HttpGet("GetVersion")]
        public string GetVersion()
        {
            return IQCoreEngine.Version();
        }

        [HttpGet("GetQueues")]
        public async Task<List<Queue>> GetQueues()
        {
            return await _coreEngine.GetQueues();
            //return _context.Queues.ToList();
        }
    }
}
