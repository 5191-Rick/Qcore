using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace QCore.QM.Database
{
    public partial class QcoreContext : IdentityDbContext<IdentityUser>
    {
        public QcoreContext(DbContextOptions<QcoreContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Queue> Queues { get; set; }
        public virtual DbSet<QueueStatus> QueueStatuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            base.OnModelCreating(modelBuilder);

            // Instant to DateTime converter (UTC)
            var instantConverter = new ValueConverter<Instant, DateTime>(
                v => v.ToDateTimeUtc(),
                v => Instant.FromDateTimeUtc(DateTime.SpecifyKind(v, DateTimeKind.Utc)));

            modelBuilder.Entity<Queue>(entity =>
            {
                entity.ToTable("Queue");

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

            modelBuilder.Entity<QueueStatus>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__QueueSta__9F3A410635C824A2");

                entity.ToTable("QueueStatus");

                entity.Property(e => e.Description).HasMaxLength(1024);
                entity.Property(e => e.Name).HasMaxLength(256);

                entity.HasData(
                    new QueueStatus { Id = 1, Name = "Waiting", Description = "Customer is waiting" },
                    new QueueStatus { Id = 2, Name = "Serving", Description = "Customer is being served" },
                    new QueueStatus { Id = 3, Name = "Done", Description = "Service is completed" }
                );
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
