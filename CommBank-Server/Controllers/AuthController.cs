

using Microsoft.AspNetCore.Mvc;
using CommBank.Services;
using CommBank.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CommBank.Controllers;

[ApiController]
[Route("api/Auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;

    public AuthController(
        IAuthService authService,
        IConfiguration configuration)
    {
        _authService = authService;
        _configuration = configuration;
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

        var jwtSettings = _configuration.GetSection("Jwt");

        var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

        var securityKey = new SymmetricSecurityKey(key);

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id ?? ""),
            new Claim(ClaimTypes.Name, user.Name ?? ""),
            new Claim(ClaimTypes.Email, user.Email ?? "")
        };

        var expiresAt = DateTime.UtcNow.AddHours(1);

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return Ok(new
        {
            message = "Login successful",
            accessToken = tokenString,
            tokenType = "Bearer",
            expiresAt = expiresAt,
            userId = user.Id,
            name = user.Name,
            email = user.Email
        });
    }
}
