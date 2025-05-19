using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QCoreKiosk
{
    [Key]
    public int Id { get; set; }

    [Required]
    [DefaultValue("NewID()")]
    public Guid Guid { get; set; }


    [Required]
    [MaxLength(256),MinLength(4)]
    public string Name { get; set; } = null!;

    public virtual ICollection<QCoreService> Services { get; set; } = new List<QCoreService>();
}
