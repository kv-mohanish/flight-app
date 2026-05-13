IF DB_ID('FlightDB') IS NULL
BEGIN
    CREATE DATABASE FlightDB;
END;
GO

USE FlightDB;
GO

IF OBJECT_ID('dbo.Flights', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.Flights;
END;
GO

CREATE TABLE dbo.Flights
(
    FlightId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Flights PRIMARY KEY,
    FlightNumber VARCHAR(20) NOT NULL,
    SourceCity VARCHAR(100) NOT NULL,
    DestinationCity VARCHAR(100) NOT NULL,
    DepartureTime DATETIME NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    AvailableSeats INT NOT NULL
);
GO

INSERT INTO dbo.Flights (FlightNumber, SourceCity, DestinationCity, DepartureTime, Price, AvailableSeats)
VALUES
    ('FA101', 'New York', 'Chicago', '2026-06-01T08:30:00', 199.99, 120),
    ('FA205', 'Los Angeles', 'Seattle', '2026-06-02T13:45:00', 149.50, 95),
    ('FA330', 'Dallas', 'Miami', '2026-06-03T17:15:00', 229.00, 80);
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetAllFlights
AS
BEGIN
    SET NOCOUNT ON;

    SELECT FlightId, FlightNumber, SourceCity, DestinationCity, DepartureTime, Price, AvailableSeats
    FROM dbo.Flights
    ORDER BY FlightId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetFlightById
    @FlightId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT FlightId, FlightNumber, SourceCity, DestinationCity, DepartureTime, Price, AvailableSeats
    FROM dbo.Flights
    WHERE FlightId = @FlightId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_InsertFlight
    @FlightNumber VARCHAR(20),
    @SourceCity VARCHAR(100),
    @DestinationCity VARCHAR(100),
    @DepartureTime DATETIME,
    @Price DECIMAL(18,2),
    @AvailableSeats INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Flights (FlightNumber, SourceCity, DestinationCity, DepartureTime, Price, AvailableSeats)
    VALUES (@FlightNumber, @SourceCity, @DestinationCity, @DepartureTime, @Price, @AvailableSeats);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS FlightId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UpdateFlight
    @FlightId INT,
    @FlightNumber VARCHAR(20),
    @SourceCity VARCHAR(100),
    @DestinationCity VARCHAR(100),
    @DepartureTime DATETIME,
    @Price DECIMAL(18,2),
    @AvailableSeats INT,
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Flights
    SET FlightNumber = @FlightNumber,
        SourceCity = @SourceCity,
        DestinationCity = @DestinationCity,
        DepartureTime = @DepartureTime,
        Price = @Price,
        AvailableSeats = @AvailableSeats
    WHERE FlightId = @FlightId;

    SET @RowsAffected = @@ROWCOUNT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_DeleteFlight
    @FlightId INT,
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Flights
    WHERE FlightId = @FlightId;

    SET @RowsAffected = @@ROWCOUNT;
END;
GO
