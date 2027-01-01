



using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CommBank.Models;
using CommBank.Services;

namespace CommBank.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUsersService _usersService;

    public UserController(IUsersService usersService)
    {
        _usersService = usersService;
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private static UserResponse ToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            AccountIds = user.AccountIds,
            GoalIds = user.GoalIds,
            TransactionIds = user.TransactionIds
        };
    }

    // GET: api/User
    [HttpGet]
    public async Task<ActionResult<UserResponse>> Get()
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var user = await _usersService.GetAsync(userId);

        if (user is null)
            return NotFound();

        return Ok(ToResponse(user));
    }

    // GET: api/User/{id}
    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<UserResponse>> Get(string id)
    {
        var userId = GetCurrentUserId();

        if (userId != id)
            return NotFound();

        var user = await _usersService.GetAsync(id);

        if (user is null)
            return NotFound();

        return Ok(ToResponse(user));
    }

    // POST: api/User (Public registration)
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Post(User newUser)
    {
        await _usersService.CreateAsync(newUser);

        return StatusCode(201, ToResponse(newUser));
    }

    // PUT: api/User/{id}
    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(
        string id,
        UserUpdateRequest updatedUser)
    {
        var userId = GetCurrentUserId();

        if (userId != id)
            return NotFound();

        var user = await _usersService.GetAsync(id);

        if (user is null)
            return NotFound();

        var userToUpdate = new User
        {
            Id = user.Id,
            Name = updatedUser.Name,
            Email = updatedUser.Email,
            Password = updatedUser.Password,
            AccountIds = user.AccountIds,
            GoalIds = user.GoalIds,
            TransactionIds = user.TransactionIds
        };

        await _usersService.UpdateAsync(id, userToUpdate);

        return NoContent();
    }

    // DELETE: api/User/{id}
    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var userId = GetCurrentUserId();

        if (userId != id)
            return NotFound();

        var user = await _usersService.GetAsync(id);

        if (user is null)
            return NotFound();

        await _usersService.RemoveAsync(id);

        return NoContent();
    }
}
