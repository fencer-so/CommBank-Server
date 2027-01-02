
using CommBank.Models;
using CommBank.Services;

namespace CommBank.Tests.Fake;

public class FakeAccountsService : IAccountsService
{
    private readonly List<Account> _accounts;
    private readonly Account _account;

    public FakeAccountsService(List<Account> accounts, Account account)
    {
        _accounts = accounts;
        _account = account;
    }

    public Task<List<Account>> GetAsync() =>
        Task.FromResult(_accounts);

    public Task<Account?> GetAsync(string id) =>
        Task.FromResult<Account?>(_account);

    public Task CreateAsync(Account newAccount) =>
        Task.CompletedTask;

    public Task UpdateAsync(string id, Account updatedAccount) =>
        Task.CompletedTask;

    public Task RemoveAsync(string id) =>
        Task.CompletedTask;

    public Task<bool> UpdateBalanceAsync(string accountId, double amount) =>
        Task.FromResult(true);

    public Task AddTransactionIdAsync(string accountId, string transactionId) =>
        Task.CompletedTask;

    public Task RemoveTransactionIdAsync(string accountId, string transactionId) =>
        Task.CompletedTask;
}
