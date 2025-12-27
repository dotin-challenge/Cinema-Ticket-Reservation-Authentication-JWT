using CinemaReservation.Domain.Entities;

namespace CinemaReservation.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(User user);
    int GetAccessTokenLifetimeInSeconds();
}
