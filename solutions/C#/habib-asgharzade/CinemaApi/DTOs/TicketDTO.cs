using System.ComponentModel.DataAnnotations;

namespace CinemaApi.DTOs
{
    public class ReserveTicketRequestDto
    {
        [Required]
        public int ScreeningId { get; set; }

        [Required]
        [RegularExpression(@"^[A-Z]\d{1,3}$", ErrorMessage = "Seat number must be like A1, B12, etc.")]
        public string SeatNumber { get; set; } = string.Empty;
    }

    public class ReserveTicketResponseDto
    {
        public Guid ReservationId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ReservationCode { get; set; } = string.Empty;
        public DateTime ReservedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public string MovieTitle { get; set; } = string.Empty;
        public DateTime ScreeningTime { get; set; }
    }
}