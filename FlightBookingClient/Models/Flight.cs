namespace FlightBookingClient.Models;

public class Flight
{
    public int FlightId { get; set; }

    public string FlightNumber { get; set; } = string.Empty;

    public string SourceCity { get; set; } = string.Empty;

    public string DestinationCity { get; set; } = string.Empty;

    public DateTime DepartureTime { get; set; }

    public decimal Price { get; set; }

    public int AvailableSeats { get; set; }
}
