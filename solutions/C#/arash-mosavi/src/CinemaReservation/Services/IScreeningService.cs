using CinemaReservation.DTOs.Screening;

namespace CinemaReservation.Services;

public interface IScreeningService
{
    Task<ScreeningResponse> CreateAsync(CreateScreeningRequest request, Guid userId);
    Task<IEnumerable<ScreeningResponse>> GetAllAsync();
}
