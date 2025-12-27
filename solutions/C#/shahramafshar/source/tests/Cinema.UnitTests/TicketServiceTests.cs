using CinemaReservation.Application.Tickets;
using CinemaReservation.Domain.Entities;
using CinemaReservation.Domain.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.UnitTests;

public class TicketServiceTests
{
    [Fact]
    public void Reserve_FreeSeats_Succeeds()
    {
        var screening = new Screening("Movie", DateTimeOffset.UtcNow.AddHours(1), 100);
        var sRepo = new Mock<IScreeningRepository>();
        sRepo.Setup(r => r.Get(It.IsAny<Guid>())).Returns(screening);

        var rRepo = new Mock<IReservationRepository>();
        var service = new TicketService(rRepo.Object, sRepo.Object);

        var resp = service.Reserve("alice", new ReserveTicketRequest(Guid.NewGuid(), new List<string> { "A1", "A2" }));

        Assert.Equal("reserved", resp.Status);
        Assert.Contains("A1", resp.Seats);
        Assert.True(screening.IsSeatTaken("A1"));
    }

    [Fact]
    public void Reserve_DuplicateSeat_ThrowsInvalidOperation()
    {
        var screening = new Screening("Movie", DateTimeOffset.UtcNow.AddHours(1), 100);
        screening.ReserveSeat("A1");

        var sRepo = new Mock<IScreeningRepository>();
        sRepo.Setup(r => r.Get(It.IsAny<Guid>())).Returns(screening);

        var rRepo = new Mock<IReservationRepository>();
        var service = new TicketService(rRepo.Object, sRepo.Object);

        Assert.Throws<InvalidOperationException>(() =>
            service.Reserve("alice", new ReserveTicketRequest(Guid.NewGuid(), new List<string> { "A1" })));
    }
}