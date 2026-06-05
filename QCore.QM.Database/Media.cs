using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Media
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Filename { get; set; } = null!;
    public string Extension { get; set; } = null!;
    public long Filesize  { get; set; }
    public Instant UploadTimestampUTC { get; set; }
    public string Hash { get; set; } = null!;
    public bool IsDeleted { get; set; }
    public int MediaTypeId { get; set; }
    public int Priority { get; set; }
    public virtual MediaType MediaType { get; set; } = null!;
    public virtual ICollection<Kiosk> Kiosks { get; set; } = new List<Kiosk>();
    public virtual ICollection<Display> Displays { get; set; } = new List<Display>();
}
