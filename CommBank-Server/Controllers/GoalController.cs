using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using CommBank.Services;
using CommBank.Models;

namespace CommBank.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GoalController : ControllerBase
{
    private readonly IGoalsService _goalsService;
    private readonly IUsersService _usersService;

    public GoalController(IGoalsService goalsService, IUsersService usersService)
    {
        _goalsService = goalsService;
        _usersService = usersService;
    }

    [HttpGet]
    public async Task<List<Goal>> Get() =>
        await _goalsService.GetAsync();

    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<Goal>> Get(string id)
    {
        var goal = await _goalsService.GetAsync(id);

        if (goal is null)
        {
            return NotFound();
        }

        return goal;
    }

    [HttpGet("User/{id:length(24)}")]
    public async Task<List<Goal>?> GetForUser(string id) =>
        await _goalsService.GetForUserAsync(id);

    [HttpPost]
    public async Task<IActionResult> Post(Goal newGoal)
    {
        await _goalsService.CreateAsync(newGoal);

        if (newGoal.Id is not null && newGoal.UserId is not null)
        {
            var user = await _usersService.GetAsync(newGoal.UserId);

            if (user is not null && user.Id is not null)
            {
                if (user.GoalIds is not null)
                {
                    user.GoalIds.Add(newGoal.Id);
                }
                else
                {
                    user.GoalIds = new()
                    {
                        newGoal.Id
                    };
                }

                await _usersService.UpdateAsync(user.Id, user);
            }
        }

        return CreatedAtAction(nameof(Get), new { id = newGoal.Id }, newGoal);
    }

    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, [FromBody] JsonElement updatedFields)
    {
        if (updatedFields.ValueKind != JsonValueKind.Object)
        {
            return BadRequest();
        }

        var goal = await _goalsService.GetAsync(id);

        if (goal is null)
        {
            return NotFound();
        }

        Goal? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<Goal>(
                updatedFields.GetRawText(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
        }
        catch (JsonException)
        {
            return BadRequest();
        }

        if (parsed is null)
        {
            return BadRequest();
        }

        // Apply only properties present in the request so partial updates (e.g. {"icon": "..."})
        // preserve all existing Goal fields while still supporting full Goal PUT payloads.
        var presentKeys = new HashSet<string>(
            updatedFields.EnumerateObject().Select(prop => prop.Name),
            StringComparer.OrdinalIgnoreCase
        );

        if (presentKeys.Contains(nameof(Goal.Name)))
            goal.Name = parsed.Name;

        if (presentKeys.Contains(nameof(Goal.TargetAmount)))
            goal.TargetAmount = parsed.TargetAmount;

        if (presentKeys.Contains(nameof(Goal.TargetDate)))
            goal.TargetDate = parsed.TargetDate;

        if (presentKeys.Contains(nameof(Goal.Balance)))
            goal.Balance = parsed.Balance;

        if (presentKeys.Contains(nameof(Goal.Created)))
            goal.Created = parsed.Created;

        if (presentKeys.Contains(nameof(Goal.TransactionIds)))
            goal.TransactionIds = parsed.TransactionIds;

        if (presentKeys.Contains(nameof(Goal.TagIds)))
            goal.TagIds = parsed.TagIds;

        if (presentKeys.Contains(nameof(Goal.Icon)))
            goal.Icon = parsed.Icon;

        if (presentKeys.Contains(nameof(Goal.UserId)))
            goal.UserId = parsed.UserId;

        await _goalsService.UpdateAsync(id, goal);

        return NoContent();
    }

    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var goal = await _goalsService.GetAsync(id);

        if (goal is null)
        {
            return NotFound();
        }

        await _goalsService.RemoveAsync(id);

        return NoContent();
    }
}