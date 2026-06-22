using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;
using QCore.QM.Common;

namespace QCore.QM.Database
{
    using UserIdType = int;

    public partial class QCoreContext : DbContext
    {

        public QCoreContext(DbContextOptions<QCoreContext> options) : base(options)
        {
        }

        public virtual DbSet<Queue> Queues { get; set; }
        public virtual DbSet<QueueStatus> QueueStatuses { get; set; }
        public virtual DbSet<QueueStatusType> QueueStatusTypes { get; set; }
        public virtual DbSet<QueueJourney> QueueJourneys { get; set; }
        public virtual DbSet<QueueJourneyAction> QueueJourneyActions { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<Display> Displays { get; set; }
        public virtual DbSet<ServicePoint> ServicePoints { get; set; }
        public virtual DbSet<Kiosk> Kiosks { get; set; }
        public virtual DbSet<KioskType> KioskTypes { get; set; }
        public virtual DbSet<ServerConfig> ServerConfigs { get; set; }
        public virtual DbSet<Module> Modules { get; set; }
        public virtual DbSet<OTP> Otps { get; set; }
        public virtual DbSet<OtpPurpose> OtpPurposes { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<AppointmentReservation> AppointmentReservations { get; set; }
        public virtual DbSet<AppointmentReservationType> AppointmentReservationTypes { get; set; }
        public virtual DbSet<AppointmentSetting> AppointmentSettings { get; set; }
        public virtual DbSet<AuditType> AuditTypes { get; set; }
        public virtual DbSet<WebAudit> WebAudits { get; set; }
        public virtual DbSet<KioskAudit> KioskAudits { get; set; }
        public virtual DbSet<SmsAudit> SmsAudits { get; set; }
        public virtual DbSet<EmailAudit> EmailAudits { get; set; }
        public virtual DbSet<Media> Medias { get; set; }
        public virtual DbSet<MediaType> MediaTypes { get; set; }

        //Identity Framework

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }
        public virtual DbSet<RoleClaim> RoleClaims { get; set; }

        //Custom Functions
        public DateTime ConvertSgtToUtcTime(DateTime datetime)
            => throw new NotSupportedException();
        public DateTime ConvertUtcToSgtTime(DateTime datetime)
            => throw new NotSupportedException();


        private readonly int NAME_MAX_LENGTH = 256;
        private readonly int DESCRIPTION_MAX_LENGTH = 1024;
        private readonly int MARQUEE_MAX_LENGTH = 256;
        private readonly int MAX_KEY_LENGTH = 100;
        private readonly int MAX_CODE_LENGTH = 64;
        private readonly int MAX_IP_ADDRESS_LENGTH = 45; //Ipv4 mapped IPv6
        private readonly int QUEUE_NUMBER_MAX_LENGTH = 20;
        private readonly int QUEUE_REMARKS_MAX_LENGTH = 2048;
        private readonly int EMAIL_TITLE_MAX_LENGTH = 256;
        private readonly int EMAIL_ADDRESS_MAX_LENGTH = 256;
        private readonly int EMAIL_ADDRESS_LIST_MAX_LENGTH = 1024;
        private readonly int EMAIL_CONTENT_MAX_LENGTH = 65536;
        private readonly int SMS_CONTENT_MAX_LENGTH = 256;
        private readonly int PHONE_NUMBER_MAX_LENGTH = 15;
        private readonly int OTP_MAX_LENGTH = 16;
        private readonly int AUDIT_DESCRIPTION_MAX_LENGTH = 8192;
        private readonly int FILENAME_MAX_LENGTH = 256;
        private readonly int EXTENSION_MAX_LENGTH = 256;
        private readonly int SHA256_HASH_MAX_LENGTH = 64;

        protected sealed override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            // Instant to DateTime converter (UTC)
            var instantConverter = new ValueConverter<Instant, DateTime>(
                v => v.ToDateTimeUtc(),
                v => Instant.FromDateTimeUtc(DateTime.SpecifyKind(v, DateTimeKind.Utc)));

            var localTimeConverter = new ValueConverter<LocalTime, TimeOnly>(
                v => v.ToTimeOnly(),
                v => LocalTime.FromTimeOnly(v));

            modelBuilder.Entity<Queue>(entity =>
            {
                entity.ToTable("Queues");

                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .IsRequired()
                    .HasDefaultValueSql("uuid()");

                entity.Property(e => e.QueueNumber).HasMaxLength(QUEUE_NUMBER_MAX_LENGTH);
                entity.Property(e => e.Remarks).HasMaxLength(QUEUE_REMARKS_MAX_LENGTH);
                entity.Property(e => e.CreateTimeUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.WaitingTimeUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.EndTimeUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.ServingTimeUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.ArchivalTimeUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);

                entity.HasOne(d => d.Status)
                      .WithMany(p => p.Queues)
                      .HasForeignKey(d => d.StatusId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_Queue_Status");

                entity.HasOne(d => d.Service)
                      .WithMany(p => p.Queues)
                      .HasForeignKey(d => d.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_Queue_Service");

                entity.HasOne(d => d.Appointment)
                      .WithOne(p => p.Queue)
                      .HasForeignKey<Queue>(d => d.AppointmentId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_Queue_Appointment");
            });

            modelBuilder.Entity<QueueStatus>(entity =>
            {
                entity.ToTable("QueueStatuses");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);
                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);

                entity.HasOne(d => d.QueueStatusType)
                      .WithMany(p => p.QueueStatuses)
                      .HasForeignKey(d => d.QueueStatusTypeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_QueueStatus_QueueStatusType");

                entity.HasData(
                    new QueueStatus { Id = (int)QueueStatusEnum.Waiting, Name = "Waiting", Description = "Customer is waiting", QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsWaiting },
                    new QueueStatus { Id = (int)QueueStatusEnum.Serving, Name = "Serving", Description = "Customer is being served", QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsServing },
                    new QueueStatus { Id = (int)QueueStatusEnum.Ended, Name = "Ended", Description = "Queue is completed", QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsCompleted },
                    new QueueStatus { Id = (int)QueueStatusEnum.Missed, Name = "Missed", Description = "Queue is missed", QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsCompleted },
                    new QueueStatus { Id = (int)QueueStatusEnum.Stored, Name = "Stored", Description = "Queue is stored to be called again later", QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsCompleted }
                );
            });


            modelBuilder.Entity<QueueStatusType>(entity =>
            {
                entity.ToTable("QueueStatusType");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);

                entity.HasData(
                    new QueueStatusType { Id = (int)QueueStatusTypeEnum.QueueIsWaiting, Description = "Queue is waiting" },
                    new QueueStatusType { Id = (int)QueueStatusTypeEnum.QueueIsServing, Description = "Queue is being served" },
                    new QueueStatusType { Id = (int)QueueStatusTypeEnum.QueueIsCompleted, Description = "Queue is completed" }
                );
            });

            modelBuilder.Entity<QueueJourney>(entity =>
            {
                entity.ToTable("QueueJourneys");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.QueueNumber).HasMaxLength(QUEUE_NUMBER_MAX_LENGTH);
                entity.Property(e => e.TimestampUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);

                entity.HasOne(d => d.Queue)
                      .WithMany(p => p.QueueJourneys)
                      .HasForeignKey(d => d.QueueId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_QueueJourney_Queue");

                entity.HasOne(d => d.ServicePoint)
                      .WithMany(p => p.QueueJourneys)
                      .HasForeignKey(d => d.ServicePointId)
                      .HasConstraintName("FK_QueueJourney_ServicePoint");

                entity.HasOne(d => d.Status)
                      .WithMany(p => p.QueueJourneys)
                      .HasForeignKey(d => d.QueueStatusId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_QueueJourney_QueueStatus");

                entity.HasOne(d => d.Service)
                      .WithMany(p => p.QueueJourneys)
                      .HasForeignKey(d => d.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_QueueJourney_Service");

                entity.HasOne(d => d.User)
                      .WithMany(p => p.QueueJourneys)
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_QueueJourney_User");
            });

            modelBuilder.Entity<QueueJourneyAction>(entity =>
            {
                entity.ToTable("QueueJourneyActions");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);
                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);

                entity.HasData(
                    new QueueJourneyAction { Id = (int)QueueJourneyActionEnum.Create, Name = "Create", Description = "Queue is created" },
                    new QueueJourneyAction { Id = (int)QueueJourneyActionEnum.Call, Name = "Call", Description = "Queue is called" },
                    new QueueJourneyAction { Id = (int)QueueJourneyActionEnum.End, Name = "End", Description = "Queue is ended" },
                    new QueueJourneyAction { Id = (int)QueueJourneyActionEnum.Miss, Name = "Miss", Description = "Queue is missed" },
                    new QueueJourneyAction { Id = (int)QueueJourneyActionEnum.Store, Name = "Store", Description = "Queue is stored to be called again later" },
                    new QueueJourneyAction { Id = (int)QueueJourneyActionEnum.Transfer, Name = "Transfer", Description = "Queue is transferred to another service" },
                    new QueueJourneyAction { Id = (int)QueueJourneyActionEnum.Reactivate, Name = "Reactivate", Description = "Queue is reactivated after being stored" }
                );
            });

            modelBuilder.Entity<Service>(entity =>
            {
                entity.ToTable("Services");

                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .IsRequired()
                    .HasDefaultValueSql("uuid()");

                entity.Property(e => e.Name).IsRequired().HasMaxLength(NAME_MAX_LENGTH);
                entity.Property(e => e.AllowAppointments).HasDefaultValue(false);
                entity.Property(e => e.QueuePrefix).IsRequired().HasMaxLength(4);
                entity.Property(e => e.QueueStartRange).IsRequired().HasMaxLength(4);
                entity.Property(e => e.QueueEndRange).IsRequired().HasMaxLength(4);
                entity.Property(e => e.GeneratedQueueNumber).HasMaxLength(4);
            });

            modelBuilder.Entity<Display>(entity =>
            {
                entity.ToTable("Displays");

                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("uuid()");

                entity.Property(e => e.Name).IsRequired().HasMaxLength(NAME_MAX_LENGTH);
                entity.Property(e => e.Code).HasMaxLength(MAX_CODE_LENGTH).HasDefaultValue(null);
                entity.Property(e => e.Marquee).IsRequired().HasMaxLength(MARQUEE_MAX_LENGTH);

                entity.HasMany(d => d.ServicePoints)
                      .WithMany(p => p.Displays)
                      .UsingEntity(e => e.ToTable("DisplayServicePointMapping"));
            });

            modelBuilder.Entity<ServicePoint>(entity =>
            {
                entity.ToTable("ServicePoints");
                
                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("uuid()");

                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);

                entity.HasMany(d => d.Services)
                      .WithMany(p => p.ServicePoints)
                      .UsingEntity<ServicePointServiceMapping>(
                            j => j.Property(e => e.Priority).HasDefaultValue(0)
                       );

                entity.HasOne(d => d.ServingQueue).WithOne(d => d.CurrentServicePoint).HasForeignKey<ServicePoint>(s => s.ServingQueueId);

            });



            modelBuilder.Entity<Kiosk>(entity =>
            {
                entity.ToTable("Kiosks");
                
                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("uuid()");

                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);

                entity.HasMany(d => d.Services)
                      .WithMany(p => p.Kiosks)
                      .UsingEntity(e => e.ToTable("KioskServiceMapping"));

                entity.Property(e => e.Code).HasMaxLength(MAX_CODE_LENGTH).HasDefaultValue(null);
                entity.Property(e => e.IsEKiosk).HasDefaultValue(false);
                entity.Property(e => e.IpAddress).HasMaxLength(MAX_IP_ADDRESS_LENGTH).HasDefaultValue(null);
                entity.Property(e => e.ShouldVerifyViaIpAddress).HasDefaultValue(false);
                entity.Property(e => e.SecretKey).HasDefaultValueSql("uuid()");
            });

