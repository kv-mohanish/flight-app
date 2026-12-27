using FlightBookingAPI.Models;

namespace FlightBookingAPI.Repositories;

// Explicit demonstration mode: no SQL credentials or server needed.
public sealed class InMemoryFlightRepository : IFlightRepository
{
    private readonly object gate = new();
    private readonly Dictionary<int, Flight> flights = new();
    private int nextId = 1;
    private static Flight Copy(Flight f) => new()
    {
        FlightId = f.FlightId, FlightNumber = f.FlightNumber, SourceCity = f.SourceCity,
        DestinationCity = f.DestinationCity, DepartureTime = f.DepartureTime,
        Price = f.Price, AvailableSeats = f.AvailableSeats
    };
    public Task<IEnumerable<Flight>> GetAllFlightsAsync()
    {
        lock (gate) return Task.FromResult<IEnumerable<Flight>>(flights.Values.Select(Copy).ToArray());
    }
    public Task<Flight?> GetFlightByIdAsync(int flightId)
    {
        lock (gate) return Task.FromResult(flights.TryGetValue(flightId, out var f) ? Copy(f) : null);
    }
    public Task<int> AddFlightAsync(Flight flight)
    {
        lock (gate)
        {
            var copy = Copy(flight);
            copy.FlightId = nextId++;
            flights.Add(copy.FlightId, copy);
            return Task.FromResult(copy.FlightId);
        }
    }
    public Task<bool> UpdateFlightAsync(Flight flight)
    {
        lock (gate)
        {
            if (!flights.ContainsKey(flight.FlightId)) return Task.FromResult(false);
            flights[flight.FlightId] = Copy(flight);
            return Task.FromResult(true);
        }
    }
    public Task<bool> DeleteFlightAsync(int flightId)
    {
        lock (gate) return Task.FromResult(flights.Remove(flightId));
    }
}
