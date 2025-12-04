using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QCore.QM.Database;

public partial class ServicePoint
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;

    public bool IsDeleted { get; set; } 

    public long? ServingQueueId { get; set; }

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    public virtual ICollection<ServicePointServiceMapping> ServicePointServiceMappings { get; set; } = new List<ServicePointServiceMapping>();
    public virtual ICollection<Display> Displays { get; set; } = new List<Display>();
    public virtual ICollection<QueueJourney> QueueJourneys { get; set; } = new List<QueueJourney>();
    public virtual Queue? ServingQueue { get; set; } = null!;
}
