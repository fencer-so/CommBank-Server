

using CommBank.Models;
using MongoDB.Driver;

namespace CommBank.Services;

public class UsersService : IUsersService
{
    private readonly IMongoCollection<User> _usersCollection;

    public UsersService(IMongoDatabase mongoDatabase)
    {
        _usersCollection = mongoDatabase.GetCollection<User>("Users");
    }

    public async Task<List<User>> GetAsync() =>
        await _usersCollection.Find(_ => true).ToListAsync();

    public async Task<User?> GetAsync(string id) =>
        await _usersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(User newUser)
    {
        newUser.Password = BCrypt.Net.BCrypt.HashPassword(newUser.Password);
        await _usersCollection.InsertOneAsync(newUser);
    }

    public async Task UpdateAsync(string id, User updatedUser)
    {
        var existingUser = await GetAsync(id);

        if (existingUser is null)
            return;

        if (string.IsNullOrWhiteSpace(updatedUser.Password))
            updatedUser.Password = existingUser.Password;
        else
            updatedUser.Password = BCrypt.Net.BCrypt.HashPassword(updatedUser.Password);

        updatedUser.Id = existingUser.Id;

        await _usersCollection.ReplaceOneAsync(
            x => x.Id == id,
            updatedUser
        );
    }

    public async Task RemoveAsync(string id) =>
        await _usersCollection.DeleteOneAsync(x => x.Id == id);

    public async Task AddAccountIdAsync(string userId, string accountId)
    {
        // Initialize AccountIds if it is null
        await _usersCollection.UpdateOneAsync(
            x => x.Id == userId && x.AccountIds == null,
            Builders<User>.Update.Set(x => x.AccountIds, new List<string>())
        );

        // Add account ID without duplicates
        await _usersCollection.UpdateOneAsync(
            x => x.Id == userId,
            Builders<User>.Update.AddToSet(x => x.AccountIds, accountId)
        );
    }

    public async Task RemoveAccountIdAsync(string userId, string accountId)
    {
        await _usersCollection.UpdateOneAsync(
            x => x.Id == userId,
            Builders<User>.Update.Pull(x => x.AccountIds, accountId)
        );
    }
}
