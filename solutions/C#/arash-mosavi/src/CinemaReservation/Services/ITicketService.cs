using CinemaReservation.DTOs.Ticket;

namespace CinemaReservation.Services;

public interface ITicketService
{
    Task<ReserveTicketResponse?> ReserveAsync(ReserveTicketRequest request, Guid userId);
}
