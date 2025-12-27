using CinemaReservation.Domain.Entities;
using CinemaReservation.Domain.Repositories;

namespace CinemaReservation.Infrastructure.Repositories;

public class InMemoryReservationRepository : IReservationRepository
{
    private readonly Dictionary<Guid, TicketReservation> _store = new();

    public TicketReservation? Get(Guid id) => _store.TryGetValue(id, out var r) ? r : null;
    public void Add(TicketReservation reservation) => _store[reservation.ReservationId] = reservation;
}
