using CinemaApi.DTOs;
using CinemaApi.Models;

namespace CinemaApi.Services
{
    public interface IScreeningService
    {
        Task<Screening> CreateScreeningAsync(CreateScreeningRequestDto request, string createdBy);
        Task<IEnumerable<ScreeningResponseDto>> GetActiveScreeningsAsync();
        Task<Screening?> GetScreeningByIdAsync(int id);
        Task<bool> HasAvailableSeatsAsync(int screeningId, int seatsRequired = 1);
    }
}