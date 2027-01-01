

using Microsoft.AspNetCore.Mvc;
using CommBank.Models;
using CommBank.Services;

namespace CommBank.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUsersService _usersService;

    public UserController(IUsersService usersService)
    {
        _usersService = usersService;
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

    [HttpGet]
    public async Task<List<UserResponse>> Get()
    {
        var users = await _usersService.GetAsync();
        return users.Select(ToResponse).ToList();
    }

    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<UserResponse>> Get(string id)
    {
        var user = await _usersService.GetAsync(id);

        if (user is null)
            return NotFound();

        return ToResponse(user);
    }

    [HttpPost]
    public async Task<IActionResult> Post(User newUser)
    {
        await _usersService.CreateAsync(newUser);

        return CreatedAtAction(
            nameof(Get),
            new { id = newUser.Id },
            ToResponse(newUser)
        );
    }

    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(
        string id,
        UserUpdateRequest updatedUser)
    {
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

    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _usersService.GetAsync(id);

        if (user is null)
            return NotFound();

        await _usersService.RemoveAsync(id);

        return NoContent();
    }
}
