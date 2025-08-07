using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NodaTime;
using QCore;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.Clock.Interface;

namespace TestingGround.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeZoneController : ControllerBase
    {
        private readonly INodaClock _clock;


        public TimeZoneController(INodaClock clock)
        {
            _clock = clock;
        }

        [HttpGet("Now")]
        public string Now()
        {
            return _clock.Now.ToString();
        }
    }
}
