using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class AppointmentReservation
{
    public long Id { get; set; }
    public Guid Guid { get; set; }
    public int ServiceId { get; set; }
    public Instant TimeslotUTC { get; set; }
    public Instant CreateTimestampUTC { get; set; }
    public string ClientContact { get; set; } = null!;
    public Instant ExpiryTimestampUTC { get; set; }
    public bool IsConfirmed { get; set; }
    public Instant? ConfirmedTimestampUTC { get; set; }
    public bool IsCanceled { get; set; }
    public Instant? CanceledTimestampUTC { get; set; }
    public long? AppointmentId { get; set; }
    public int AppointmentReservationTypeId { get; set; }
    public virtual AppointmentReservationType AppointmentReservationType { get; set; } = null!;
    public virtual Service Service { get; set; } = null!;
    public virtual Appointment? Appointment { get; set; } = null!;
}
