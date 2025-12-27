namespace CinemaReservation.API.Authorization;




public static class Scopes
{
    public const string TicketsReserve = "tickets.reserve";
    public const string ScreeningsCreate = "screenings.create";
}

public static class Policies
{
    public const string TicketsReserve = "policy.tickets.reserve";
    public const string ScreeningsCreate = "policy.screenings.create";
}