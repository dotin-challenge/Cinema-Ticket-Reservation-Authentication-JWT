using CinemaApi.DTOs;

namespace CinemaApi.Services
{
    public interface IRateLimitingService
    {
        Task<bool> IsLoginAllowedAsync(string email, string ipAddress);
        Task RecordFailedLoginAttemptAsync(string email, string ipAddress);
        Task RecordSuccessfulLoginAsync(string email, string ipAddress);
        Task ResetLoginAttemptsAsync(string email, string ipAddress);
        Task<LoginRateLimitInfo> GetLoginRateLimitInfoAsync(string email, string ipAddress);
    }

    public class LoginRateLimitInfo
    {
        public bool IsAllowed { get; set; }
        public int AttemptsRemaining { get; set; }
        public DateTime? LockoutEnd { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}