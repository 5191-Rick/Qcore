using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Queue
{
    public long Id { get; set; }

    public Guid Guid { get; set; }

    public string QueueNumber { get; set; } = null!;

    public Instant CreateTimeUTC { get; set; }

    public Instant? ServingTimeUTC { get; set; }

    public Instant? EndTimeUTC { get; set; }

    public long? PrevQueueId { get; set; }

    public int StatusId { get; set; }

    public int ServiceId { get; set; }
    public int? ServicePointId { get; set; }

    public int? AttendantId { get; set; }


    public virtual ICollection<Queue> InversePrevQueue { get; set; } = new List<Queue>();

    public virtual Queue? PrevQueue { get; set; }

    public virtual QueueStatus Status { get; set; } = null!;
    public virtual Service Service { get; set; } = null!;
    public virtual ServicePoint? ServicePoint { get; set; } = null!;

    public virtual ICollection<Display> Displays { get; set; } = new List<Display>();

    public virtual User? Attendant { get; set; }
}
