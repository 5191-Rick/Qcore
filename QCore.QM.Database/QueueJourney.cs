using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QueueJourney
{
    public long Id { get; set; }
    public long QueueId { get; set; }
    public string QueueNumber { get; set; } = null!;
    public Instant TimestampUTC { get; set; }
    public int QueueStatusId { get; set; }
    public int ServiceId { get; set; }
    public int QueueJourneyActionId { get; set; }
    public int? ServicePointId { get; set; }
    public int? UserId { get; set; }
    public int? KioskId { get; set; }
    public int? GreeterId { get; set; }


    public virtual Queue Queue { get; set; } = null!;
    public virtual QueueStatus Status { get; set; } = null!;
    public virtual Service Service { get; set; } = null!;
    public virtual QueueJourneyAction QueueJourneyAction { get; set; } = null!;
    public virtual ServicePoint? ServicePoint { get; set; } = null!;
    public virtual Kiosk? Kiosk { get; set; } = null!;
    public virtual User? User { get; set; }
}