            modelBuilder.Entity<KioskType>(entity =>
            {
                entity.ToTable("KioskTypes");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);
                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);

                entity.HasData(
                    new KioskType { Id = (int)KioskTypeEnum.PhysicalKiosk, Name = "Physical Kiosk", Description = "Physical kiosk which is setup onsite." },
                    new KioskType { Id = (int)KioskTypeEnum.EKiosk, Name = "Online Kiosk", Description = "Online kiosk that users can access via their browser. " },
                    new KioskType { Id = (int)KioskTypeEnum.AndroidMachineKiosk, Name = "Android Machine Kiosk", Description = "Kiosk that is hosted on Android Machines, NOT the ones accessible via phone. Typically a V8 machine. " }
                );
            });


            modelBuilder.Entity<ServerConfig>(entity =>
            {
                entity.ToTable("ServerConfigs");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);


                entity.HasData(
                    new ServerConfig { Id = (int)ServerConfigEnum.ArchivingTime, Name = "Archiving Time", Value = "00:05", Description = "24H Clock Time at which queues are archived daily. Should fall after midnight to allow checks to archive all queues outside of current day." },
                    new ServerConfig { Id = (int)ServerConfigEnum.EndOutstandingQueuesTime, Name = "End Outstanding Queues Time", Value = "23:55", Description = "24H Clock Time at which queues are archived daily. Should fall before midnight to ensure any ongoing queue ends within the day." }
                );
            });

            modelBuilder.Entity<Module>(entity =>
            {
                entity.ToTable("Modules");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);
                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);

                entity.HasData(
                    new Module { Id = (int)ModuleEnum.Login, Name = "Login", IsAccessibleInPortal=false, Description = "Not a module per say. This records when users login to the system." },
                    new Module { Id = (int)ModuleEnum.ServicePoint, Name = "Service Point", IsAccessibleInPortal= true, Description = "Service point module. For users to be able to view, call, and end queues. " },
                    new Module { Id = (int)ModuleEnum.Configuration, Name = "Configuration", IsAccessibleInPortal = true, Description = "Configuration module. For users to be able to view, add, edit and delete configurations relevant to the system. " },
                    new Module { Id = (int)ModuleEnum.Greeter, Name = "Greeter", IsAccessibleInPortal = true, Description = "Greeter module. For users to be able to create queues, and view current queues. " },
                    new Module { Id = (int)ModuleEnum.Report, Name = "Report", IsAccessibleInPortal = true, Description = "Report module. For users to be able to reports. " },
                    new Module { Id = (int)ModuleEnum.Display, Name = "Display", IsAccessibleInPortal = false, Description = "Display module. For recordings audits on a display level. " },
                    new Module { Id = (int)ModuleEnum.DisplayVideo, Name = "DisplayVideo", IsAccessibleInPortal = true, Description = "Display Video module. For viewing and uploading videos that appears on a display screen. " },
                    new Module { Id = (int)ModuleEnum.Appointment, Name = "Display", IsAccessibleInPortal = false, Description = "Appointment module. For recordings audits on an Appoinment level. " }
                );
            });

            modelBuilder.Entity<OTP>(entity =>
            {
                entity.ToTable("OTPs");
                
                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("uuid()");

                entity.HasOne(d => d.OtpPurpose)
                      .WithMany(p => p.OTPs)
                      .HasForeignKey(d => d.OtpPurposeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_OTP_OtpType");

                entity.Property(e => e.Tries);
                entity.Property(e => e.IsSuccessful);
                entity.Property(e => e.Contact).HasMaxLength(EMAIL_ADDRESS_MAX_LENGTH).IsRequired();
                entity.Property(e => e.Value).HasMaxLength(OTP_MAX_LENGTH).IsRequired();
                entity.Property(e => e.CreateTimestampUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.ExpiryTimestampUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.SuccessTimestampUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.IsInvalidated);
                entity.Property(e => e.InvalidatedTimestampUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
            });

            modelBuilder.Entity<OtpPurpose>(entity =>
            {
                entity.ToTable("OtpPurpose");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);
                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);

                entity.HasData(
                    new OtpPurpose { Id = (int)OtpPurposeEnum.Appointment, Name = "Appointment" ,Description = "OTP is used to validate phone/email for the purpose of managing appointments." }
                );
            });

            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointments");
                
                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("uuid()");

                entity.HasOne(d => d.Service)
                      .WithMany(p => p.Appointments)
                      .HasForeignKey(d => d.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_Appointment_Service");


                entity.Property(e => e.ClientContact).HasMaxLength(EMAIL_ADDRESS_MAX_LENGTH).IsRequired();
                entity.Property(e => e.TimeslotUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.CreateTimestampUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.CanceledTimestampUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.CheckinTimestampUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.IsCanceled);
                entity.Property(e => e.IsCheckedIn);
            });

            modelBuilder.Entity<AppointmentReservation>(entity =>
            {
                entity.ToTable("AppointmentReservations");
                
                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("uuid()");

                entity.HasOne(d => d.Service)
                      .WithMany(p => p.AppointmentReservations)
                      .HasForeignKey(d => d.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_AppointmentReservation_Service");

                entity.HasOne(d => d.Appointment)
                      .WithMany(p => p.AppointmentReservations)
                      .HasForeignKey(d => d.AppointmentId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_AppointmentReservation_Appointment");

                entity.HasOne(d => d.AppointmentReservationType)
                      .WithMany(p => p.AppointmentReservations)
                      .HasForeignKey(d => d.AppointmentReservationTypeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_AppointmentReservation_AppointmentReservationType");

                entity.Property(e => e.ClientContact).HasMaxLength(EMAIL_ADDRESS_MAX_LENGTH).IsRequired();
                entity.Property(e => e.TimeslotUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.CreateTimestampUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.ExpiryTimestampUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.ConfirmedTimestampUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.IsConfirmed);
                entity.Property(e => e.CanceledTimestampUTC).HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.IsCanceled);
                entity.Property(e => e.AppointmentReservationTypeId).HasDefaultValue((int)AppointmentReservationTypeEnum.Create);
            });

            modelBuilder.Entity<AppointmentReservationType>(entity =>
            {
                entity.ToTable("AppointmentReservationType");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);
                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);

                entity.HasData(
                    new AppointmentReservationType { Id = (int)AppointmentReservationTypeEnum.Create, Name = "Create", Description = "Appointment slot is reserved for the purpose of creating a new appointment." },
                    new AppointmentReservationType { Id = (int)AppointmentReservationTypeEnum.Edit, Name = "Edit", Description = "Appointment slot is reserved for the purpose of editing the details of an extisting appointment. " }
                );
            });

            modelBuilder.Entity<AppointmentSetting>(entity =>
            {
                entity.ToTable("AppointmentSettings");
                
                entity.HasKey(e => e.Id);

                entity.Property(e => e.StartTimeSG).HasColumnType("time").HasConversion(localTimeConverter);

                entity.HasOne(d => d.Service)
                      .WithOne(p => p.AppointmentSetting)
                      .HasForeignKey<AppointmentSetting>(d => d.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_Appointment_Service");

                entity.HasData(
                    new AppointmentSetting { Id = 1, 
                                             StartTimeSG = new LocalTime(8, 30), 
                                             IntervalMins = 60, 
                                             AppointmentPerSlot = 2, 
                                             TimeslotNumber = 10, 
                                             AvailableDaysAhead = 14, 
                                             BlockOutDays = 1,
                                             EarlyThresholdMins = 30, 
                                             LateThresholdMins = 60, 

                                             FilterMondays = false,
                                             FilterTuesdays = false,
                                             FilterWednesdays = false,
                                             FilterThursdays = false,
                                             FilterFridays = false,
                                             FilterSaturdays = true,
                                             FilterSundays = true,

                                             IsGlobalSetting = true,
                                             Service = null,
                                             ServiceId = null
                    }
                );
            });


            modelBuilder.Entity<AuditType>(entity =>
            {
                entity.ToTable("AuditTypes");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);
                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);

                entity.HasData(
                    new AuditType { Id = (int)AuditTypeEnum.Login, Name = "Login", Description = "When the user login to the system." },
                    new AuditType { Id = (int)AuditTypeEnum.Access, Name = "Access", Description = "When the user access data of some kind, with no modification. " },
                    new AuditType { Id = (int)AuditTypeEnum.Create, Name = "Create", Description = "When the user create a new resource that is added to the database. " },
                    new AuditType { Id = (int)AuditTypeEnum.Modify, Name = "Modify", Description = "When the user modify an existing resource that is in the database. " },
                    new AuditType { Id = (int)AuditTypeEnum.Delete, Name = "Delete", Description = "When the user delete a resource in the database. " },
                    new AuditType { Id = (int)AuditTypeEnum.CreationData, Name = "Creation Data", Description = "Input that is used to create the resource in the database (Beware Sensitive Info!). " },
                    new AuditType { Id = (int)AuditTypeEnum.ModificationData, Name = "Modification Data", Description = "Input that is used to modify a resource in the database (Beware Sensitive Info!) " },
                    new AuditType { Id = (int)AuditTypeEnum.Verify, Name = "Verify", Description = "Input is used to verify against the server (Beware Sensitive Info!) " },

                    new AuditType { Id = (int)AuditTypeEnum.SendSms, Name = "Sms Sending", Description = "When an SMS is sent (Beware Sensitive Info!). " },
                    new AuditType { Id = (int)AuditTypeEnum.SendEmail, Name = "Email Sending", Description = "When an Email is sent (Beware Sensitive Info!) " }
                );
            });

            modelBuilder.Entity<AuditBase>(entity =>
            {
                entity.UseTpcMappingStrategy(); //Table Per Concrete Class, causes audits to go into their own tables

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .IsRequired()
                    .HasDefaultValueSql("uuid()");
                entity.Property(e => e.TimestampUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.Description).HasMaxLength(AUDIT_DESCRIPTION_MAX_LENGTH).IsRequired();
                entity.Property(e => e.TrackingGuid);
            });

            modelBuilder.Entity<KioskAudit>(entity => 
            {
                entity.ToTable("KioskAudits");

                entity.HasOne(d => d.AuditType)
                      .WithMany(p => p.KioskAudits)
                      .HasForeignKey(d => d.AuditTypeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_KioskAudit_AuditType");

                entity.HasOne(d => d.KioskType)
                      .WithMany(p => p.KioskAudits)
                      .HasForeignKey(d => d.KioskTypeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_KioskAudit_KioskType");

                entity.HasOne(d => d.Kiosk)
                      .WithMany(p => p.KioskAudits)
                      .HasForeignKey(d => d.KioskId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_KioskAudit_Kiosk");
            });

            modelBuilder.Entity<WebAudit>(entity =>
            {
                entity.ToTable("WebAudits");

                entity.HasOne(d => d.AuditType)
                      .WithMany(p => p.WebAudits)
                      .HasForeignKey(d => d.AuditTypeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_WebAudit_AuditType");

                entity.HasOne(d => d.Module)
                      .WithMany(p => p.WebAudits)
                      .HasForeignKey(d => d.ModuleId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_WebAudit_Module");

                entity.HasOne(d => d.User)
                      .WithMany(p => p.WebAudits)
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_WebAudit_User");
            });

            modelBuilder.Entity<EmailAudit>(entity => 
            {
                entity.ToTable("EmailAudits");

                entity.Property(e => e.IsSent).IsRequired();
                entity.Property(e => e.Title).HasMaxLength(EMAIL_TITLE_MAX_LENGTH).IsRequired();
                entity.Property(e => e.Content).HasMaxLength(EMAIL_CONTENT_MAX_LENGTH).IsRequired();
                entity.Property(e => e.ToList).HasMaxLength(EMAIL_ADDRESS_LIST_MAX_LENGTH).IsRequired();
                entity.Property(e => e.CcList).HasMaxLength(EMAIL_ADDRESS_LIST_MAX_LENGTH);
                entity.Property(e => e.BccList).HasMaxLength(EMAIL_ADDRESS_LIST_MAX_LENGTH);
            });


            modelBuilder.Entity<SmsAudit>(entity => 
            {
                entity.ToTable("SmsAudits");

                entity.Property(e => e.IsSent).IsRequired();
                entity.Property(e => e.Handphone).HasMaxLength(PHONE_NUMBER_MAX_LENGTH).IsRequired();
                entity.Property(e => e.Content).HasMaxLength(SMS_CONTENT_MAX_LENGTH).IsRequired();
            });

            modelBuilder.Entity<Media>(entity =>
            {
                entity.ToTable("Medias");

                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("uuid()");

                entity.Property(e => e.Filename).HasMaxLength(FILENAME_MAX_LENGTH).IsRequired();
                entity.Property(e => e.Extension).HasMaxLength(EXTENSION_MAX_LENGTH).IsRequired();
                entity.Property(e => e.Filesize).IsRequired();
                entity.Property(e => e.UploadTimestampUTC).IsRequired().HasColumnType("datetime(6)").HasConversion(instantConverter);
                entity.Property(e => e.Hash).HasMaxLength(SHA256_HASH_MAX_LENGTH).IsRequired();
                entity.Property(e => e.IsDeleted).IsRequired();
                entity.Property(e => e.Priority).HasDefaultValue(0);


                entity.HasMany(e => e.Kiosks)
              .WithMany(p => p.Medias)
              .UsingEntity(e => e.ToTable("KioskMediaMapping"));
                entity.HasMany(e => e.Displays)
                  .WithMany(p => p.Medias)
                  .UsingEntity(e => e.ToTable("DisplayMediaMapping"));

            });


            modelBuilder.Entity<MediaType>(entity =>
            {
                entity.ToTable("MediaTypes");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(DESCRIPTION_MAX_LENGTH);
                entity.Property(e => e.Name).HasMaxLength(NAME_MAX_LENGTH);

                entity.HasData(
                    new MediaType { Id = (int)MediaTypeEnum.Video, Name = "Video", Description = "Video files (.avi, .mp4 etc)" },
                    new MediaType { Id = (int)MediaTypeEnum.Image, Name = "Images", Description = "Image files (.jpg, .png etc)" }
                );
            });

            BuildIdentityTables(modelBuilder);
        }


        protected virtual void BuildIdentityTables(ModelBuilder modelBuilder)
        {
            // Instant to DateTime converter (UTC)
            var instantConverter = new ValueConverter<Instant, DateTime>(
                v => v.ToDateTimeUtc(),
                v => Instant.FromDateTimeUtc(DateTime.SpecifyKind(v, DateTimeKind.Utc)));

            modelBuilder.Entity<User>(b =>
            {
                // Primary key
                b.HasKey(u => u.Id);

                // Indexes for "normalized" username and email, to allow efficient lookups
                b.HasIndex(u => u.NormalizedUserName).HasDatabaseName("UserNameIndex");
                b.HasIndex(u => u.NormalizedEmail).HasDatabaseName("EmailIndex");

                // Maps to the Users table
                b.ToTable("Users");

                // A concurrency token for use with the optimistic concurrency checking
                //b.Property(u => u.ConcurrencyStamp).IsConcurrencyToken();

                b.HasAlternateKey(e => e.Guid);
                b.Property(e => e.Guid)
                    .HasDefaultValueSql("uuid()");

                // Limit the size of columns to use efficient database types
                b.Property(u => u.UserName).HasMaxLength(NAME_MAX_LENGTH);
                b.Property(u => u.DisplayName).HasMaxLength(NAME_MAX_LENGTH);
                b.Property(u => u.NormalizedUserName).HasMaxLength(NAME_MAX_LENGTH);
                b.Property(u => u.Email).HasMaxLength(EMAIL_ADDRESS_MAX_LENGTH);
                b.Property(u => u.NormalizedEmail).HasMaxLength(EMAIL_ADDRESS_MAX_LENGTH);
                b.Property(u => u.IsSuperAdmin).HasDefaultValue(false);

                b.Property(u => u.CreatedTimeUTC).HasColumnType("datetime(6)").HasConversion(instantConverter).HasDefaultValueSql("UTC_TIMESTAMP()");

                // The relationships between User and other entity types
                // Note that these relationships are configured with no navigation properties

                // Each User can have many UserClaims
                b.HasMany<IdentityUserClaim<UserIdType>>().WithOne().HasForeignKey(uc => uc.UserId).IsRequired();

                // Each User can have many UserLogins
                b.HasMany<IdentityUserLogin<UserIdType>>().WithOne().HasForeignKey(ul => ul.UserId).IsRequired();

                // Each User can have many UserTokens
                b.HasMany<IdentityUserToken<UserIdType>>().WithOne().HasForeignKey(ut => ut.UserId).IsRequired();

                // Each User can have many entries in the UserRole join table
                b.HasMany<UserRole>().WithOne().HasForeignKey(ur => ur.UserId).IsRequired();

                b.HasMany(d => d.Modules)
                      .WithMany(m => m.Users)
                      .UsingEntity(e => e.ToTable("UserModulePermissionMapping"));

                //Create a default admin user
                b.HasData(
                    new User { Id = 1, Guid = Guid.Parse("16dc0484-d497-11f0-802b-6432a8c5b727"), UserName = "admin", NormalizedUserName = "ADMIN", PasswordHash = "AQAAAAIAAYagAAAAEBM+HcnDK8Qlry1LFRJBopZ5GGcM0rsofrpSBiTV2ZTQdIQ3RFIUTVhRkexjtaBKug==", Email = "admin@admin.com", NormalizedEmail = "ADMIN@ADMIN.COM", IsDeleted = false, CreatedTimeUTC = Instant.FromDateTimeUtc(DateTime.UtcNow), AccessFailedCount = 0, ConcurrencyStamp = null, DisplayName = "admin", EmailConfirmed = true, IsSuperAdmin = true, LockoutEnabled = false, PhoneNumber = null, PhoneNumberConfirmed = false, SecurityStamp = null, TwoFactorEnabled = false }
                );

            });

            modelBuilder.Entity<Role>(b =>
            {
                // Primary key
                b.HasKey(r => r.Id);

                b.HasAlternateKey(e => e.Guid);
                b.Property(e => e.Guid)
                    .HasDefaultValueSql("uuid()");

                // Index for "normalized" role name to allow efficient lookups
                b.HasIndex(r => r.NormalizedName).HasDatabaseName("RoleNameIndex").IsUnique();

                // Maps to the table
                b.ToTable("Roles");

                // A concurrency token for use with the optimistic concurrency checking
                b.Property(r => r.ConcurrencyStamp).IsConcurrencyToken();

                // Limit the size of columns to use efficient database types
                b.Property(u => u.Name).HasMaxLength(NAME_MAX_LENGTH);
                b.Property(u => u.NormalizedName).HasMaxLength(NAME_MAX_LENGTH);

                // The relationships between Role and other entity types
                // Note that these relationships are configured with no navigation properties

                // Each Role can have many entries in the UserRole join table
                b.HasMany<UserRole>().WithOne().HasForeignKey(ur => ur.RoleId).IsRequired();

                // Each Role can have many associated RoleClaims
                //b.HasMany<RoleClaim>().WithOne().HasForeignKey(rc => rc.RoleId).IsRequired();
            });

            modelBuilder.Entity<IdentityUserClaim<UserIdType>>(b =>
            {
                // Primary key
                b.HasKey(uc => uc.Id);

                // Maps to the table
                b.ToTable("UserClaims");
            });

            modelBuilder.Entity<IdentityUserLogin<UserIdType>>(b =>
            {
                // Composite primary key consisting of the LoginProvider and the key to use
                // with that provider
                b.HasKey(l => new { l.LoginProvider, l.ProviderKey });

                // Limit the size of the composite key columns due to common DB restrictions
                b.Property(l => l.LoginProvider).HasMaxLength(128);
                b.Property(l => l.ProviderKey).HasMaxLength(128);

                b.ToTable("UserLogins");
            });

            modelBuilder.Entity<IdentityUserToken<UserIdType>>(b =>
            {
                // Composite primary key consisting of the UserId, LoginProvider and Name
                b.HasKey(t => new { t.UserId, t.LoginProvider, t.Name });

                // Limit the size of the composite key columns due to common DB restrictions
                b.Property(t => t.LoginProvider).HasMaxLength(MAX_KEY_LENGTH);
                b.Property(t => t.Name).HasMaxLength(MAX_KEY_LENGTH);


                b.ToTable("UserTokens");
            });

            modelBuilder.Entity<RoleClaim>(b =>
            {
                // Primary key
                b.HasKey(rc => rc.Id);

                b.ToTable("RoleClaims");
            });

            modelBuilder.Entity<UserRole>(b =>
            {
                // Primary key
                b.HasKey(r => new { r.UserId, r.RoleId });

                b.ToTable("UserRoles");
            });
        }

        protected virtual void BuildCustomFunctions(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDbFunction(typeof(QCoreContext).GetMethod(nameof(ConvertSgtToUtcTime), [typeof(DateTime)]))
                .HasName("ConvertSgtToUtcTime");
            modelBuilder.HasDbFunction(typeof(QCoreContext).GetMethod(nameof(ConvertUtcToSgtTime), [typeof(DateTime)]))
                .HasName("ConvertUtcToSgtTime");
        }

    }
}
