# Flight Booking Management System

This mini project demonstrates a layered flight booking CRUD application using:

- ASP.NET Core Web API
- ADO.NET with `SqlConnection`, `SqlCommand`, `SqlDataReader`, `ExecuteReaderAsync`, and `ExecuteNonQueryAsync`
- SQL Server stored procedures
- Console client API consumption with `HttpClient`
- JSON serialization and deserialization

## Project Structure

```text
Database/FlightDB.sql                 SQL Server database, table, sample data, and stored procedures
FlightBookingAPI/                     ASP.NET Core Web API
  Controllers/FlightsController.cs    REST API endpoints
  Models/Flight.cs                    Flight model
  Repositories/                       ADO.NET repository layer
FlightBookingClient/                  Console client using HttpClient
```

## Database Setup

1. Open SQL Server Management Studio or Azure Data Studio.
2. Connect to your SQL Server instance.
3. Run `Database/FlightDB.sql` to create the `FlightDB` database, `Flights` table, stored procedures, and sample records.
4. Update the `FlightDb` connection string in `FlightBookingAPI/appsettings.json` if your SQL Server instance is not `localhost`.

## Running the Web API

```bash
dotnet run --project FlightBookingAPI
```

The API exposes the following endpoints:

| Method | Endpoint | Operation |
| --- | --- | --- |
| GET | `/api/flights` | Get all flights |
| GET | `/api/flights/{id}` | Get a flight by id |
| POST | `/api/flights` | Add a flight |
| PUT | `/api/flights` | Update a flight |
| DELETE | `/api/flights/{id}` | Delete a flight |

## Running the Console Client

Start the Web API first, then run:

```bash
dotnet run --project FlightBookingClient
```

The client displays this menu:

1. View Flights
2. Add Flight
3. Update Flight
4. Delete Flight
5. Exit

If your API uses a different URL, change the `BaseAddress` value in `FlightBookingClient/Program.cs`.
