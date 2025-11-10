using Microsoft.AspNetCore.Mvc;

namespace ConsoleAPP.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ILogger<UsersController> _logger;

    public UsersController(ILogger<UsersController> logger)
    {
        _logger = logger;
    }

    // GET: api/users
    [HttpGet]
    public IActionResult GetAllUsers()
    {
        _logger.LogInformation("Fetching all users");
        
        var users = new[]
        {
            new { Id = 1, Username = "john.doe", Email = "john@example.com", Role = "Admin" },
            new { Id = 2, Username = "jane.smith", Email = "jane@example.com", Role = "User" },
            new { Id = 3, Username = "bob.wilson", Email = "bob@example.com", Role = "User" }
        };

        _logger.LogInformation("Retrieved {UserCount} users", users.Length);
        return Ok(users);
    }

    // GET: api/users/{id}
    [HttpGet("{id}")]
    public IActionResult GetUserById(int id)
    {
        _logger.LogInformation("Fetching user with ID: {UserId}", id);

        if (id <= 0)
        {
            _logger.LogWarning("Invalid user ID requested: {UserId}", id);
            return BadRequest(new { Error = "Invalid user ID" });
        }

        var user = new { Id = id, Username = $"user{id}", Email = $"user{id}@example.com", Role = "User" };
        
        _logger.LogInformation("User found: {Username}", user.Username);
        return Ok(user);
    }
}
