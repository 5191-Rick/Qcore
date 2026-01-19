using Microsoft.AspNetCore.Http;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.Audit;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreAppointmentMgr
    {
        public Task<List<Appointment>> GetListAsync();
        public Task<List<Appointment>> GetActiveListForContactAsync(string contact);
        public Task<Appointment> GetAsync(long id);
        public Task<Appointment> GetAsync(Guid guid);
        Task<Appointment> CreateAppointment(Service service, DateTime timeslot, string contact);
        Task<Queue> GetAvailableTimeslots(Service service);
        Task<Queue> CheckinAsync(Appointment appt);  
    }
}
