using CinemaApi.Models;

namespace CinemaApi.Services
{
    public interface ITokenService
    {
        string GenerateToken(User user);
        int GetTokenExpiryMinutes();
        string GetScopesForRole(string role);
    }
}