namespace CinemaReservation.Domain.Entities;

public class Screening
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string MovieTitle { get; private set; } = default!;
    public DateTimeOffset StartTime { get; private set; }
    public int TotalSeats { get; private set; }
    public HashSet<string> ReservedSeats { get; } = new(StringComparer.OrdinalIgnoreCase);

    private Screening() { }

    public Screening(string title, DateTimeOffset startTime, int totalSeats)
    {
        MovieTitle = title;
        StartTime = startTime;
        TotalSeats = totalSeats;
    }

    public bool ReserveSeat(string seat) => ReservedSeats.Add(seat);
    public bool IsSeatTaken(string seat) => ReservedSeats.Contains(seat);
}