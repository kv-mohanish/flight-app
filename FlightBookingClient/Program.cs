using System.Globalization;
using System.Net.Http.Json;
using FlightBookingClient.Models;

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(Environment.GetEnvironmentVariable("FLIGHT_API_URL") ?? "http://localhost:5000/")
};

while (true)
{
    DisplayMenu();
    Console.Write("Enter your choice: ");
    var choice = Console.ReadLine();

    if (choice is null) return;

    try
    {
        switch (choice)
        {
            case "1":
                await ViewFlightsAsync(httpClient);
                break;
            case "2":
                await AddFlightAsync(httpClient);
                break;
            case "3":
                await UpdateFlightAsync(httpClient);
                break;
            case "4":
                await DeleteFlightAsync(httpClient);
                break;
            case "5":
                Console.WriteLine("Goodbye!");
                return;
            default:
                Console.WriteLine("Invalid choice. Please select an option from 1 to 5.");
                break;
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"API request failed: {ex.Message}");
    }
    catch (TaskCanceledException ex)
    {
        Console.WriteLine($"API request timed out: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected error: {ex.Message}");
    }

    Console.WriteLine();
}

static void DisplayMenu()
{
    Console.WriteLine("===== Flight Booking Client =====");
    Console.WriteLine("1. View Flights");
    Console.WriteLine("2. Add Flight");
    Console.WriteLine("3. Update Flight");
    Console.WriteLine("4. Delete Flight");
    Console.WriteLine("5. Exit");
}

static async Task ViewFlightsAsync(HttpClient httpClient)
{
    var flights = await httpClient.GetFromJsonAsync<List<Flight>>("api/flights") ?? [];

    if (flights.Count == 0)
    {
        Console.WriteLine("No flights found.");
        return;
    }

    Console.WriteLine("ID | Flight No | Source -> Destination | Departure | Price | Seats");
    Console.WriteLine(new string('-', 90));

    foreach (var flight in flights)
    {
        Console.WriteLine($"{flight.FlightId} | {flight.FlightNumber} | {flight.SourceCity} -> {flight.DestinationCity} | {flight.DepartureTime:g} | {flight.Price:C} | {flight.AvailableSeats}");
    }
}

static async Task AddFlightAsync(HttpClient httpClient)
{
    var flight = ReadFlightDetails();
    var response = await httpClient.PostAsJsonAsync("api/flights", flight);

    if (response.IsSuccessStatusCode)
    {
        var createdFlight = await response.Content.ReadFromJsonAsync<Flight>();
        Console.WriteLine($"Flight added successfully with id {createdFlight?.FlightId}.");
        return;
    }

    Console.WriteLine($"Failed to add flight. Status: {(int)response.StatusCode} {response.ReasonPhrase}");
}

static async Task UpdateFlightAsync(HttpClient httpClient)
{
    var flightId = ReadInt("Enter FlightId to update: ");
    var flight = ReadFlightDetails();
    flight.FlightId = flightId;

    var response = await httpClient.PutAsJsonAsync("api/flights", flight);

    Console.WriteLine(response.IsSuccessStatusCode
        ? "Flight updated successfully."
        : $"Failed to update flight. Status: {(int)response.StatusCode} {response.ReasonPhrase}");
}

static async Task DeleteFlightAsync(HttpClient httpClient)
{
    var flightId = ReadInt("Enter FlightId to delete: ");
    var response = await httpClient.DeleteAsync($"api/flights/{flightId}");

    Console.WriteLine(response.IsSuccessStatusCode
        ? "Flight deleted successfully."
        : $"Failed to delete flight. Status: {(int)response.StatusCode} {response.ReasonPhrase}");
}

static Flight ReadFlightDetails()
{
    return new Flight
    {
        FlightNumber = ReadRequiredString("Enter flight number: "),
        SourceCity = ReadRequiredString("Enter source city: "),
        DestinationCity = ReadRequiredString("Enter destination city: "),
        DepartureTime = ReadDateTime("Enter departure time (yyyy-MM-dd HH:mm): "),
        Price = ReadDecimal("Enter price: "),
        AvailableSeats = ReadInt("Enter available seats: ")
    };
}

static string ReadRequiredString(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var value = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(value))
        {
            return value.Trim();
        }

        Console.WriteLine("Value is required.");
    }
}

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out var value) && value >= 0)
        {
            return value;
        }

        Console.WriteLine("Please enter a valid non-negative integer.");
    }
}

static decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        Console.WriteLine("Please enter a valid non-negative decimal value.");
    }
}

static DateTime ReadDateTime(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var value))
        {
            return value;
        }

        Console.WriteLine("Please enter a date and time in yyyy-MM-dd HH:mm format.");
    }
}
