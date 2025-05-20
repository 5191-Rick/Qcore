using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QCoreService
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;

    public string QueuePrefix { get; set; } = null!;

    public string QueueStartRange { get; set; } = null!;

    public string QueueEndRange { get; set; } = null!;


    public string? GeneratedQueueNumber { get; set; } = null!;

    public bool IsDeleted { get; set; } 

    public virtual ICollection<QCoreQueue> Queues { get; set; } = new List<QCoreQueue>();
    public virtual ICollection<QCoreDisplay> Displays { get; set; } = new List<QCoreDisplay>();
    public virtual ICollection<QCoreKiosk> Kiosks { get; set; } = new List<QCoreKiosk>();
    public virtual ICollection<QCoreServicePoint> ServicePoints { get; set; } = new List<QCoreServicePoint>();
}
