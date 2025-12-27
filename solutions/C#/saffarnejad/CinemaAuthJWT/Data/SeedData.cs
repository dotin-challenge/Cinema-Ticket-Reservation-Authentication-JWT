using CinemaAuthJWT.Models;
using CinemaAuthJWT.Services;

namespace CinemaAuthJWT.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Users.Any() || context.Screenings.Any())
            {
                return;
            }

            var passwordHasher = new BCryptPasswordHasher();

            var users = new List<User>
            {
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "amin",
                    Email = "amin@example.com",
                    PasswordHash = passwordHasher.HashPassword("Am!n123"),
                    Role = "User",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    IsActive = true
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash = passwordHasher.HashPassword("Adm!n123"),
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow.AddDays(-60),
                    IsActive = true
                }
            };

            context.Users.AddRange(users);

            var screenings = new List<Screening>
            {
                new Screening
                {
                    Id = Guid.NewGuid(),
                    MovieTitle = "Interstellar",
                    Hall = "Hall 1",
                    StartsAt = DateTime.UtcNow.AddDays(1).AddHours(20),
                    TotalSeats = 100,
                    AvailableSeats = 100,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    CreatedBy = users[1].Id // admin
                },
                new Screening
                {
                    Id = Guid.NewGuid(),
                    MovieTitle = "The Matrix",
                    Hall = "Hall 2",
                    StartsAt = DateTime.UtcNow.AddDays(2).AddHours(18),
                    TotalSeats = 80,
                    AvailableSeats = 80,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    CreatedBy = users[1].Id // admin
                },
                new Screening
                {
                    Id = Guid.NewGuid(),
                    MovieTitle = "Inception",
                    Hall = "Hall 1",
                    StartsAt = DateTime.UtcNow.AddDays(3).AddHours(21),
                    TotalSeats = 100,
                    AvailableSeats = 100,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    CreatedBy = users[1].Id // admin
                }
            };

            context.Screenings.AddRange(screenings);

            context.SaveChanges();
        }
    }
}