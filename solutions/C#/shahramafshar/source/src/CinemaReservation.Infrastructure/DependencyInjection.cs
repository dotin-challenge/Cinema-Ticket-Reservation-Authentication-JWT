using CinemaReservation.Application.Auth;
using CinemaReservation.Application.Screenings;
using CinemaReservation.Application.Services;
using CinemaReservation.Application.Tickets;
using CinemaReservation.Domain.Repositories;
using CinemaReservation.Infrastructure.Repositories;
using CinemaReservation.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;

namespace CinemaReservation.Infrastructure;


public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IUserRepository, InMemoryUserRepository>();
        services.AddSingleton<IScreeningRepository, InMemoryScreeningRepository>();
        services.AddSingleton<IReservationRepository, InMemoryReservationRepository>();

        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.AddScoped<AuthService>();
        services.AddScoped<ScreeningService>();
        services.AddScoped<TicketService>();

        return services;
    }
}
