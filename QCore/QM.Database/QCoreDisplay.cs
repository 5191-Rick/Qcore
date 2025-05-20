using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QCoreDisplay
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;

    public bool IsDeleted { get; set; } 

    public virtual ICollection<QCoreServicePoint> ServicePoints { get; set; } = new List<QCoreServicePoint>();
}
