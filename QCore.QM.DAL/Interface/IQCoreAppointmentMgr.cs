using Microsoft.AspNetCore.Http;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.Audit;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreAppointmentMgr
    {
        public Task<List<Appointment>> GetActiveListAsync(string? contact);
        public Task<Appointment> GetAsync(long id);
        public Task<Appointment> GetAsync(Guid guid);
        Task<AppointmentReservation> CreateNewReservation(Service service, DateTime timeslot, string contact);
        Task<AppointmentReservation> CreateEditReservation(Guid apptGuid, Service service, DateTime timeslot, string contact);
        Task<AppointmentReservation> GetReservationAsync(Guid reservationGuid, bool asTracking=false);
        Task<Appointment> ConfirmReservationAndSaveAsync(AppointmentReservation reservation);
        Task<RegisterAppointmentOpenTimeslotsDto> GetAvailableTimeslots(Service service);
        Task<bool> CanCheckinAsync(Appointment appt);  
        Task<bool> CanBeCanceledAsync(Appointment appt);  
        Task<bool> IsLateForAppointmentAsync(Appointment appt);  
        Task<Queue> CheckinAsync(Guid apptGuid);  
        Task<Appointment> CancelAppointmentAsync(Guid apptGuid);
    }
}
