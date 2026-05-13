using FlightBookingAPI.Models;
using FlightBookingAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FlightBookingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController : ControllerBase
{
    private readonly IFlightRepository _flightRepository;
    private readonly ILogger<FlightsController> _logger;

    public FlightsController(IFlightRepository flightRepository, ILogger<FlightsController> logger)
    {
        _flightRepository = flightRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Flight>>> GetFlights()
    {
        try
        {
            var flights = await _flightRepository.GetAllFlightsAsync();
            return Ok(flights);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flights.");
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving flights.");
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Flight>> GetFlightById(int id)
    {
        try
        {
            var flight = await _flightRepository.GetFlightByIdAsync(id);

            return flight is null ? NotFound($"Flight with id {id} was not found.") : Ok(flight);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flight with id {FlightId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the flight.");
        }
    }

    [HttpPost]
    public async Task<ActionResult<Flight>> AddFlight([FromBody] Flight flight)
    {
        if (flight is null)
        {
            return BadRequest("Flight details are required.");
        }

        try
        {
            var newFlightId = await _flightRepository.AddFlightAsync(flight);
            flight.FlightId = newFlightId;

            return CreatedAtAction(nameof(GetFlightById), new { id = newFlightId }, flight);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding flight.");
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while adding the flight.");
        }
    }

    [HttpPut]
    public async Task<IActionResult> UpdateFlight([FromBody] Flight flight)
    {
        if (flight is null || flight.FlightId <= 0)
        {
            return BadRequest("A valid flight id and flight details are required.");
        }

        try
        {
            var updated = await _flightRepository.UpdateFlightAsync(flight);

            return updated ? NoContent() : NotFound($"Flight with id {flight.FlightId} was not found.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating flight with id {FlightId}.", flight.FlightId);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the flight.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteFlight(int id)
    {
        try
        {
            var deleted = await _flightRepository.DeleteFlightAsync(id);

            return deleted ? NoContent() : NotFound($"Flight with id {id} was not found.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting flight with id {FlightId}.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the flight.");
        }
    }
}
