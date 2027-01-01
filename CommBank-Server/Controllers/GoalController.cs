
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CommBank.Services;
using CommBank.Models;

namespace CommBank.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class GoalController : ControllerBase
{
    private readonly IGoalsService _goalsService;

    public GoalController(IGoalsService goalsService)
    {
        _goalsService = goalsService;
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    // GET: api/Goal
    [HttpGet]
    public async Task<ActionResult<List<Goal>>> Get()
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var goals = await _goalsService.GetForUserAsync(userId);

        return Ok(goals ?? new List<Goal>());
    }

    // GET: api/Goal/{id}
    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<Goal>> Get(string id)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var goal = await _goalsService.GetAsync(id);

        if (goal == null || goal.UserId != userId)
            return NotFound("Goal not found.");

        return Ok(goal);
    }

    // POST: api/Goal
    [HttpPost]
    public async Task<IActionResult> Post(Goal newGoal)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        // Never trust a UserId supplied by the client.
        newGoal.UserId = userId;

        await _goalsService.CreateAsync(newGoal);

        return CreatedAtAction(
            nameof(Get),
            new { id = newGoal.Id },
            newGoal
        );
    }

    // PUT: api/Goal/{id}
    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(
        string id,
        Goal updatedGoal)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var goal = await _goalsService.GetAsync(id);

        if (goal == null || goal.UserId != userId)
            return NotFound("Goal not found.");

        updatedGoal.Id = goal.Id;
        updatedGoal.UserId = goal.UserId;
        updatedGoal.TransactionIds = goal.TransactionIds;
        updatedGoal.TagIds = goal.TagIds;

        await _goalsService.UpdateAsync(id, updatedGoal);

        return NoContent();
    }

    // DELETE: api/Goal/{id}
    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var goal = await _goalsService.GetAsync(id);

        if (goal == null || goal.UserId != userId)
            return NotFound("Goal not found.");

        await _goalsService.RemoveAsync(id);

        return NoContent();
    }
}
