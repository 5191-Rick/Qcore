using System;
using System.Reflection.Metadata.Ecma335;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;
using QCore.QM.Helper;

namespace QCore.QM.Database
{
    public partial class QCoreContextBase : DbContext
    {
        public QCoreContextBase(DbContextOptions<QCoreContextBase> options)
            : base(options)
        {
            //Database.EnsureCreated();
        }

        public virtual DbSet<QCoreQueue> QCoreQueues { get; set; }
        public virtual DbSet<QCoreQueueStatus> QCoreQueueStatuses { get; set; }
        public virtual DbSet<QCoreService> QCoreServices { get; set; }
        public virtual DbSet<QCoreDisplay> QCoreDisplays { get; set; }
        public virtual DbSet<QCoreServicePoint> QCoreServicePoints { get; set; }
        public virtual DbSet<QCoreKiosk> QCoreKiosks { get; set; }

        protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Instant to DateTime converter (UTC)
            var instantConverter = new ValueConverter<Instant, DateTime>(
                v => v.ToDateTimeUtc(),
                v => Instant.FromDateTimeUtc(DateTime.SpecifyKind(v, DateTimeKind.Utc)));

            modelBuilder.Entity<QCoreQueue>(entity =>
            {
                entity.ToTable("QCoreQueue");

                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .IsRequired()
                    .HasDefaultValueSql("NEWID()");

                entity.Property(e => e.QueueNumber).HasMaxLength(20);
                entity.Property(e => e.CreateTimeUTC).IsRequired().HasColumnType("datetime").HasConversion(instantConverter);
                entity.Property(e => e.EndTimeUTC).HasColumnType("datetime").HasConversion(instantConverter);
                entity.Property(e => e.ServingTimeUTC).HasColumnType("datetime").HasConversion(instantConverter);

                entity.HasOne(d => d.ServicePoint)
                      .WithMany(p => p.Queues)
                      .HasForeignKey(d => d.ServicePointId)
                      .HasConstraintName("FK_Queue_ServicePoint");

                entity.HasOne(d => d.PrevQueue)
                      .WithMany(p => p.InversePrevQueue)
                      .HasForeignKey(d => d.PrevQueueId)
                      .HasConstraintName("FK_Queue_PrevQueue");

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
            });

            modelBuilder.Entity<QCoreQueueStatus>(entity =>
            {
                entity.ToTable("QCoreQueueStatus");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(1024);
                entity.Property(e => e.Name).HasMaxLength(256);

                entity.HasData(
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.Waiting, Name = "Waiting", Description = "Customer is waiting" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.Serving, Name = "Serving", Description = "Customer is being served" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.Ended, Name = "Ended", Description = "Queue is completed" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.Missed, Name = "Missed", Description = "Queue is missed" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.Stored, Name = "Stored", Description = "Queue is stored to be called again later" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.Transferred, Name = "Transferred", Description = "Service is transferred to another service" },

                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.CustomStatus1, Name = "Custom Service 1", Description = "Custom Service Description 1" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.CustomStatus2, Name = "Custom Service 2", Description = "Custom Service Description 2" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.CustomStatus3, Name = "Custom Service 3", Description = "Custom Service Description 3" }
                );
            });

            modelBuilder.Entity<QCoreService>(entity =>
            {
                entity.ToTable("QCoreService");

                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");


                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .IsRequired()
                    .HasDefaultValueSql("NEWID()");


                entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
                entity.Property(e => e.QueuePrefix).IsRequired().HasMaxLength(4);
                entity.Property(e => e.QueueStartRange).IsRequired().HasMaxLength(4);
                entity.Property(e => e.QueueEndRange).IsRequired().HasMaxLength(4);
                entity.Property(e => e.GeneratedQueueNumber).HasMaxLength(4);
            });

            modelBuilder.Entity<QCoreDisplay>(entity =>
            {
                entity.ToTable("QCoreDisplay");

                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");

                entity.Property(e => e.Name).IsRequired().HasMaxLength(256);


                entity.HasMany(d => d.ServicePoints)
                      .WithMany(p => p.Displays)
                      .UsingEntity(e => e.ToTable("QCoreDisplayServicePointMapping"));
            });

            modelBuilder.Entity<QCoreServicePoint>(entity =>
            {
                entity.ToTable("QCoreServicePoint");
                
                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");

                entity.Property(e => e.Name).HasMaxLength(256);

                entity.HasMany(d => d.Services)
                      .WithMany(p => p.ServicePoints)
                      .UsingEntity(e => e.ToTable("QCoreServicePointServiceMapping"));
            });

            modelBuilder.Entity<QCoreKiosk>(entity =>
            {
                entity.ToTable("QCoreKiosk");
                
                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");

                entity.Property(e => e.Name).HasMaxLength(256);

                entity.HasMany(d => d.Services)
                      .WithMany(p => p.Kiosks)
                      .UsingEntity(e => e.ToTable("QCoreKioskServiceMapping"));
            });

            OnModelCreatingExtended(modelBuilder);
        }

        protected virtual void OnModelCreatingExtended(ModelBuilder modelBuilder) {
            //Left empty on purpose
        }
    }
}
