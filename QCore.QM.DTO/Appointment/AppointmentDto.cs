using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class AppointmentDto
    {
        public Guid Guid { get; set; }
        public string ClientContact { get; set; } = null!;
        public string ServiceName { get; set; } = null!;
        public DateTime Timeslot { get; set; }
        public DateTime CreatedTimestamp { get; set; }
        public bool CanCheckInNow { get; set; }
        public bool HasCheckedIn { get; set; }
        public bool CanBeCanceled { get; set; }
        public bool IsCanceled { get; set; }
        public bool IsLateForAppointment { get; set; }
        public DateTime? CanceledTimestamp { get; set; }
        public DateTime? CheckedInTimestamp { get; set; }
    }
}
