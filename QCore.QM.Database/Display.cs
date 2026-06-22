using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Display
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;

    /// <summary>
    /// Scrolling text 
    /// </summary>
    public string Marquee { get; set; } = null!;

    public bool IsDeleted { get; set; } 

    public virtual ICollection<ServicePoint> ServicePoints { get; set; } = new List<ServicePoint>();
    public virtual ICollection<Media> Medias { get; set; } = new List<Media>();

}
