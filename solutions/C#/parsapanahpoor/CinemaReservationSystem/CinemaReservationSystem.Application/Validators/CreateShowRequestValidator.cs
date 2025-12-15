using CinemaReservationSystem.Application.DTOs.Show;
using FluentValidation;

namespace CinemaReservationSystem.Application.Validators;

public class CreateShowRequestValidator : AbstractValidator<CreateShowRequest>
{
    public CreateShowRequestValidator()
    {
        RuleFor(x => x.MovieId)
            .GreaterThan(0).WithMessage("Movie ID must be greater than 0");

        RuleFor(x => x.HallId)
            .GreaterThan(0).WithMessage("Hall ID must be greater than 0");

        RuleFor(x => x.ShowTime)
            .NotEmpty().WithMessage("Show time is required")
            .Must(BeInFuture).WithMessage("Show time must be in the future");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0")
            .LessThanOrEqualTo(1000000).WithMessage("Price must not exceed 1,000,000");
    }

    private bool BeInFuture(DateTime showTime)
    {
        return showTime > DateTime.UtcNow;
    }
}

