using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class AppointmentReservationDto
    {
        public Guid Guid { get; set; }
        public string ClientContact { get; set; } = null!;
        public string ServiceName { get; set; } = null!;
        public DateTime Timeslot { get; set; }
        public DateTime ExpiryTime { get; set; }
        public bool IsExpired { get; set; }
        public int AppointmentReservationTypeId { get; set; }
        public string AppointmentReservationType { get; set; } = null!;
    }
}
