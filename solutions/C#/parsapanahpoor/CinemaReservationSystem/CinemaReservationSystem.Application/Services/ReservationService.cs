using CinemaReservationSystem.Application.DTOs.Reservation;
using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Domain.Common;
using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Enums;
using CinemaReservationSystem.Domain.Repositories;

namespace CinemaReservationSystem.Application.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IShowRepository _showRepository;
    private readonly IRepository<Seat> _seatRepository;

    public ReservationService(
        IReservationRepository reservationRepository,
        IShowRepository showRepository,
        IRepository<Seat> seatRepository)
    {
        _reservationRepository = reservationRepository;
        _showRepository = showRepository;
        _seatRepository = seatRepository;
    }

    public async Task<ReservationResponse> CreateReservationAsync(CreateReservationRequest request, int userId)
    {
        // Get show with details
        var show = await _showRepository.GetShowWithDetailsAsync(request.ShowId);
        if (show == null)
        {
            throw new InvalidOperationException("Screening not found");
        }

        // Check if show time is in the future
        if (show.ShowTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException("Cannot reserve tickets for past screenings");
        }

        // Get seat
        var seat = await _seatRepository.GetByIdAsync(request.SeatId);
        if (seat == null)
        {
            throw new InvalidOperationException("Seat not found");
        }

        // Check if seat belongs to the hall
        if (seat.HallId != show.HallId)
        {
            throw new InvalidOperationException("Seat does not belong to this screening's hall");
        }

        // Check if seat is already reserved
        if (await _reservationRepository.IsSeatReservedAsync(request.ShowId, request.SeatId))
        {
            throw new InvalidOperationException("Seat is already reserved");
        }

        // Create reservation
        var reservation = new Reservation
        {
            UserId = userId,
            ShowId = request.ShowId,
            SeatId = request.SeatId,
            TotalPrice = show.Price,
            Status = ReservationStatus.Confirmed,
            ReservationDate = DateTime.UtcNow
        };

        await _reservationRepository.AddAsync(reservation);

        // Return response
        return new ReservationResponse
        {
            Id = reservation.Id,
            ShowId = reservation.ShowId,
            MovieTitle = show.Movie.Title,
            HallName = show.Hall.Name,
            SeatNumber = seat.SeatNumber,
            ShowTime = show.ShowTime,
            TotalPrice = reservation.TotalPrice,
            Status = reservation.Status.ToString(),
            ReservationDate = reservation.ReservationDate
        };
    }

    public async Task<ReservationResponse> CreateReservationByScreeningAndSeatAsync(int screeningId, string seatNumber, int userId)
    {
        // Get show with details
        var show = await _showRepository.GetShowWithDetailsAsync(screeningId);
        if (show == null)
        {
            throw new InvalidOperationException("Screening not found");
        }

        // Check if show time is in the future
        if (show.ShowTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException("Cannot reserve tickets for past screenings");
        }

        // Find seat by seat number in the hall
        var allSeats = await _seatRepository.GetAllAsync();
        var seat = allSeats.FirstOrDefault(s => s.HallId == show.HallId && s.SeatNumber == seatNumber);
        
        if (seat == null)
        {
            throw new InvalidOperationException($"Seat {seatNumber} not found in this hall");
        }

        // Check if seat is already reserved
        if (await _reservationRepository.IsSeatReservedAsync(screeningId, seat.Id))
        {
            throw new InvalidOperationException("Seat is already reserved");
        }

        // Create reservation
        var reservation = new Reservation
        {
            UserId = userId,
            ShowId = screeningId,
            SeatId = seat.Id,
            TotalPrice = show.Price,
            Status = ReservationStatus.Confirmed,
            ReservationDate = DateTime.UtcNow
        };

        await _reservationRepository.AddAsync(reservation);

        // Return response
        return new ReservationResponse
        {
            Id = reservation.Id,
            ShowId = reservation.ShowId,
            MovieTitle = show.Movie.Title,
            HallName = show.Hall.Name,
            SeatNumber = seat.SeatNumber,
            ShowTime = show.ShowTime,
            TotalPrice = reservation.TotalPrice,
            Status = reservation.Status.ToString(),
            ReservationDate = reservation.ReservationDate
        };
    }

    public async Task<IEnumerable<ReservationResponse>> GetUserReservationsAsync(int userId)
    {
        var reservations = await _reservationRepository.GetReservationsByUserIdAsync(userId);

        return reservations.Select(r => new ReservationResponse
        {
            Id = r.Id,
            ShowId = r.ShowId,
            MovieTitle = r.Show.Movie.Title,
            HallName = r.Show.Hall.Name,
            SeatNumber = r.Seat.SeatNumber,
            ShowTime = r.Show.ShowTime,
            TotalPrice = r.TotalPrice,
            Status = r.Status.ToString(),
            ReservationDate = r.ReservationDate
        });
    }
}

