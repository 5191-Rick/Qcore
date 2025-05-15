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

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");

                entity.Property(e => e.CreateTimeUTC).HasColumnType("datetime").HasConversion(instantConverter);
                entity.Property(e => e.EndTimeUTC).HasColumnType("datetime").HasConversion(instantConverter);
                entity.Property(e => e.QueueNumber).HasMaxLength(20);
                entity.Property(e => e.ServingTimeUTC).HasColumnType("datetime").HasConversion(instantConverter);

                entity.HasOne(d => d.PrevQueue)
                      .WithMany(p => p.InversePrevQueue)
                      .HasForeignKey(d => d.PrevQueueId)
                      .HasConstraintName("FK_Queue_PrevQueue");

                entity.HasOne(d => d.Status)
                      .WithMany(p => p.Queues)
                      .HasForeignKey(d => d.StatusId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_Queue_Status");
            });

            modelBuilder.Entity<QCoreQueueStatus>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__QueueSta__9F3A410635C824A2");

                entity.ToTable("QCoreQueueStatus");

                entity.Property(e => e.Description).HasMaxLength(1024);
                entity.Property(e => e.Name).HasMaxLength(256);

                entity.HasData(
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.Waiting, Name = "Waiting", Description = "Customer is waiting" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.Serving, Name = "Serving", Description = "Customer is being served" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.Completed, Name = "Done", Description = "Service is completed" },

                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.CustomStatus1, Name = "Custom Service 1", Description = "Custom Service Description 1" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.CustomStatus2, Name = "Custom Service 2", Description = "Custom Service Description 2" },
                    new QCoreQueueStatus { Id = (int)QueueStatusEnum.CustomStatus3, Name = "Custom Service 3", Description = "Custom Service Description 3" }
                );
            });

            OnModelCreatingExtended(modelBuilder);
        }

        protected virtual void OnModelCreatingExtended(ModelBuilder modelBuilder) {
            //Left empty on purpose
        }
    }
}
