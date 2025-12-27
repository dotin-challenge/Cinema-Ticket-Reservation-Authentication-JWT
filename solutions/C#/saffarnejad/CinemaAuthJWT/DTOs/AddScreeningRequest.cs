namespace CinemaAuthJWT.DTOs
{
    public class AddScreeningRequest
    {
        public string MovieTitle { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public string Hall { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
    }
}