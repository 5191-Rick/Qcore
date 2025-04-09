using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QCore.Database;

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

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.QueueNumber).HasMaxLength(20);
            entity.Property(e => e.ServingTime).HasColumnType("datetime");

            entity.HasOne(d => d.Status).WithMany(p => p.Queues)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK_Queue_Status");
        });

        modelBuilder.Entity<QueueStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QueueSta__3214EC07202F35E5");

            entity.ToTable("QueueStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(1024);
            entity.Property(e => e.Name).HasMaxLength(256);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
