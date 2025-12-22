using System.Net.Sockets;

namespace CinemaApi.Models
{
    public class Screening
    {
        public int Id { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }
        public string Hall { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

        // Helper method to calculate end time (assuming 2 hours runtime)
        public void CalculateEndTime()
        {
            EndsAt = StartsAt.AddHours(2);
        }
    }
}