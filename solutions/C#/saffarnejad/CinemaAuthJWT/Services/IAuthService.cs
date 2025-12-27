using CinemaAuthJWT.DTOs;
using CinemaAuthJWT.Models;

namespace CinemaAuthJWT.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<RegisterRequest> RegisterAsync(RegisterRequest request);
        Task<User?> GetUserByIdAsync(Guid userId);
    }
}