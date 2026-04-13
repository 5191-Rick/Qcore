using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class AppointmentSettingDto
    {
        public TimeOnly? StartTimeSG { get; set; }
        public int? IntervalMins { get; set; }
        public int? TimeslotNumber { get; set; }
        public int? AppointmentPerSlot { get; set; }
        public int? AvailableDaysAhead { get; set; }
        public int? BlockOutDays { get; set; }
        public int? EarlyThresholdMins { get; set; }
        public int? LateThresholdMins { get; set; }

        public bool? FilterMondays { get; set; }
        public bool? FilterTuesdays { get; set; }
        public bool? FilterWednesdays { get; set; }
        public bool? FilterThursdays { get; set; }
        public bool? FilterFridays { get; set; }
        public bool? FilterSaturdays { get; set; }
        public bool? FilterSundays { get; set; }

        public bool IsGlobalSetting { get; set; }
        public Guid? ServiceGuid { get; set; }
    }
}
