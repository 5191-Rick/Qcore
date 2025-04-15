using System;
using System.Collections.Generic;

namespace QCore.QM.Database;

public partial class Queue
{
    public long Id { get; set; }

    public string QueueNumber { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public DateTime? ServingTime { get; set; }

    public DateTime? EndTime { get; set; }

    public long? PrevQueueId { get; set; }

    public int StatusId { get; set; }

    public virtual ICollection<Queue> InversePrevQueue { get; set; } = new List<Queue>();

    public virtual Queue? PrevQueue { get; set; }

    public virtual QueueStatus Status { get; set; } = null!;
}
