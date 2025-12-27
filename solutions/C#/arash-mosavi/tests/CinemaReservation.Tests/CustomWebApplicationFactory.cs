using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CinemaReservation.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("JWT_SIGNING_KEY", "ThisIsAVeryLongSecretKeyForTestingPurposesOnly123456789!");

        builder.UseEnvironment("Development");
    }
}
