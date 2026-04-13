using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Queue
{
    public long Id { get; set; }

    public Guid Guid { get; set; }

    public string QueueNumber { get; set; } = null!;
    //public string Remarks { get; set; } = null!;

    public Instant CreateTimeUTC { get; set; }
    public Instant? WaitingTimeUTC { get; set; }
    public Instant? ServingTimeUTC { get; set; }
    public Instant? EndTimeUTC { get; set; }
    public int StatusId { get; set; }
    public int ServiceId { get; set; }

    public long? AppointmentId { get; set; }

    public bool IsArchived { get; set; }
    public Instant? ArchivalTimeUTC { get; set; }


    public virtual ICollection<QueueJourney> QueueJourneys { get; set; } = new List<QueueJourney>();

    public virtual QueueStatus Status { get; set; } = null!;
    public virtual Service Service { get; set; } = null!;
    public virtual ServicePoint? CurrentServicePoint { get; set; } = null!;
    public virtual Appointment? Appointment { get; set; } = null!;

    public virtual ICollection<Display> Displays { get; set; } = new List<Display>();
    public virtual ICollection<QueueRemark> QueueRemarks { get; set; } = new List<QueueRemark>();
}
