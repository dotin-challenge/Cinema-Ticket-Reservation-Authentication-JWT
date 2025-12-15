namespace CinemaTicketAuth.DTOs
{
    public class CreateScreeningRequest
    {
        public string MovieTitle { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public string Hall { get; set; } = string.Empty;
    }
}
