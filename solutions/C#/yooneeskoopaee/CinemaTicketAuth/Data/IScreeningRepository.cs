using CinemaTicketAuth.Models;

namespace CinemaTicketAuth.Data
{
    public interface IScreeningRepository
    {
        Task<Screening?> GetByIdAsync(int id);
        Task<IEnumerable<Screening>> GetAllAsync();
        Task<Screening> CreateAsync(Screening screening);
    }
}
