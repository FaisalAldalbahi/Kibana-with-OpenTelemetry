using Microsoft.AspNetCore.Mvc;

namespace ConsoleAPP.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;

    public HealthController(ILogger<HealthController> logger)
    {
        _logger = logger;
    }

    // GET: api/health
    [HttpGet]
    public IActionResult GetHealth()
    {
        _logger.LogInformation("Health check requested");

        var health = new
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0",
            Service = "TestAPI"
        };

        return Ok(health);
    }

    // GET: api/health/ping
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        _logger.LogDebug("Ping endpoint called");
        return Ok(new { Message = "Pong", Timestamp = DateTime.UtcNow });
    }

    // GET: api/health/error
    [HttpGet("error")]
    public IActionResult SimulateError()
    {
        _logger.LogWarning("Simulating an error for testing purposes");

        try
        {
            throw new InvalidOperationException("This is a simulated error for testing logging");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Simulated error occurred");
            return StatusCode(500, new { Error = "Internal Server Error", Message = ex.Message });
        }
    }
}
