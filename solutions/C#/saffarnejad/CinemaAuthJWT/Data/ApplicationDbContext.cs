using CinemaAuthJWT.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaAuthJWT.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Screening> Screenings { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
                entity.Property(e => e.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<Screening>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MovieTitle).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Hall).IsRequired().HasMaxLength(50);
                entity.Property(e => e.StartsAt).IsRequired();
                entity.Property(e => e.TotalSeats).IsRequired();
                entity.Property(e => e.AvailableSeats).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();

                entity.HasIndex(e => new { e.Hall, e.StartsAt });
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SeatNumber).IsRequired().HasMaxLength(10);
                entity.Property(e => e.ReservedAt).IsRequired();
                entity.Property(e => e.Status).IsRequired().HasConversion<string>();

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Reservations)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Screening)
                    .WithMany(s => s.Reservations)
                    .HasForeignKey(e => e.ScreeningId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.ScreeningId, e.SeatNumber })
                    .IsUnique()
                    .HasFilter("[Status] = 'Reserved'");
            });
        }
    }
}