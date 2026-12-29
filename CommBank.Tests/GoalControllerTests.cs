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
    public async Task GetAll()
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
    public async Task Get()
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
        const string userId = "62a29c15f4605c4c9fa7f306";
        var goals = collections.GetGoals();
        goals[0].UserId = userId;
        goals[1].UserId = "62a29c15f4605c4c9fa7f307";
        goals[2].UserId = userId;

        var users = collections.GetUsers();
        var goalsService = new UserGoalsService(goals);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);
        controller.ControllerContext.HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();

        // Act
        var result = await controller.GetForUser(userId);

        // Assert
        Assert.Equal(userId, goalsService.RequestedUserId);
        Assert.NotNull(result);
        Assert.Equal(2, result!.Count);
        Assert.All(result, goal =>
        {
            Assert.IsAssignableFrom<Goal>(goal);
            Assert.Equal(userId, goal.UserId);
        });
        Assert.Contains(result, goal => goal.Id == goals[0].Id);
        Assert.Contains(result, goal => goal.Id == goals[2].Id);
    }

    // The shared fake ignores the user ID. Override just this interface call.
    private sealed class UserGoalsService : FakeGoalsService, IGoalsService
    {
        private readonly List<Goal> goals;
        public string? RequestedUserId { get; private set; }

        public UserGoalsService(List<Goal> goals) : base(goals, goals[0])
        {
            this.goals = goals;
        }

        Task<List<Goal>?> IGoalsService.GetForUserAsync(string id)
        {
            RequestedUserId = id;
            return Task.FromResult<List<Goal>?>(goals.FindAll(goal => goal.UserId == id));
        }
    }
}
