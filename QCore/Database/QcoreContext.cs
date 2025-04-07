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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Queue>(entity =>
        {
            entity.ToTable("Queue");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.QueueNumber).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
