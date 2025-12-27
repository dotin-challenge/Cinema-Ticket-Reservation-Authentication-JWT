using CinemaReservation.Domain.Entities;
using CinemaReservation.Domain.Repositories;

namespace CinemaReservation.Application.Screenings;

public class ScreeningService
{
    private readonly IScreeningRepository _repo;

    public ScreeningService(IScreeningRepository repo) => _repo = repo;

    public ScreeningResponse Create(CreateScreeningRequest req)
    {
        var s = new Screening(req.MovieTitle, req.StartTime, req.TotalSeats);
        _repo.Add(s);
        return new ScreeningResponse(s.Id, s.MovieTitle, s.StartTime, s.TotalSeats);
    }

    public IEnumerable<ScreeningResponse> GetAll()
    {
        return _repo.GetAll()
            .Select(s => new ScreeningResponse(s.Id, s.MovieTitle, s.StartTime, s.TotalSeats));
    }
}