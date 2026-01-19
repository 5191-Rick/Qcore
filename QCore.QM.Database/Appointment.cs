using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Appointment
{
    public long Id { get; set; }
    public Guid Guid { get; set; }
    public string ClientContact { get; set; } = null!;
    public int ServiceId { get; set; }
    public Instant TimeslotUTC { get; set; }
    public Instant CreateTimeUTC { get; set; }
    public bool IsCheckedIn { get; set; }
    public Instant? CheckinTimeUTC { get; set; }
    public bool IsCanceled { get; set; }
    public Instant? CanceledTimeUTC { get; set; }
    public virtual Service Service { get; set; } = null!;
}
