using CinemaTicketAuth.Models;

namespace CinemaTicketAuth.Data
{
    public interface IReservationRepository
    {
        Task<Reservation> CreateAsync(Reservation reservation);
        Task<bool> IsSeatReservedAsync(int screeningId, string seatNumber);
    }
}
