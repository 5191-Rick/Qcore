using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Module
{
    public int Id { get; set; }
    public string Description { get; set; } = null!;

    /// <summary>
    /// Url to redirect users to after the module selection screen
    /// </summary>
    public string Url { get; set; } = null!;
    public virtual ICollection<QueueStatus> QueueStatuses { get; set; } = new List<QueueStatus>();
}
