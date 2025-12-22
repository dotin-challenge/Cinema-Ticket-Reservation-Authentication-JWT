using System.ComponentModel.DataAnnotations;

namespace CinemaApi.DTOs
{
    public class CreateScreeningRequestDto
    {
        [Required]
        [StringLength(200)]
        public string MovieTitle { get; set; } = string.Empty;

        [Required]
        //[FutureDate(ErrorMessage = "Screening must be in the future")]
        public DateTime StartsAt { get; set; }

        [Required]
        [StringLength(50)]
        public string Hall { get; set; } = string.Empty;

        [Range(1, 500)]
        public int TotalSeats { get; set; }

        [Range(0.01, 1000)]
        public decimal Price { get; set; }
    }

    public class ScreeningResponseDto
    {
        public int Id { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }
        public string Hall { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }

    // Custom validation attribute
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date <= DateTime.UtcNow)
                {
                    return new ValidationResult(ErrorMessage ?? "Date must be in the future");
                }
            }
            return ValidationResult.Success;
        }
    }
}