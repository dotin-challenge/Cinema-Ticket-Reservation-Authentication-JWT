using CinemaReservation.Domain.Entities;
using CinemaReservation.DTOs.Screening;
using CinemaReservation.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaReservation.Services;

public class ScreeningService : IScreeningService
{
    private readonly ApplicationDbContext _context;

    public ScreeningService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ScreeningResponse> CreateAsync(CreateScreeningRequest request, Guid userId)
    {
        var screening = new Screening
        {
            MovieTitle = request.MovieTitle,
            StartsAt = request.StartsAt,
            Hall = request.Hall,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        _context.Screenings.Add(screening);
        await _context.SaveChangesAsync();

        return new ScreeningResponse
        {
            Id = screening.Id,
            MovieTitle = screening.MovieTitle,
            StartsAt = screening.StartsAt,
            Hall = screening.Hall
        };
    }

    public async Task<IEnumerable<ScreeningResponse>> GetAllAsync()
    {
        return await _context.Screenings
            .Select(s => new ScreeningResponse
            {
                Id = s.Id,
                MovieTitle = s.MovieTitle,
                StartsAt = s.StartsAt,
                Hall = s.Hall
            })
            .ToListAsync();
    }
}
