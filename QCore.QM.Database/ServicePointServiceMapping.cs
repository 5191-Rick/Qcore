using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QCore.QM.Database;

public partial class ServicePointServiceMapping
{
    public int ServicePointId { get; set; }
    public int ServiceId { get; set; }
    public int Priority { get; set; }
    public virtual ServicePoint ServicePoint { get; set; } = null!;
    public virtual Service Service { get; set; } = null!;
}
