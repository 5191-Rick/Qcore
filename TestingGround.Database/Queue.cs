using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using QCore.QM.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestingGround.Database;

[Table("QueueData")]
public partial class Queue: QCoreQueue
{
    [ForeignKey(nameof(User))]
    public int? AttendantId { get; set; }
    public virtual User? Attendant { get; set; }
    public virtual QCoreQueue? QueueData { get; set; }

}
