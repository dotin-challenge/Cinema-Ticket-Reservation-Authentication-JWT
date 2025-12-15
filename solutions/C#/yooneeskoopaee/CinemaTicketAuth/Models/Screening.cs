namespace CinemaTicketAuth.Models
{
    public class Screening
    {
        public int Id { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public string Hall { get; set; } = string.Empty;
    }
}
