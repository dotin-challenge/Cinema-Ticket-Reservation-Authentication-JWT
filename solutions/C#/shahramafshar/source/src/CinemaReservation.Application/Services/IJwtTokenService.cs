using CinemaReservation.Domain.Entities;

namespace CinemaReservation.Application.Services;



public interface IJwtTokenService
{
    (string token, int expiresInSeconds) CreateToken(User user);
}
