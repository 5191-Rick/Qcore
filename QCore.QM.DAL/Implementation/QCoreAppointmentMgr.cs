using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using NodaTime;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using QCore.QM.DTO.DataModel;
using QCore.QM.Common.Exceptions;
using QCore.QM.Common.Helper;
using PhoneNumbers;
using QCore.QM.DTO.ServicePoint;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreAppointmentMgr : IQCoreAppointmentMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreAppointmentMgr> _logger;
        private readonly INodaClock _clock;
        private readonly IConfiguration _configuration;

        public QCoreAppointmentMgr(QCoreContext context, ILogger<QCoreAppointmentMgr> logger, IConfiguration configuration, INodaClock clock)
        {
            _context = context;
            _logger = logger;
            _clock = clock;
            _configuration = configuration;
        }

        public async Task<Queue> CheckinAsync(Appointment appt)
        {
            throw new NotImplementedException();
        }

        public async Task<Appointment> CreateAppointment(Service service, DateTime timeslot, string contact)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Appointment>> GetActiveListForContactAsync(string contact)
        {
            List<Appointment> list = new List<Appointment>();

            return list;
        }

        public Task<Appointment> GetAsync(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<Appointment> GetAsync(Guid guid)
        {
            throw new NotImplementedException();
        }

        public async Task<Queue> GetAvailableTimeslots(Service service)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Appointment>> GetListAsync()
        {
            throw new NotImplementedException();
        }
    }
}
