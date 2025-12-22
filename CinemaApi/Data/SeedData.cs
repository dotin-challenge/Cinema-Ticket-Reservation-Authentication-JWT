using CinemaApi.Models;
using BCrypt.Net;

namespace CinemaApi.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            if (!context.Users.Any())
            {
                var users = new List<User>
                {
                    new User
                    {
                        Username = "admin",
                        Email = "admin@cinema.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                        Role = "Admin",
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Username = "john_doe",
                        Email = "john@example.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password@123"),
                        Role = "User",
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await context.Users.AddRangeAsync(users);
                await context.SaveChangesAsync();
            }

            if (!context.Screenings.Any())
            {
                var screenings = new List<Screening>
                {
                    new Screening
                    {
                        MovieTitle = "Interstellar",
                        StartsAt = DateTime.UtcNow.AddDays(1),
                        Hall = "Hall 1",
                        TotalSeats = 100,
                        AvailableSeats = 100,
                        Price = 12.99m,
                        CreatedBy = "admin",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Screening
                    {
                        MovieTitle = "Inception",
                        StartsAt = DateTime.UtcNow.AddDays(2),
                        Hall = "Hall 2",
                        TotalSeats = 80,
                        AvailableSeats = 80,
                        Price = 10.99m,
                        CreatedBy = "admin",
                        CreatedAt = DateTime.UtcNow
                    }
                };

                foreach (var screening in screenings)
                {
                    screening.CalculateEndTime();
                }

                await context.Screenings.AddRangeAsync(screenings);
                await context.SaveChangesAsync();
            }
        }
    }
}