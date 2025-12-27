namespace CinemaReservation.Application.Screenings;



public record CreateScreeningRequest(string MovieTitle, DateTimeOffset StartTime, int TotalSeats);
public record ScreeningResponse(Guid Id, string MovieTitle, DateTimeOffset StartTime, int TotalSeats);
