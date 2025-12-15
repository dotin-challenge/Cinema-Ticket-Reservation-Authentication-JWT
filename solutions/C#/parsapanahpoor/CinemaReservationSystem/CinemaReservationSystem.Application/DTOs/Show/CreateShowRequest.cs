using System.ComponentModel.DataAnnotations;

namespace CinemaReservationSystem.Application.DTOs.Show;

public class CreateShowRequest
{
    [Required(ErrorMessage = "Movie ID is required")]
    public int MovieId { get; set; }

    [Required(ErrorMessage = "Hall ID is required")]
    public int HallId { get; set; }

    [Required(ErrorMessage = "Show time is required")]
    public DateTime ShowTime { get; set; }

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }
}

