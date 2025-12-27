using CinemaReservationSystem.Application.DTOs.Reservation;
using FluentValidation;

namespace CinemaReservationSystem.Application.Validators;

public class CreateReservationRequestValidator : AbstractValidator<CreateReservationRequest>
{
    public CreateReservationRequestValidator()
    {
        RuleFor(x => x.ShowId)
            .GreaterThan(0).WithMessage("Show ID must be greater than 0");

        RuleFor(x => x.SeatId)
            .GreaterThan(0).WithMessage("Seat ID must be greater than 0");
    }
}

