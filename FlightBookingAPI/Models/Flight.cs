using System.ComponentModel.DataAnnotations;

namespace FlightBookingAPI.Models;

public class Flight
{
    public int FlightId { get; set; }

    [Required, StringLength(20)]
    public string FlightNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string SourceCity { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string DestinationCity { get; set; } = string.Empty;

    public DateTime DepartureTime { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int AvailableSeats { get; set; }
}
