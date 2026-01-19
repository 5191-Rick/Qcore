using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class RegisterAppointmentDto
    {
        public Guid Guid { get; set; }
        public string ClientContact { get; set; } = null!;
        public int RegisterAppointmentStatusId { get; set; }
        public string RegisterAppointmentStatus { get; set; } = null!;
        public DateTime ExpiryTimestamp { get; set; }
        public DateTime RegisteredTimestamp { get; set; }
        public string? SelectedServiceName { get; set; }
        public DateTime? SelectedTimeslot { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedTimestamp { get; set; }
        public Guid? AppointmentRef { get; set; }
        public bool IsCanceled { get; set; }
        public DateTime? CanceledTimestamp { get; set; }
    }

    public class RegisterAppointmentRequestOtpDto
    {
        public string Contact { get; set; } = null!;
    }

    public class RegisterAppointmentRequestOtpResponseDto
    {
        public bool AlreadyHasActiveAppointment { get; set; }
        public string? AppointmentJwt { get; set; } = null!;
        public bool AlreadyHasActiveRegisterAppointment { get; set; }
        public string? RegisterAppointmentJwt { get; set; } = null!;
    }

    public class RegisterAppointmentVerifyOtpDto
    {
        public Guid OtpGuid { get; set; }
        public string Otp { get; set; } = null!;
    }

    public class RegisterAppointmentSelectServiceDto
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

    public class RegisterAppointmentSelectTimeslotDto
    {
        public DateTime Timestamp { get; set; }
    }

    public class RegisterAppointmentConfirmAppointmentResponseDto
    {
        public string AppointmentJwt { get; set; } = null!;
    }
}

