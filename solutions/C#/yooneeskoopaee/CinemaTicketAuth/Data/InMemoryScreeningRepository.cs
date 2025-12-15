using CinemaTicketAuth.Models;

namespace CinemaTicketAuth.Data
{
    public class InMemoryScreeningRepository : IScreeningRepository
    {
        private readonly List<Screening> _screenings = new();
        private int _nextId = 1;

        public Task<Screening?> GetByIdAsync(int id)
        {
            var screening = _screenings.FirstOrDefault(s => s.Id == id);
            return Task.FromResult(screening);
        }

        public Task<IEnumerable<Screening>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Screening>>(_screenings);
        }

        public Task<Screening> CreateAsync(Screening screening)
        {
            screening.Id = _nextId++;
            _screenings.Add(screening);
            return Task.FromResult(screening);
        }
    }
}
