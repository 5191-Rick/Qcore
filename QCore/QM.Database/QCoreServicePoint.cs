using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QCore.QM.Database;

public partial class QCoreServicePoint
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;

    public bool IsDeleted { get; set; } 

    public virtual ICollection<QCoreService> Services { get; set; } = new List<QCoreService>();
    public virtual ICollection<QCoreDisplay> Displays { get; set; } = new List<QCoreDisplay>();
    public virtual ICollection<QCoreQueue> Queues { get; set; } = new List<QCoreQueue>();
}
