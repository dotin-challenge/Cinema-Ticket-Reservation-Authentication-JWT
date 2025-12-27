using CinemaApi.Data;
using CinemaApi.DTOs;
using CinemaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Services
{
    public class ScreeningService : IScreeningService
    {
        private readonly ApplicationDbContext _context;

        public ScreeningService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Screening> CreateScreeningAsync(CreateScreeningRequestDto request, string createdBy)
        {
            // Check for overlapping screenings in the same hall
            var overlappingScreening = await _context.Screenings
                .Where(s => s.Hall == request.Hall
                    && s.StartsAt < request.StartsAt.AddHours(3)
                    && s.EndsAt > request.StartsAt)
                .FirstOrDefaultAsync();

            if (overlappingScreening != null)
            {
                throw new InvalidOperationException($"Hall {request.Hall} is already booked for another screening");
            }

            var screening = new Screening
            {
                MovieTitle = request.MovieTitle,
                StartsAt = request.StartsAt.ToUniversalTime(),
                Hall = request.Hall,
                TotalSeats = request.TotalSeats,
                AvailableSeats = request.TotalSeats,
                Price = request.Price,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            screening.CalculateEndTime();

            _context.Screenings.Add(screening);
            await _context.SaveChangesAsync();

            return screening;
            //return MapToDto(screening);
        }

        public async Task<IEnumerable<ScreeningResponseDto>> GetActiveScreeningsAsync()
        {
            var screenings = await _context.Screenings
                .Where(s => s.IsActive && s.StartsAt > DateTime.UtcNow)
                .OrderBy(s => s.StartsAt)
                .ToListAsync();

            return screenings.Select(MapToDto);
        }

        public async Task<Screening?> GetScreeningByIdAsync(int id)
        {
            return await _context.Screenings
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
        }

        public async Task<bool> HasAvailableSeatsAsync(int screeningId, int seatsRequired = 1)
        {
            var screening = await _context.Screenings.FindAsync(screeningId);
            return screening != null && screening.AvailableSeats >= seatsRequired;
        }

        private static ScreeningResponseDto MapToDto(Screening screening)
        {
            return new ScreeningResponseDto
            {
                Id = screening.Id,
                MovieTitle = screening.MovieTitle,
                StartsAt = screening.StartsAt,
                EndsAt = screening.EndsAt,
                Hall = screening.Hall,
                TotalSeats = screening.TotalSeats,
                AvailableSeats = screening.AvailableSeats,
                Price = screening.Price,
                IsActive = screening.IsActive
            };
        }
    }
}