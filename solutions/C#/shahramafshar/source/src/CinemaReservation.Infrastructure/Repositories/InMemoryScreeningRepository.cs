using CinemaReservation.Domain.Entities;
using CinemaReservation.Domain.Repositories;

namespace CinemaReservation.Infrastructure.Repositories;

public class InMemoryScreeningRepository : IScreeningRepository
{
    private readonly Dictionary<Guid, Screening> _store = new();

    public IEnumerable<Screening> GetAll() => _store.Values;
    public Screening? Get(Guid id) => _store.TryGetValue(id, out var s) ? s : null;
    public void Add(Screening screening) => _store[screening.Id] = screening;
}
