using CinemaReservation.Domain.Entities;

namespace CinemaReservation.Domain.Repositories;


public interface IUserRepository
{
    User? GetByUsername(string username);
    void Add(User user);
    bool Exists(string username);
}

public interface IScreeningRepository
{
    IEnumerable<Screening> GetAll();
    Screening? Get(Guid id);
    void Add(Screening screening);
}

public interface IReservationRepository
{
    TicketReservation? Get(Guid id);
    void Add(TicketReservation reservation);
}