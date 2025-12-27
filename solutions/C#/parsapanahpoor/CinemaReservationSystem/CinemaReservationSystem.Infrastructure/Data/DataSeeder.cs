using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, IPasswordHasher passwordHasher)
    {
        // Ensure database is created
        await context.Database.EnsureCreatedAsync();

        // Check if data already exists
        if (context.Roles.Any())
        {
            return; // Data already seeded
        }

        // Seed Roles
        var adminRole = new Role
        {
            Id = 1,
            Name = "Admin",
            Description = "Administrator role with full access"
        };

        var userRole = new Role
        {
            Id = 2,
            Name = "User",
            Description = "Regular user role"
        };

        context.Roles.AddRange(adminRole, userRole);

        // Seed Scopes (using names from documentation)
        var ticketsReserveScope = new Scope
        {
            Id = 1,
            Name = "tickets:reserve",
            Description = "Reserve tickets for screenings"
        };

        var screeningsWriteScope = new Scope
        {
            Id = 2,
            Name = "screenings:write",
            Description = "Create and manage screenings"
        };

        context.Scopes.AddRange(ticketsReserveScope, screeningsWriteScope);

        // Seed RoleScopes
        // Admin has all scopes
        context.RoleScopes.Add(new RoleScope
        {
            RoleId = 1, // Admin
            ScopeId = 1  // tickets:reserve
        });

        context.RoleScopes.Add(new RoleScope
        {
            RoleId = 1, // Admin
            ScopeId = 2  // screenings:write
        });

        // User has only tickets:reserve scope
        context.RoleScopes.Add(new RoleScope
        {
            RoleId = 2, // User
            ScopeId = 1  // tickets:reserve
        });

        // Seed Users (hardcoded as per challenge requirements)
        var adminUser = new User
        {
            Id = 1,
            Username = "admin",
            Email = "admin@cinema.com",
            PasswordHash = passwordHasher.HashPassword("Admin@123!"),
            FullName = "System Administrator",
            RoleId = 1,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var regularUser = new User
        {
            Id = 2,
            Username = "user",
            Email = "user@cinema.com",
            PasswordHash = passwordHasher.HashPassword("User@123!"),
            FullName = "Regular User",
            RoleId = 2,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Additional test user
        var aliceUser = new User
        {
            Id = 3,
            Username = "alice",
            Email = "alice@cinema.com",
            PasswordHash = passwordHasher.HashPassword("P@ssw0rd!"),
            FullName = "Alice Johnson",
            RoleId = 2,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(adminUser, regularUser, aliceUser);

        // Seed Movies
        var movies = new List<Movie>
        {
            new Movie
            {
                Id = 1,
                Title = "Interstellar",
                Description = "A team of explorers travel through a wormhole in space",
                Duration = 169,
                Genre = "Sci-Fi",
                ReleaseDate = new DateTime(2014, 11, 7)
            },
            new Movie
            {
                Id = 2,
                Title = "The Matrix",
                Description = "A computer hacker learns about the true nature of reality",
                Duration = 136,
                Genre = "Sci-Fi",
                ReleaseDate = new DateTime(1999, 3, 31)
            },
            new Movie
            {
                Id = 3,
                Title = "Inception",
                Description = "A thief who steals corporate secrets through dream-sharing technology",
                Duration = 148,
                Genre = "Sci-Fi",
                ReleaseDate = new DateTime(2010, 7, 16)
            }
        };

        context.Movies.AddRange(movies);

        // Seed Halls
        var halls = new List<Hall>
        {
            new Hall
            {
                Id = 1,
                Name = "Hall 1",
                Capacity = 100
            },
            new Hall
            {
                Id = 2,
                Name = "Hall 2",
                Capacity = 150
            },
            new Hall
            {
                Id = 3,
                Name = "Hall 3",
                Capacity = 200
            }
        };

        context.Halls.AddRange(halls);

        // Seed Seats for each hall
        var seats = new List<Seat>();
        var seatId = 1;

        foreach (var hall in halls)
        {
            var rows = hall.Capacity / 10; // 10 seats per row
            for (int row = 1; row <= rows; row++)
            {
                for (int seatNum = 1; seatNum <= 10; seatNum++)
                {
                    seats.Add(new Seat
                    {
                        Id = seatId++,
                        HallId = hall.Id,
                        SeatNumber = $"{(char)('A' + row - 1)}{seatNum}",
                        RowNumber = row
                    });
                }
            }
        }

        context.Seats.AddRange(seats);

        // Seed some initial screenings
        var screenings = new List<Show>
        {
            new Show
            {
                Id = 1,
                MovieId = 1, // Interstellar
                HallId = 1,  // Hall 1
                ShowTime = DateTime.UtcNow.AddDays(1).Date.AddHours(20).AddMinutes(30),
                Price = 15.00m,
                CreatedBy = 1 // Admin
            },
            new Show
            {
                Id = 2,
                MovieId = 2, // The Matrix
                HallId = 2,  // Hall 2
                ShowTime = DateTime.UtcNow.AddDays(2).Date.AddHours(19),
                Price = 12.50m,
                CreatedBy = 1 // Admin
            }
        };

        context.Shows.AddRange(screenings);

        await context.SaveChangesAsync();
    }
}

