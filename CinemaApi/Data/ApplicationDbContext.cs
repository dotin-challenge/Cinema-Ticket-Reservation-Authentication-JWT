using CinemaApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CinemaApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Screening> Screenings { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        // Add these for rate limiting
        public DbSet<LoginAttempt> LoginAttempts { get; set; }
        public DbSet<AccountLockout> AccountLockouts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Role).HasDefaultValue("User");
                entity.Property(u => u.IsActive).HasDefaultValue(true);
            });

            // Screening configuration
            modelBuilder.Entity<Screening>(entity =>
            {
                entity.HasIndex(s => new { s.Hall, s.StartsAt }).IsUnique();
                entity.Property(s => s.IsActive).HasDefaultValue(true);
                entity.Property(s => s.Price).HasPrecision(18, 2);
            });

            // Ticket configuration
            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.HasIndex(t => new { t.ScreeningId, t.SeatNumber }).IsUnique();
                entity.HasIndex(t => t.ReservationCode).IsUnique();
                entity.Property(t => t.Status).HasDefaultValue("Reserved");

                // Relationships
                entity.HasOne(t => t.Screening)
                      .WithMany(s => s.Tickets)
                      .HasForeignKey(t => t.ScreeningId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.User)
                      .WithMany(u => u.Tickets)
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Rate limiting configurations
            modelBuilder.Entity<LoginAttempt>(entity =>
            {
                entity.Property(e => e.IpAddress).HasMaxLength(45);
                entity.HasIndex(e => new { e.Email, e.AttemptTime });
                entity.HasIndex(e => new { e.IpAddress, e.AttemptTime });
            });

            modelBuilder.Entity<AccountLockout>(entity =>
            {
                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.LockoutEnd);
                entity.Property(e => e.Reason).HasMaxLength(200);
            });
        }
    }
}