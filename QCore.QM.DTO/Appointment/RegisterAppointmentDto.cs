using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class ManageAppointmentRequestOtpDto
    {
        public string Contact { get; set; } = null!;
    }

    public class ManageAppointmentVerifyOtpDto
    {
        public Guid OtpGuid { get; set; }
        public string Otp { get; set; } = null!;
    }

    public class GetOpenTimeslotsInputDto
    {
        public Guid ServiceGuid { get; set; }
    }

    public class RegisterAppointmentOpenTimeslotsDto
    {
        public DateTime StartDateRange { get; set; }
        public DateTime EndDateRange { get; set; }
        public List<RegisterAppointmentTimeslotDateDto> OpenTimeSlotDates { get; set; } = new List<RegisterAppointmentTimeslotDateDto>();
    }

    public class RegisterAppointmentTimeslotDateDto
    {
        public DateTime Date { get; set; }
        public List<RegisterAppointmentTimeslotDto> OpenTimeSlots { get; set; } = new List<RegisterAppointmentTimeslotDto>();
    }

    public class RegisterAppointmentTimeslotDto
    {
        public DateTime Timestamp { get; set; }
        public int AvailableSlots { get; set; }
    }

    public class ReserveAppointmentForCreationDto
    {
        public Guid ServiceGuid { get; set; }
        public DateTime Timeslot { get; set; }
    }

    public class ReserveAppointmentForEditDto
    {
        public Guid AppointmentGuid { get; set; }
        public Guid ServiceGuid { get; set; }
        public DateTime Timeslot { get; set; }
    }

    public class RegisterAppointmentConfirmAppointmentResponseDto
    {
        public string AppointmentJwt { get; set; } = null!;
    }
}

