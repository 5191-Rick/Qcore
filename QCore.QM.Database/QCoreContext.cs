using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;
using QCore.QM.Helper;

namespace QCore.QM.Database
{
    using UserIdType = int;

    public partial class QCoreContext : DbContext
    {

        private readonly int maxKeyLength = 100;

        public QCoreContext(DbContextOptions<QCoreContext> options) : base(options)
        {
        }

        public virtual DbSet<Queue> Queues { get; set; }
        public virtual DbSet<QueueStatus> QueueStatuses { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<Display> Displays { get; set; }
        public virtual DbSet<ServicePoint> ServicePoints { get; set; }
        public virtual DbSet<Kiosk> Kiosks { get; set; }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }
        public virtual DbSet<RoleClaim> RoleClaims { get; set; }

        protected sealed override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            // Instant to DateTime converter (UTC)
            var instantConverter = new ValueConverter<Instant, DateTime>(
                v => v.ToDateTimeUtc(),
                v => Instant.FromDateTimeUtc(DateTime.SpecifyKind(v, DateTimeKind.Utc)));

            modelBuilder.Entity<Queue>(entity =>
            {
                entity.ToTable("Queues");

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

                entity.HasOne(d => d.Attendant)
                      .WithMany(p => p.Queues)
                      .HasForeignKey(d => d.AttendantId)
                      .HasConstraintName("FK_Queue_Attendant");
            });

            modelBuilder.Entity<QueueStatus>(entity =>
            {
                entity.ToTable("QueueStatuses");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description).HasMaxLength(1024);
                entity.Property(e => e.Name).HasMaxLength(256);

                entity.HasData(
                    new QueueStatus { Id = (int)QueueStatusEnum.Waiting, Name = "Waiting", Description = "Customer is waiting" },
                    new QueueStatus { Id = (int)QueueStatusEnum.Serving, Name = "Serving", Description = "Customer is being served" },
                    new QueueStatus { Id = (int)QueueStatusEnum.Ended, Name = "Ended", Description = "Queue is completed" },
                    new QueueStatus { Id = (int)QueueStatusEnum.Missed, Name = "Missed", Description = "Queue is missed" },
                    new QueueStatus { Id = (int)QueueStatusEnum.Stored, Name = "Stored", Description = "Queue is stored to be called again later" },
                    new QueueStatus { Id = (int)QueueStatusEnum.Transferred, Name = "Transferred", Description = "Service is transferred to another service" },

                    new QueueStatus { Id = (int)QueueStatusEnum.CustomStatus1, Name = "Custom Service 1", Description = "Custom Service Description 1" },
                    new QueueStatus { Id = (int)QueueStatusEnum.CustomStatus2, Name = "Custom Service 2", Description = "Custom Service Description 2" },
                    new QueueStatus { Id = (int)QueueStatusEnum.CustomStatus3, Name = "Custom Service 3", Description = "Custom Service Description 3" }
                );
            });

            modelBuilder.Entity<Service>(entity =>
            {
                entity.ToTable("Services");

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

            modelBuilder.Entity<Display>(entity =>
            {
                entity.ToTable("Displays");

                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");

                entity.Property(e => e.Name).IsRequired().HasMaxLength(256);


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
                    .HasDefaultValueSql("NEWID()");

                entity.Property(e => e.Name).HasMaxLength(256);

                entity.HasMany(d => d.Services)
                      .WithMany(p => p.ServicePoints)
                      .UsingEntity(e => e.ToTable("ServicePointServiceMapping"));
            });

            modelBuilder.Entity<Kiosk>(entity =>
            {
                entity.ToTable("Kiosks");
                
                entity.HasKey(e => e.Id);

                entity.HasAlternateKey(e => e.Guid);
                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");

                entity.Property(e => e.Name).HasMaxLength(256);

                entity.HasMany(d => d.Services)
                      .WithMany(p => p.Kiosks)
                      .UsingEntity(e => e.ToTable("KioskServiceMapping"));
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
                b.HasIndex(u => u.NormalizedUserName).HasDatabaseName("UserNameIndex").IsUnique();
                b.HasIndex(u => u.NormalizedEmail).HasDatabaseName("EmailIndex");

                // Maps to the Users table
                b.ToTable("Users");

                // A concurrency token for use with the optimistic concurrency checking
                //b.Property(u => u.ConcurrencyStamp).IsConcurrencyToken();

                b.HasAlternateKey(e => e.Guid);
                b.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");

                // Limit the size of columns to use efficient database types
                b.Property(u => u.UserName).HasMaxLength(256);
                b.Property(u => u.NormalizedUserName).HasMaxLength(256);
                b.Property(u => u.Email).HasMaxLength(256);
                b.Property(u => u.NormalizedEmail).HasMaxLength(256);

                b.Property(u => u.CreatedTimeUTC).HasColumnType("datetime").HasConversion(instantConverter).HasDefaultValueSql("GetUtcDate()");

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
            });

            modelBuilder.Entity<Role>(b =>
            {
                // Primary key
                b.HasKey(r => r.Id);

                b.HasAlternateKey(e => e.Guid);
                b.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");

                // Index for "normalized" role name to allow efficient lookups
                b.HasIndex(r => r.NormalizedName).HasDatabaseName("RoleNameIndex").IsUnique();

                // Maps to the table
                b.ToTable("Roles");

                // A concurrency token for use with the optimistic concurrency checking
                b.Property(r => r.ConcurrencyStamp).IsConcurrencyToken();

                // Limit the size of columns to use efficient database types
                b.Property(u => u.Name).HasMaxLength(256);
                b.Property(u => u.NormalizedName).HasMaxLength(256);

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
                b.Property(t => t.LoginProvider).HasMaxLength(maxKeyLength);
                b.Property(t => t.Name).HasMaxLength(maxKeyLength);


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

    }
}
