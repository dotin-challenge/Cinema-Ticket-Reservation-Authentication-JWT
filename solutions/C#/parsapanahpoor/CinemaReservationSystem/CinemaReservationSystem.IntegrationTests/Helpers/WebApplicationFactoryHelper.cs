using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Infrastructure.Data;

namespace CinemaReservationSystem.IntegrationTests.Helpers;

public class WebApplicationFactoryHelper : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        
        builder.ConfigureAppConfiguration((context, config) =>
        {
            // Add test configuration
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:SecretKey"] = "ThisIsAVeryLongSecretKeyForJWTTokenSigningThatShouldBeAtLeast256BitsLongForHS256Algorithm!@#$%",
                ["Jwt:Issuer"] = "cinema-auth",
                ["Jwt:Audience"] = "cinema-api",
                ["Jwt:AccessTokenExpirationMinutes"] = "60",
                ["Jwt:RefreshTokenExpirationDays"] = "7"
            });
        });
        
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add InMemory database for testing with unique name per test
            var dbName = Guid.NewGuid().ToString();
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase(dbName);
            });

            // Build the service provider
            var sp = services.BuildServiceProvider();

            // Create a scope to obtain a reference to the database context
            using (var scope = sp.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<ApplicationDbContext>();

                // Ensure the database is created and seeded
                db.Database.EnsureDeleted(); // Delete existing database
                db.Database.EnsureCreated();
                
                // Seed data only if database is empty
                if (!db.Users.Any())
                {
                    var passwordHasher = scopedServices.GetRequiredService<IPasswordHasher>();
                    DataSeeder.SeedAsync(db, passwordHasher).Wait();
                }
            }
        });
    }
}
