namespace CinemaApi.Models
{
    public class LoginAttempt
    {
        public int Id { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime AttemptTime { get; set; } = DateTime.UtcNow;
        public bool Success { get; set; }
    }
}