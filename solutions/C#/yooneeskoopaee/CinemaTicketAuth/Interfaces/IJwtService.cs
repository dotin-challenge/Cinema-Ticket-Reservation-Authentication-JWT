using CinemaTicketAuth.Models;

namespace CinemaTicketAuth.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user);
        bool ValidateToken(string token);
    }
}
