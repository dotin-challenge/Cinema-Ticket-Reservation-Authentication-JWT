using Microsoft.EntityFrameworkCore;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Scope> Scopes { get; set; }
    public DbSet<RoleScope> RoleScopes { get; set; }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Hall> Halls { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<Show> Shows { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasOne(e => e.Role)
                  .WithMany(r => r.Users)
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Scope configuration
        modelBuilder.Entity<Scope>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // RoleScope configuration (many-to-many)
        modelBuilder.Entity<RoleScope>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.ScopeId });
            entity.HasOne(e => e.Role)
                  .WithMany(r => r.RoleScopes)
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Scope)
                  .WithMany(s => s.RoleScopes)
                  .HasForeignKey(e => e.ScopeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Movie configuration
        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        // Hall configuration
        modelBuilder.Entity<Hall>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        // Seat configuration
        modelBuilder.Entity<Seat>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Hall)
                  .WithMany(h => h.Seats)
                  .HasForeignKey(e => e.HallId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Show configuration
        modelBuilder.Entity<Show>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Price)
                  .HasPrecision(18, 2);
            entity.HasOne(e => e.Movie)
                  .WithMany(m => m.Shows)
                  .HasForeignKey(e => e.MovieId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Hall)
                  .WithMany(h => h.Shows)
                  .HasForeignKey(e => e.HallId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Reservation configuration
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status)
                  .HasConversion(
                      v => v.ToString(),
                      v => (Domain.Enums.ReservationStatus)Enum.Parse(typeof(Domain.Enums.ReservationStatus), v));
            entity.Property(e => e.TotalPrice)
                  .HasPrecision(18, 2);
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Reservations)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Show)
                  .WithMany(s => s.Reservations)
                  .HasForeignKey(e => e.ShowId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Seat)
                  .WithMany(s => s.Reservations)
                  .HasForeignKey(e => e.SeatId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // RefreshToken configuration
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Token).IsUnique();
            entity.HasIndex(e => e.UserId);
            entity.HasOne(e => e.User)
                  .WithMany(u => u.RefreshTokens)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

