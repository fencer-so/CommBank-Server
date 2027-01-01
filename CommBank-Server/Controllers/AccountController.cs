
using Microsoft.AspNetCore.Mvc;
using CommBank.Services;
using CommBank.Models;

namespace CommBank.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountsService _accountsService;

    public AccountController(IAccountsService accountsService)
    {
        _accountsService = accountsService;
    }

    // GET: api/Account
    [HttpGet]
    public async Task<List<Account>> Get()
    {
        return await _accountsService.GetAsync();
    }

    // GET: api/Account/{id}
    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<Account>> Get(string id)
    {
        var account = await _accountsService.GetAsync(id);

        if (account == null)
        {
            return NotFound("Account not found.");
        }

        return Ok(account);
    }

    // POST: api/Account
    [HttpPost]
    public async Task<IActionResult> Post(Account newAccount)
    {
        await _accountsService.CreateAsync(newAccount);

        return CreatedAtAction(
            nameof(Get),
            new { id = newAccount.Id },
            newAccount
        );
    }

    // PUT: api/Account/{id}
    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, Account updatedAccount)
    {
        var account = await _accountsService.GetAsync(id);

        if (account == null)
        {
            return NotFound("Account not found.");
        }

        updatedAccount.Id = account.Id;

        await _accountsService.UpdateAsync(id, updatedAccount);

        return NoContent();
    }

    // DELETE: api/Account/{id}
    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var account = await _accountsService.GetAsync(id);

        if (account == null)
        {
            return NotFound("Account not found.");
        }

        await _accountsService.RemoveAsync(id);

        return NoContent();
    }
}
