namespace CinemaApi.Models
{
    public class AccountLockout
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public DateTime LockoutEnd { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsLocked => LockoutEnd > DateTime.UtcNow;
    }
}