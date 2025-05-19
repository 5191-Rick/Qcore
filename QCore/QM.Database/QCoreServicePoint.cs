using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QCore.QM.Database;

public partial class QCoreServicePoint
{
    [Key]
    public int Id { get; set; }

    [Required]
    [DefaultValue("NewID()")]
    public Guid Guid { get; set; }


    [Required]
    [MaxLength(256),MinLength(4)]
    public string Name { get; set; } = null!;

    [ForeignKey(nameof(QCoreQueue))]
    public int? ServingQueueId { get; set; }

    public virtual QCoreQueue? ServingQueue { get; set; }
    public virtual ICollection<QCoreService> Services { get; set; } = new List<QCoreService>();
}
