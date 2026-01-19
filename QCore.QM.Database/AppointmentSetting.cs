using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class AppointmentSetting
{
    public long Id { get; set; }
    public Instant StartTimeUTC { get; set; }
    public int IntervalMins { get; set; }
    public int TimeslotNumber { get; set; }
    public int AppointmentPerSlot { get; set; }
    public int AvailableDaysAhead { get; set; }
    public int BlockOutDays { get; set; }
    public int EarlyThresholdMins { get; set; }
    public int LateThresholdMins { get; set; }

    public bool IsGlobalSetting { get; set; }
    public int? ServiceId { get; set; }
    public virtual Service? Service { get; set; } = null!;
}
