using EFCoreCommon.Model;
using Microsoft.EntityFrameworkCore;

namespace EFCoreCommon.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<GameClub> GameClubs { get; set; }
        public DbSet<ClubEvent> ClubEvents { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure GameClub entity
            modelBuilder.Entity<GameClub>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);
                entity.HasIndex(e => e.Name)
                    .IsUnique();
                
                // Configure relationship
                entity.HasMany(g => g.Events)
                    .WithOne(e => e.Club)
                    .HasForeignKey(e => e.ClubId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure ClubEvent entity
            modelBuilder.Entity<ClubEvent>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);
                entity.Property(e => e.ScheduledAt)
                    .IsRequired();
                entity.Property(e => e.ClubId)
                    .IsRequired();
            });

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(255);
                entity.Property(e => e.FirstName)
                    .HasMaxLength(100);
                entity.Property(e => e.LastName)
                    .HasMaxLength(100);
                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValue(true);

                entity.HasIndex(e => e.Username)
                    .IsUnique();
                entity.HasIndex(e => e.Email)
                    .IsUnique();
            });

            // Configure BaseEntity properties for all entities
            modelBuilder.Entity<GameClub>()
                .Property(e => e.CreatedTime)
                .IsRequired();
            modelBuilder.Entity<GameClub>()
                .Property(e => e.UpdatedTime)
                .IsRequired();

            modelBuilder.Entity<ClubEvent>()
                .Property(e => e.CreatedTime)
                .IsRequired();
            modelBuilder.Entity<ClubEvent>()
                .Property(e => e.UpdatedTime)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(e => e.CreatedTime)
                .IsRequired();
            modelBuilder.Entity<User>()
                .Property(e => e.UpdatedTime)
                .IsRequired();
        }
    }
}
