using CinemaReservationSystem.Domain.Common;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Domain.Repositories;

public interface IReservationRepository : IRepository<Reservation>
{
    Task<IEnumerable<Reservation>> GetReservationsByUserIdAsync(int userId);
    Task<IEnumerable<Reservation>> GetReservationsByShowIdAsync(int showId);
    Task<bool> IsSeatReservedAsync(int showId, int seatId);
}

