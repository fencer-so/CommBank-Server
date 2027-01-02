
using CommBank.Models;
using MongoDB.Driver;

namespace CommBank.Services;

public class AccountsService : IAccountsService
{
    private readonly IMongoCollection<Account> _accountsCollection;

    public AccountsService(IMongoDatabase mongoDatabase)
    {
        _accountsCollection = mongoDatabase.GetCollection<Account>("Accounts");
    }

    public async Task<List<Account>> GetAsync() =>
        await _accountsCollection.Find(_ => true).ToListAsync();

    public async Task<Account?> GetAsync(string id) =>
        await _accountsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Account newAccount) =>
        await _accountsCollection.InsertOneAsync(newAccount);

    public async Task UpdateAsync(string id, Account updatedAccount) =>
        await _accountsCollection.ReplaceOneAsync(x => x.Id == id, updatedAccount);

    public async Task RemoveAsync(string id) =>
        await _accountsCollection.DeleteOneAsync(x => x.Id == id);

    // Update balance atomically. Negative amounts represent deductions.
    public async Task<bool> UpdateBalanceAsync(string accountId, double amount)
    {
        var filter = Builders<Account>.Filter.Eq(x => x.Id, accountId);

        if (amount < 0)
        {
            filter &= Builders<Account>.Filter.Gte(x => x.Balance, -amount);
        }

        var update = Builders<Account>.Update.Inc(x => x.Balance, amount);

        var result = await _accountsCollection.UpdateOneAsync(filter, update);

        return result.ModifiedCount == 1;
    }

    // Link a transaction to an account.
    public async Task AddTransactionIdAsync(string accountId, string transactionId)
    {
        await _accountsCollection.UpdateOneAsync(
            x => x.Id == accountId && x.TransactionIds == null,
            Builders<Account>.Update.Set(x => x.TransactionIds, new List<string>())
        );

        await _accountsCollection.UpdateOneAsync(
            x => x.Id == accountId,
            Builders<Account>.Update.AddToSet(x => x.TransactionIds, transactionId)
        );
    }

    // Remove a transaction reference from an account.
    public async Task RemoveTransactionIdAsync(string accountId, string transactionId)
    {
        await _accountsCollection.UpdateOneAsync(
            x => x.Id == accountId,
            Builders<Account>.Update.Pull(x => x.TransactionIds, transactionId)
        );
    }
}
