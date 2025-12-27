using CinemaReservationSystem.Application.DTOs.Reservation;

namespace CinemaReservationSystem.Application.Interfaces;

public interface IReservationService
{
    Task<ReservationResponse> CreateReservationAsync(CreateReservationRequest request, int userId);
    Task<ReservationResponse> CreateReservationByScreeningAndSeatAsync(int screeningId, string seatNumber, int userId);
    Task<IEnumerable<ReservationResponse>> GetUserReservationsAsync(int userId);
}

