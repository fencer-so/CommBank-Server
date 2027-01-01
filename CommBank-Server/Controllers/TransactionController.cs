

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CommBank.Models;
using CommBank.Services;

namespace CommBank.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TransactionController : ControllerBase
{
    private readonly ITransactionsService _transactionsService;
    private readonly IGoalsService _goalsService;

    public TransactionController(
        ITransactionsService transactionsService,
        IGoalsService goalsService)
    {
        _transactionsService = transactionsService;
        _goalsService = goalsService;
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    // GET: api/Transaction
    [HttpGet]
    public async Task<ActionResult<List<Transaction>>> Get()
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var transactions =
            await _transactionsService.GetForUserAsync(userId);

        return Ok(transactions ?? new List<Transaction>());
    }

    // GET: api/Transaction/User/{id}
    [HttpGet("User/{id:length(24)}")]
    public async Task<IActionResult> GetForUser(string id)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (id != userId)
            return NotFound();

        var transactions =
            await _transactionsService.GetForUserAsync(userId);

        return Ok(transactions ?? new List<Transaction>());
    }

    // GET: api/Transaction/{id}
    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<Transaction>> Get(string id)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var transaction = await _transactionsService.GetAsync(id);

        if (transaction == null || transaction.UserId != userId)
            return NotFound("Transaction not found.");

        return Ok(transaction);
    }

    // POST: api/Transaction
    [HttpPost]
    public async Task<IActionResult> Post(Transaction newTransaction)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        // Verify that the goal belongs to the logged-in user.
        if (!string.IsNullOrWhiteSpace(newTransaction.GoalId))
        {
            var goal =
                await _goalsService.GetAsync(newTransaction.GoalId);

            if (goal == null || goal.UserId != userId)
                return NotFound("Goal not found.");
        }

        // Never trust UserId supplied by the client.
        newTransaction.UserId = userId;

        await _transactionsService.CreateAsync(newTransaction);

        return CreatedAtAction(
            nameof(Get),
            new { id = newTransaction.Id },
            newTransaction
        );
    }

    // PUT: api/Transaction/{id}
    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(
        string id,
        Transaction updatedTransaction)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var transaction = await _transactionsService.GetAsync(id);

        if (transaction == null || transaction.UserId != userId)
            return NotFound("Transaction not found.");

        // Verify that the new goal belongs to the logged-in user.
        if (!string.IsNullOrWhiteSpace(updatedTransaction.GoalId))
        {
            var goal =
                await _goalsService.GetAsync(updatedTransaction.GoalId);

            if (goal == null || goal.UserId != userId)
                return NotFound("Goal not found.");
        }

        updatedTransaction.Id = transaction.Id;
        updatedTransaction.UserId = transaction.UserId;

        await _transactionsService.UpdateAsync(id, updatedTransaction);

        return NoContent();
    }

    // DELETE: api/Transaction/{id}
    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var transaction = await _transactionsService.GetAsync(id);

        if (transaction == null || transaction.UserId != userId)
            return NotFound("Transaction not found.");

        await _transactionsService.RemoveAsync(id);

        return NoContent();
    }
}
