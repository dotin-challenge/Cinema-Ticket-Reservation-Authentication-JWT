using CinemaApi.DTOs;
using CinemaApi.Models;

namespace CinemaApi.Services
{
    public interface ITicketService
    {
        Task<ReserveTicketResponseDto> ReserveTicketAsync(ReserveTicketRequestDto request, Guid userId);
        Task<bool> CancelReservationAsync(Guid reservationId, Guid userId);
        Task<IEnumerable<ReserveTicketResponseDto>> GetUserReservationsAsync(Guid userId);
    }
}