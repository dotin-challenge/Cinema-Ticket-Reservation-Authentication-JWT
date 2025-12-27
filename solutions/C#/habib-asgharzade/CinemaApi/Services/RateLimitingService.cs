using CinemaApi.Data;
using CinemaApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CinemaApi.Services
{
    public class RateLimitingService : IRateLimitingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;
        private readonly ILogger<RateLimitingService> _logger;

        public RateLimitingService(
            ApplicationDbContext context,
            IConfiguration configuration,
            IMemoryCache cache,
            ILogger<RateLimitingService> logger)
        {
            _context = context;
            _configuration = configuration;
            _cache = cache;
            _logger = logger;
        }

        public async Task<bool> IsLoginAllowedAsync(string email, string ipAddress)
        {
            var settings = GetRateLimitSettings();

            // Check cache first (for performance)
            var cacheKey = $"{email}_{ipAddress}";
            if (_cache.TryGetValue(cacheKey, out bool cachedResult))
            {
                return cachedResult;
            }

            // Check if account is locked
            var lockout = await _context.AccountLockouts
                .Where(l => l.Email == email && l.LockoutEnd > DateTime.UtcNow)
                .OrderByDescending(l => l.LockoutEnd)
                .FirstOrDefaultAsync();

            if (lockout != null)
            {
                _logger.LogWarning("Login blocked for {Email} from {IpAddress}. Lockout until {LockoutEnd}",
                    email, ipAddress, lockout.LockoutEnd);
                return false;
            }

            // Check recent failed attempts
            var recentAttempts = await _context.LoginAttempts
                .Where(a => a.Email == email && a.AttemptTime > DateTime.UtcNow.AddMinutes(-settings.LoginWindowMinutes))
                .CountAsync();

            var ipAttempts = await _context.LoginAttempts
                .Where(a => a.IpAddress == ipAddress && !a.Success
                    && a.AttemptTime > DateTime.UtcNow.AddMinutes(-settings.LoginWindowMinutes))
                .CountAsync();

            bool isAllowed = recentAttempts < settings.MaxLoginAttempts
                && ipAttempts < settings.MaxLoginAttempts * 2; // More lenient for IP

            // Cache result for 30 seconds
            _cache.Set(cacheKey, isAllowed, TimeSpan.FromSeconds(30));

            return isAllowed;
        }

        public async Task RecordFailedLoginAttemptAsync(string email, string ipAddress)
        {
            var settings = GetRateLimitSettings();

            // Record the attempt
            var attempt = new LoginAttempt
            {
                IpAddress = ipAddress,
                Email = email,
                AttemptTime = DateTime.UtcNow,
                Success = false
            };

            _context.LoginAttempts.Add(attempt);
            await _context.SaveChangesAsync();

            // Check if we should lock the account
            var recentAttempts = await _context.LoginAttempts
                .Where(a => a.Email == email && !a.Success
                    && a.AttemptTime > DateTime.UtcNow.AddMinutes(-settings.LoginWindowMinutes))
                .CountAsync();

            if (recentAttempts >= settings.MaxLoginAttempts)
            {
                var lockout = new AccountLockout
                {
                    Email = email,
                    IpAddress = ipAddress,
                    LockoutEnd = DateTime.UtcNow.AddMinutes(settings.LockoutMinutes),
                    Reason = "Too many failed login attempts"
                };

                _context.AccountLockouts.Add(lockout);
                await _context.SaveChangesAsync();

                _logger.LogWarning("Account {Email} locked for {Minutes} minutes due to {Attempts} failed attempts",
                    email, settings.LockoutMinutes, recentAttempts);
            }

            // Clear cache
            _cache.Remove($"{email}_{ipAddress}");
        }

        public async Task RecordSuccessfulLoginAsync(string email, string ipAddress)
        {
            // Record successful attempt
            var attempt = new LoginAttempt
            {
                IpAddress = ipAddress,
                Email = email,
                AttemptTime = DateTime.UtcNow,
                Success = true
            };

            _context.LoginAttempts.Add(attempt);

            // Clear any existing lockouts for this email
            var lockouts = await _context.AccountLockouts
                .Where(l => l.Email == email && l.LockoutEnd > DateTime.UtcNow)
                .ToListAsync();

            if (lockouts.Any())
            {
                _context.AccountLockouts.RemoveRange(lockouts);
                _logger.LogInformation("Cleared lockouts for {Email} after successful login", email);
            }

            await _context.SaveChangesAsync();

            // Clear cache
            _cache.Remove($"{email}_{ipAddress}");
        }

        public async Task ResetLoginAttemptsAsync(string email, string ipAddress)
        {
            // Remove recent failed attempts for this email
            var windowStart = DateTime.UtcNow.AddMinutes(-GetRateLimitSettings().LoginWindowMinutes);

            var attempts = await _context.LoginAttempts
                .Where(a => a.Email == email && !a.Success && a.AttemptTime > windowStart)
                .ToListAsync();

            if (attempts.Any())
            {
                _context.LoginAttempts.RemoveRange(attempts);
                await _context.SaveChangesAsync();
            }

            // Clear cache
            _cache.Remove($"{email}_{ipAddress}");
        }

        public async Task<LoginRateLimitInfo> GetLoginRateLimitInfoAsync(string email, string ipAddress)
        {
            var settings = GetRateLimitSettings();

            // Check lockout
            var lockout = await _context.AccountLockouts
                .Where(l => l.Email == email && l.LockoutEnd > DateTime.UtcNow)
                .OrderByDescending(l => l.LockoutEnd)
                .FirstOrDefaultAsync();

            if (lockout != null)
            {
                return new LoginRateLimitInfo
                {
                    IsAllowed = false,
                    AttemptsRemaining = 0,
                    LockoutEnd = lockout.LockoutEnd,
                    Message = $"Account is locked until {lockout.LockoutEnd:HH:mm}. Reason: {lockout.Reason}"
                };
            }

            // Check recent attempts
            var recentAttempts = await _context.LoginAttempts
                .Where(a => a.Email == email && !a.Success
                    && a.AttemptTime > DateTime.UtcNow.AddMinutes(-settings.LoginWindowMinutes))
                .CountAsync();

            var attemptsRemaining = Math.Max(0, settings.MaxLoginAttempts - recentAttempts);

            return new LoginRateLimitInfo
            {
                IsAllowed = attemptsRemaining > 0,
                AttemptsRemaining = attemptsRemaining,
                LockoutEnd = null,
                Message = attemptsRemaining > 0
                    ? $"You have {attemptsRemaining} login attempt(s) remaining"
                    : "Too many failed attempts. Account will be locked on next failed attempt."
            };
        }

        private RateLimitSettings GetRateLimitSettings()
        {
            return new RateLimitSettings
            {
                MaxLoginAttempts = _configuration.GetValue<int>("RateLimiting:MaxLoginAttempts", 5),
                LoginWindowMinutes = _configuration.GetValue<int>("RateLimiting:LoginWindowMinutes", 15),
                LockoutMinutes = _configuration.GetValue<int>("RateLimiting:LockoutMinutes", 30),
                GlobalRequestsPerMinute = _configuration.GetValue<int>("RateLimiting:GlobalRequestsPerMinute", 100)
            };
        }
    }

    public class RateLimitSettings
    {
        public int MaxLoginAttempts { get; set; }
        public int LoginWindowMinutes { get; set; }
        public int LockoutMinutes { get; set; }
        public int GlobalRequestsPerMinute { get; set; }
    }
}