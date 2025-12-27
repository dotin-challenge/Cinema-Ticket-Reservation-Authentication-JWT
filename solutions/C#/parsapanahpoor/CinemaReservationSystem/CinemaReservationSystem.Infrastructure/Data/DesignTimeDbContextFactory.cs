using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CinemaReservationSystem.Infrastructure.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        
        // Use SQL Server for migrations
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=CinemaReservationDb;Trusted_Connection=true;TrustServerCertificate=true;",
            options => options.MigrationsAssembly("CinemaReservationSystem.Infrastructure"));

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}

