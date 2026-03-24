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
    public Instant CreateTimestampUTC { get; set; }
    public bool IsCheckedIn { get; set; }
    public Instant? CheckinTimestampUTC { get; set; }
    public bool IsCanceled { get; set; }
    public Instant? CanceledTimestampUTC { get; set; }
    public virtual Service Service { get; set; } = null!;
    public virtual Queue? Queue { get; set; } = null!;
    public virtual List<AppointmentReservation> AppointmentReservations { get; set; } = null!;
}
