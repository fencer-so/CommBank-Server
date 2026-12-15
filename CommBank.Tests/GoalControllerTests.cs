using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;

namespace CommBank.Tests;

public class GoalControllerTests
{
    private readonly FakeCollections collections;

    public GoalControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async void GetAll()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get();

        // Assert
        var index = 0;
        foreach (Goal goal in result)
        {
            Assert.IsAssignableFrom<Goal>(goal);
            Assert.Equal(goals[index].Id, goal.Id);
            Assert.Equal(goals[index].Name, goal.Name);
            index++;
        }
    }

    [Fact]
    public async void Get()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get(goals[0].Id!);

        // Assert
        Assert.IsAssignableFrom<Goal>(result.Value);
        Assert.Equal(goals[0], result.Value);
        Assert.NotEqual(goals[1], result.Value);
    }

    [Fact]
    public async Task GetForUser()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        var expectedUserId = users[0].Id!;
        foreach (var goal in goals)
        {
            goal.UserId = expectedUserId;
        }

        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.GetForUser(expectedUserId);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result!);

        foreach (Goal goal in result!)
        {
            Assert.IsAssignableFrom<Goal>(goal);
            Assert.Equal(expectedUserId, goal.UserId);
        }
    }

    [Fact]
    public async Task GetForUser_ForwardsUserIdAndReturnsNullWhenServiceReturnsNull()
    {
        // Arrange
        var users = collections.GetUsers();
        var requestedUserId = users[1].Id!;
        var spyGoalsService = new NullGoalsForUserSpyService();
        IUsersService usersService = new FakeUsersService(users, users[1]);
        GoalController controller = new(spyGoalsService, usersService)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext()
            }
        };

        // Act
        var result = await controller.GetForUser(requestedUserId);

        // Assert
        Assert.Equal(requestedUserId, spyGoalsService.LastRequestedUserId);
        Assert.Null(result);
    }

    private sealed class NullGoalsForUserSpyService : IGoalsService
    {
        public string? LastRequestedUserId { get; private set; }

        public Task<List<Goal>> GetAsync() => Task.FromResult(new List<Goal>());

        public Task<List<Goal>?> GetForUserAsync(string id)
        {
            LastRequestedUserId = id;
            return Task.FromResult<List<Goal>?>(null);
        }

        public Task<Goal?> GetAsync(string id) => Task.FromResult<Goal?>(null);

        public Task CreateAsync(Goal newGoal) => Task.CompletedTask;

        public Task UpdateAsync(string id, Goal updatedGoal) => Task.CompletedTask;

        public Task RemoveAsync(string id) => Task.CompletedTask;
    }
}