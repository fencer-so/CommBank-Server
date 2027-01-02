using CommBank.Models;
using MongoDB.Driver;

namespace CommBank.Services;

public class AuthService : IAuthService
{
    private readonly IMongoCollection<User> _usersCollection;

    public AuthService(IMongoDatabase mongoDatabase)
    {
        _usersCollection = mongoDatabase.GetCollection<User>("Users");
    }

    public async Task<User?> Login(string email, string password)
    {
        var user = await _usersCollection
            .Find(x => x.Email == email.Trim())
            .FirstOrDefaultAsync();

        if (user == null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(user.Password))
        {
            return null;
        }

        bool isCorrectPassword;

        try
        {
            isCorrectPassword = BCrypt.Net.BCrypt.Verify(
                password,
                user.Password
            );
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return null;
        }

        return isCorrectPassword ? user : null;
    }
}