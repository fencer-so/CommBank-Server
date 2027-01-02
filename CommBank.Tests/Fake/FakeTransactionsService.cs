using CommBank.Models;
using CommBank.Services;

namespace CommBank.Tests.Fake;

public class FakeTransactionsService : ITransactionsService
{
    private readonly List<Transaction> _transactions;
    private readonly Transaction _transaction;

    public FakeTransactionsService(List<Transaction> transactions, Transaction transaction)
    {
        _transactions = transactions;
        _transaction = transaction;
    }

    public Task<List<Transaction>> GetAsync() =>
        Task.FromResult(_transactions);

    public Task<List<Transaction>?> GetForUserAsync(string id) =>
        Task.FromResult<List<Transaction>?>(_transactions
            .Where(transaction => transaction.UserId == id)
            .ToList());

    public Task<Transaction?> GetAsync(string id) =>
        Task.FromResult<Transaction?>(_transaction);

    public Task CreateAsync(Transaction newTransaction) =>
        Task.CompletedTask;

    public Task UpdateAsync(string id, Transaction updatedTransaction) =>
        Task.CompletedTask;

    public Task RemoveAsync(string id) =>
        Task.CompletedTask;
}