using System.Data;
using System.Data.SqlClient;
using FlightBookingAPI.Models;

namespace FlightBookingAPI.Repositories;

public class FlightRepository : IFlightRepository
{
    private readonly string _connectionString;

    public FlightRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("FlightDb")
            ?? throw new InvalidOperationException("Connection string 'FlightDb' was not found.");
    }

    public async Task<IEnumerable<Flight>> GetAllFlightsAsync()
    {
        var flights = new List<Flight>();

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.sp_GetAllFlights", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            flights.Add(MapFlight(reader));
        }

        return flights;
    }

    public async Task<Flight?> GetFlightByIdAsync(int flightId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.sp_GetFlightById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@FlightId", SqlDbType.Int).Value = flightId;

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

        return await reader.ReadAsync() ? MapFlight(reader) : null;
    }

    public async Task<int> AddFlightAsync(Flight flight)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.sp_InsertFlight", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        AddFlightParameters(command, flight, includeId: false);

        await connection.OpenAsync();
        var newId = await command.ExecuteScalarAsync();

        return Convert.ToInt32(newId);
    }

    public async Task<bool> UpdateFlightAsync(Flight flight)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.sp_UpdateFlight", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        AddFlightParameters(command, flight, includeId: true);
        var rowsAffected = command.Parameters.Add("@RowsAffected", SqlDbType.Int);
        rowsAffected.Direction = ParameterDirection.Output;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return Convert.ToInt32(rowsAffected.Value) > 0;
    }

    public async Task<bool> DeleteFlightAsync(int flightId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.sp_DeleteFlight", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@FlightId", SqlDbType.Int).Value = flightId;
        var rowsAffected = command.Parameters.Add("@RowsAffected", SqlDbType.Int);
        rowsAffected.Direction = ParameterDirection.Output;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return Convert.ToInt32(rowsAffected.Value) > 0;
    }

    private static void AddFlightParameters(SqlCommand command, Flight flight, bool includeId)
    {
        if (includeId)
        {
            command.Parameters.Add("@FlightId", SqlDbType.Int).Value = flight.FlightId;
        }

        command.Parameters.Add("@FlightNumber", SqlDbType.VarChar, 20).Value = flight.FlightNumber;
        command.Parameters.Add("@SourceCity", SqlDbType.VarChar, 100).Value = flight.SourceCity;
        command.Parameters.Add("@DestinationCity", SqlDbType.VarChar, 100).Value = flight.DestinationCity;
        command.Parameters.Add("@DepartureTime", SqlDbType.DateTime).Value = flight.DepartureTime;
        command.Parameters.Add("@Price", SqlDbType.Decimal).Value = flight.Price;
        command.Parameters["@Price"].Precision = 18;
        command.Parameters["@Price"].Scale = 2;
        command.Parameters.Add("@AvailableSeats", SqlDbType.Int).Value = flight.AvailableSeats;
    }

    private static Flight MapFlight(SqlDataReader reader)
    {
        return new Flight
        {
            FlightId = reader.GetInt32(reader.GetOrdinal("FlightId")),
            FlightNumber = reader.GetString(reader.GetOrdinal("FlightNumber")),
            SourceCity = reader.GetString(reader.GetOrdinal("SourceCity")),
            DestinationCity = reader.GetString(reader.GetOrdinal("DestinationCity")),
            DepartureTime = reader.GetDateTime(reader.GetOrdinal("DepartureTime")),
            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
            AvailableSeats = reader.GetInt32(reader.GetOrdinal("AvailableSeats"))
        };
    }
}
