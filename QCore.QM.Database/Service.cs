using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Service
{
    public int Id { get; set; }

    public Guid Guid { get; set; }

    public string Name { get; set; } = null!;

    public string QueuePrefix { get; set; } = null!;

    public string QueueStartRange { get; set; } = null!;

    public string QueueEndRange { get; set; } = null!;
    public string? GeneratedQueueNumber { get; set; } = null!;

    public bool AllowAppointments { get; set; } 
    public bool IsDeleted { get; set; } 

    public virtual ICollection<Queue> Queues { get; set; } = new List<Queue>();
    public virtual ICollection<QueueJourney> QueueJourneys { get; set; } = new List<QueueJourney>();
    public virtual ICollection<Display> Displays { get; set; } = new List<Display>();
    public virtual ICollection<Kiosk> Kiosks { get; set; } = new List<Kiosk>();
    public virtual ICollection<ServicePoint> ServicePoints { get; set; } = new List<ServicePoint>();
    public virtual ICollection<ServicePointServiceMapping> ServicePointServiceMappings { get; set; } = new List<ServicePointServiceMapping>();
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public virtual ICollection<AppointmentReservation> AppointmentReservations { get; set; } = new List<AppointmentReservation>();
    public virtual AppointmentSetting? AppointmentSetting { get; set; } = null!;
}
