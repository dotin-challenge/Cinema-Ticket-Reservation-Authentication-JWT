using CinemaTicketAuth.Models;

namespace CinemaTicketAuth.Data
{
    public class InMemoryReservationRepository : IReservationRepository
    {
        private readonly List<Reservation> _reservations = new();

        public Task<Reservation> CreateAsync(Reservation reservation)
        {
            _reservations.Add(reservation);
            return Task.FromResult(reservation);
        }

        public Task<bool> IsSeatReservedAsync(int screeningId, string seatNumber)
        {
            var exists = _reservations.Any(r =>
                r.ScreeningId == screeningId &&
                r.SeatNumber.Equals(seatNumber, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(exists);
        }
    }
}
