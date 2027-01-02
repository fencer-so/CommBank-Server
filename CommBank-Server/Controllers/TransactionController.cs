


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MongoDB.Bson;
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
    private readonly IAccountsService _accountsService;
    private readonly IUsersService _usersService;

    public TransactionController(
        ITransactionsService transactionsService,
        IGoalsService goalsService,
        IAccountsService accountsService,
        IUsersService usersService)
    {
        _transactionsService = transactionsService;
        _goalsService = goalsService;
        _accountsService = accountsService;
        _usersService = usersService;
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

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

    [HttpPost]
    public async Task<IActionResult> Post(Transaction newTransaction)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (newTransaction.Amount <= 0)
            return BadRequest("Amount must be greater than zero.");

        if (newTransaction.AccountId == null ||
            !ObjectId.TryParse(newTransaction.AccountId, out _))
            return BadRequest("A valid source account is required.");

        var user = await _usersService.GetAsync(userId);

        if (user == null ||
            user.AccountIds == null ||
            !user.AccountIds.Contains(newTransaction.AccountId))
            return NotFound("Source account not found.");

        var sourceAccount =
            await _accountsService.GetAsync(newTransaction.AccountId);

        if (sourceAccount == null)
            return NotFound("Source account not found.");

        if (newTransaction.TransactionType == TransactionType.Transfer)
        {
            if (string.IsNullOrWhiteSpace(newTransaction.DestinationAccountId) ||
                !ObjectId.TryParse(newTransaction.DestinationAccountId, out _))
                return BadRequest("A valid destination account is required.");

            if (newTransaction.AccountId == newTransaction.DestinationAccountId)
                return BadRequest("Source and destination accounts must be different.");

            if (!user.AccountIds.Contains(newTransaction.DestinationAccountId))
                return NotFound("Destination account not found.");

            var destinationAccount =
                await _accountsService.GetAsync(newTransaction.DestinationAccountId);

            if (destinationAccount == null)
                return NotFound("Destination account not found.");
        }
        else
        {
            newTransaction.DestinationAccountId = null;
        }

        if (!string.IsNullOrWhiteSpace(newTransaction.GoalId))
        {
            var goal = await _goalsService.GetAsync(newTransaction.GoalId);

            if (goal == null || goal.UserId != userId)
                return NotFound("Goal not found.");
        }

        // Deduct from the source account for Debit and Transfer.
        if (newTransaction.TransactionType == TransactionType.Debit ||
            newTransaction.TransactionType == TransactionType.Transfer)
        {
            var deducted = await _accountsService.UpdateBalanceAsync(
                newTransaction.AccountId,
                -newTransaction.Amount
            );

            if (!deducted)
                return BadRequest("Insufficient account balance.");
        }

        // Add money to the destination account for Credit.
        // For Transfer, add money to the destination account.
        string? creditedAccountId = null;

        if (newTransaction.TransactionType == TransactionType.Credit)
        {
            creditedAccountId = newTransaction.AccountId;
        }
        else if (newTransaction.TransactionType == TransactionType.Transfer)
        {
            creditedAccountId = newTransaction.DestinationAccountId;
        }

        if (creditedAccountId != null)
        {
            var credited = await _accountsService.UpdateBalanceAsync(
                creditedAccountId,
                newTransaction.Amount
            );

            if (!credited)
            {
                if (newTransaction.TransactionType == TransactionType.Transfer)
                {
                    await _accountsService.UpdateBalanceAsync(
                        newTransaction.AccountId,
                        newTransaction.Amount
                    );
                }

                return StatusCode(500, "Unable to update account balance.");
            }
        }

        newTransaction.UserId = userId;

        try
        {
            await _transactionsService.CreateAsync(newTransaction);

            await _accountsService.AddTransactionIdAsync(
                newTransaction.AccountId,
                newTransaction.Id!
            );

            if (newTransaction.TransactionType == TransactionType.Transfer)
            {
                await _accountsService.AddTransactionIdAsync(
                    newTransaction.DestinationAccountId!,
                    newTransaction.Id!
                );
            }
        }
        catch
        {
            // Compensate balance changes if saving or linking fails.
            if (newTransaction.TransactionType == TransactionType.Credit)
            {
                await _accountsService.UpdateBalanceAsync(
                    newTransaction.AccountId,
                    -newTransaction.Amount
                );
            }
            else if (newTransaction.TransactionType == TransactionType.Debit)
            {
                await _accountsService.UpdateBalanceAsync(
                    newTransaction.AccountId,
                    newTransaction.Amount
                );
            }
            else if (newTransaction.TransactionType == TransactionType.Transfer)
            {
                await _accountsService.UpdateBalanceAsync(
                    newTransaction.AccountId,
                    newTransaction.Amount
                );

                await _accountsService.UpdateBalanceAsync(
                    newTransaction.DestinationAccountId!,
                    -newTransaction.Amount
                );
            }

            return StatusCode(500, "Unable to save transaction.");
        }

        return CreatedAtAction(
            nameof(Get),
            new { id = newTransaction.Id },
            newTransaction
        );
    }

    [HttpPut("{id:length(24)}")]
    public IActionResult Update(string id, Transaction updatedTransaction)
    {
        return Conflict(
            "Editing financial transactions is temporarily disabled."
        );
    }

    [HttpDelete("{id:length(24)}")]
    public IActionResult Delete(string id)
    {
        return Conflict(
            "Deleting financial transactions is temporarily disabled."
        );
    }
}
