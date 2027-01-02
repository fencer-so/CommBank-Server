
using CommBank.Models;
using CommBank.Services;

namespace CommBank.Tests.Fake;

public class FakeUsersService : IUsersService
{
    private readonly List<User> _users;
    private readonly User _user;

    public FakeUsersService(List<User> users, User user)
    {
        _users = users;
        _user = user;
    }

    public Task<List<User>> GetAsync() =>
        Task.FromResult(_users);

    public Task<User?> GetAsync(string id) =>
        Task.FromResult<User?>(_user);

    public Task CreateAsync(User newUser) =>
        Task.CompletedTask;

    public Task UpdateAsync(string id, User updatedUser) =>
        Task.CompletedTask;

    public Task RemoveAsync(string id) =>
        Task.CompletedTask;

    public Task AddAccountIdAsync(string userId, string accountId) =>
        Task.CompletedTask;

    public Task RemoveAccountIdAsync(string userId, string accountId) =>
        Task.CompletedTask;
}
