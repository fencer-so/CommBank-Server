
using Microsoft.AspNetCore.Mvc;
using CommBank.Services;
using CommBank.Models;

namespace CommBank.Controllers;

[ApiController]
[Route("api/Auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Post([FromBody] LoginInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Email) ||
            string.IsNullOrWhiteSpace(input.Password))
        {
            return BadRequest("Email and password are required.");
        }

        var user = await _authService.Login(
            input.Email.Trim(),
            input.Password
        );

        if (user == null)
        {
            return Unauthorized("Invalid email or password.");
        }

        return Ok(new
        {
            message = "Login successful",
            userId = user.Id,
            name = user.Name,
            email = user.Email
        });
    }
}