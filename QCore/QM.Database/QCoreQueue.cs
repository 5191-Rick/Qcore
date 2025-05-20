using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QCoreQueue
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

    public virtual ICollection<QCoreQueue> InversePrevQueue { get; set; } = new List<QCoreQueue>();

    public virtual QCoreQueue? PrevQueue { get; set; }

    public virtual QCoreQueueStatus Status { get; set; } = null!;
    public virtual QCoreService Service { get; set; } = null!;
    public virtual QCoreServicePoint? ServicePoint { get; set; } = null!;

    public virtual ICollection<QCoreDisplay> Displays { get; set; } = new List<QCoreDisplay>();
}
