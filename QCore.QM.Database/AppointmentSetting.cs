using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class AppointmentSetting
{
    public long Id { get; set; }
    public LocalTime? StartTimeSG { get; set; }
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
    public int? ServiceId { get; set; }
    public virtual Service? Service { get; set; } = null!;
}
