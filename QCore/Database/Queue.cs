using System;
using System.Collections.Generic;

namespace QCore.Database;

public partial class Queue
{
    public int Id { get; set; }

    public string QueueNumber { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public DateTime? ServingTime { get; set; }

    public DateTime? EndTime { get; set; }

    public long? PrevQueueId { get; set; }

    public int? StatusId { get; set; }

    public virtual QueueStatus? Status { get; set; }
}
