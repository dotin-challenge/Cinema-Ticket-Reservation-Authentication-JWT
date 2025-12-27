using CinemaApi.DTOs;
using CinemaApi.Models;

namespace CinemaApi.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<User?> GetUserByIdAsync(Guid userId);
    }
}