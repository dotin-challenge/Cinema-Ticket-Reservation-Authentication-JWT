namespace CinemaReservation.Application.Tickets;


public record ReserveTicketRequest(Guid ScreeningId, List<string> Seats);
public record ReserveTicketResponse(Guid ReservationId, string Status, Guid ScreeningId, List<string> Seats);
