using FlightBookingAPI.Models;

namespace FlightBookingAPI.Repositories;

public interface IFlightRepository
{
    Task<IEnumerable<Flight>> GetAllFlightsAsync();

    Task<Flight?> GetFlightByIdAsync(int flightId);

    Task<int> AddFlightAsync(Flight flight);

    Task<bool> UpdateFlightAsync(Flight flight);

    Task<bool> DeleteFlightAsync(int flightId);
}
