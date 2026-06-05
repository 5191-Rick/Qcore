using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Kiosk
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;
    public string? Code { get; set; } = null!;
    public bool IsEKiosk { get; set; }
    public string? IpAddress { get; set; } = null!;
    public bool ShouldVerifyViaIpAddress { get; set; }
    public string SecretKey { get; set; } = null!;

    public bool IsDeleted { get; set; } 

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    public virtual ICollection<QueueJourney> QueueJourneys { get; set; } = new List<QueueJourney>();
    public virtual ICollection<KioskAudit> KioskAudits { get; set; } = new List<KioskAudit>();
    public virtual ICollection<Media> Medias { get; set; } = new List<Media>();

}
