
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CommBank.Services;
using CommBank.Models;

namespace CommBank.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountsService _accountsService;
    private readonly IUsersService _usersService;

    public AccountController(
        IAccountsService accountsService,
        IUsersService usersService)
    {
        _accountsService = accountsService;
        _usersService = usersService;
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    // GET: api/Account
    [HttpGet]
    public async Task<ActionResult<List<Account>>> Get()
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var user = await _usersService.GetAsync(userId);

        if (user == null)
            return Unauthorized();

        var accountIds = user.AccountIds ?? new List<string>();
        var allAccounts = await _accountsService.GetAsync();

        var accounts = allAccounts
            .Where(a => accountIds.Contains(a.Id ?? ""))
            .ToList();

        return Ok(accounts);
    }

    // GET: api/Account/{id}
    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<Account>> Get(string id)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var user = await _usersService.GetAsync(userId);

        if (user == null || !(user.AccountIds ?? new List<string>()).Contains(id))
            return NotFound("Account not found.");

        var account = await _accountsService.GetAsync(id);

        if (account == null)
            return NotFound("Account not found.");

        return Ok(account);
    }

    // POST: api/Account
    [HttpPost]
    public async Task<IActionResult> Post(Account newAccount)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var user = await _usersService.GetAsync(userId);

        if (user == null)
            return Unauthorized();

        // Never trust IDs supplied by the client.
        newAccount.Id = null;
        newAccount.TransactionIds = new List<string>();

        await _accountsService.CreateAsync(newAccount);

        if (string.IsNullOrEmpty(newAccount.Id))
            return StatusCode(500, "Account creation failed.");

        await _usersService.AddAccountIdAsync(userId, newAccount.Id);

        return CreatedAtAction(
            nameof(Get),
            new { id = newAccount.Id },
            newAccount
        );
    }

    // PUT: api/Account/{id}
    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(
        string id,
        Account updatedAccount)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var user = await _usersService.GetAsync(userId);

        if (user == null || !(user.AccountIds ?? new List<string>()).Contains(id))
            return NotFound("Account not found.");

        var account = await _accountsService.GetAsync(id);

        if (account == null)
            return NotFound("Account not found.");

        updatedAccount.Id = account.Id;
        updatedAccount.TransactionIds = account.TransactionIds;

        await _accountsService.UpdateAsync(id, updatedAccount);

        return NoContent();
    }

    // DELETE: api/Account/{id}
    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var user = await _usersService.GetAsync(userId);

        if (user == null || !(user.AccountIds ?? new List<string>()).Contains(id))
            return NotFound("Account not found.");

        var account = await _accountsService.GetAsync(id);

        if (account == null)
            return NotFound("Account not found.");

        await _accountsService.RemoveAsync(id);
        await _usersService.RemoveAccountIdAsync(userId, id);

        return NoContent();
    }


