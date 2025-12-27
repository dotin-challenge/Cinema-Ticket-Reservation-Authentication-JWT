using CinemaReservation.Domain.Entities;
using CinemaReservation.Domain.Repositories;

namespace CinemaReservation.Application.Tickets;

public class TicketService
{
    private readonly IReservationRepository _reservations;
    private readonly IScreeningRepository _screenings;

    public TicketService(IReservationRepository reservations, IScreeningRepository screenings)
    {
        _reservations = reservations;
        _screenings = screenings;
    }

    public ReserveTicketResponse Reserve(string username, ReserveTicketRequest req)
    {
        var screening = _screenings.Get(req.ScreeningId);
        if (screening is null)
            throw new KeyNotFoundException("screening_not_found");

        foreach (var seat in req.Seats)
        {
            if (screening.IsSeatTaken(seat))
                throw new InvalidOperationException($"seat_already_reserved:{seat}");
        }

        foreach (var seat in req.Seats)
            screening.ReserveSeat(seat);

        var reservation = new TicketReservation
        {
            ScreeningId = req.ScreeningId,
            Seats = req.Seats,
            Username = username
        };

        _reservations.Add(reservation);

        return new ReserveTicketResponse(reservation.ReservationId, "reserved", req.ScreeningId, req.Seats);
    }
}