using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class RegisterAppointment
{
    public long Id { get; set; }
    public Guid Guid { get; set; }
    public string ClientContact { get; set; } = null!;
    public Instant CreateTimeUTC { get; set; }
    public int? SelectedServiceId { get; set; }
    public Instant? SelectedTimeslotUTC { get; set; }
    public bool IsConfirmed { get; set; }
    public Instant? ConfirmedTimeUTC { get; set; }
    public virtual Service? Service { get; set; } = null!;
}
