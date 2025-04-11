using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QCore.QM.Database;

public partial class QcoreContext : DbContext
{
    public QcoreContext(DbContextOptions<QcoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Queue> Queues { get; set; }

    public virtual DbSet<QueueStatus> QueueStatuses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Queue>(entity =>
        {
            entity.ToTable("Queue");

            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.QueueNumber).HasMaxLength(20);
            entity.Property(e => e.ServingTime).HasColumnType("datetime");

            entity.HasOne(d => d.PrevQueue).WithMany(p => p.InversePrevQueue)
                .HasForeignKey(d => d.PrevQueueId)
                .HasConstraintName("FK_Queue_PrevQueue");

            entity.HasOne(d => d.Status).WithMany(p => p.Queues)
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
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
