using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;
using QCore.QM.Database;

namespace TestingGround.Database
{
    using UserIdType = int;

    public partial class QCoreContext : QCoreContextBase
    {

        private readonly int maxKeyLength = 100;

        public QCoreContext(DbContextOptions<QCoreContextBase> options) : base(options)
        {
        }


        public virtual DbSet<Display> Displays { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }
        public virtual DbSet<RoleClaim> RoleClaims { get; set; }
        public virtual DbSet<Queue> Queues { get; set; }

        protected override void OnModelCreatingExtended(ModelBuilder modelBuilder) {
            base.OnModelCreatingExtended(modelBuilder);

            modelBuilder.Entity<Queue>(entity =>
            {
                entity.ToTable("QCoreQueue");

                entity.HasOne(d => d.Attendant)
                      .WithMany(p => p.Queues)
                      .HasForeignKey(d => d.AttendantId)
                      .HasConstraintName("FK_Queue_Attendant");
            });


            modelBuilder.Entity<Display>(entity =>
            {
                entity.ToTable("Display");

                entity.HasAlternateKey(e => e.Guid);

                entity.Property(e => e.Guid)
                    .HasDefaultValueSql("NEWID()");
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
