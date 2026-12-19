using System.Text.Json;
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
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        goals[0].UserId = users[0].Id;
        goals[1].UserId = users[1].Id;

        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);

        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;

        var result = await controller.GetForUser(goals[0].UserId!);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result!);

        foreach (Goal goal in result!)
        {
            Assert.IsAssignableFrom<Goal>(goal);
            Assert.Equal(goals[0].UserId, goal.UserId);
        }
    }

    [Fact]
    public async Task Post_AllowsGoalWithAndWithoutIcon()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        var goalWithIcon = new Goal { Id = "4", Name = "Emergency Fund", TargetAmount = 5000, Icon = "🛟" };
        var goalWithoutIcon = new Goal { Id = "5", Name = "Laptop Upgrade", TargetAmount = 2000 };

        // Act
        var resWithIcon = await controller.Post(goalWithIcon);
        var resWithoutIcon = await controller.Post(goalWithoutIcon);

        // Assert
        var createdWithIcon = Assert.IsType<CreatedAtActionResult>(resWithIcon);
        var createdGoal1 = Assert.IsType<Goal>(createdWithIcon.Value);
        Assert.Equal("🛟", createdGoal1.Icon);

        var createdWithoutIcon = Assert.IsType<CreatedAtActionResult>(resWithoutIcon);
        var createdGoal2 = Assert.IsType<Goal>(createdWithoutIcon.Value);
        Assert.Null(createdGoal2.Icon);
    }

    [Fact]
    public async Task Update_PartialIconPayload_PreservesExistingGoalFields()
    {
        // Arrange
        var existingGoal = new Goal
        {
            Id = "62a3f587102e921da1253d32",
            Name = "House Down Payment",
            TargetAmount = 100000,
            TargetDate = new DateTime(2025, 1, 8, 5, 0, 0, DateTimeKind.Utc),
            Balance = 73501.82,
            Created = new DateTime(2022, 6, 11, 1, 53, 10, 857, DateTimeKind.Utc),
            UserId = "62a29c15f4605c4c9fa7f306"
        };
        var goals = new List<Goal> { existingGoal };
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, existingGoal);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        using var payloadDoc = JsonDocument.Parse("{\"icon\": \"🤺\"}");

        // Act
        var updateResult = await controller.Update(existingGoal.Id!, payloadDoc.RootElement);
        var fetched = await controller.Get(existingGoal.Id!);

        // Assert
        Assert.IsType<NoContentResult>(updateResult);
        Assert.NotNull(fetched.Value);
        Assert.Equal("🤺", fetched.Value!.Icon);
        Assert.Equal("House Down Payment", fetched.Value.Name);
        Assert.Equal((UInt64)100000, fetched.Value.TargetAmount);
        Assert.Equal(73501.82, fetched.Value.Balance);
        Assert.Equal("62a29c15f4605c4c9fa7f306", fetched.Value.UserId);
    }

    [Fact]
    public async Task Update_NonExistentGoal_ReturnsNotFound()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        using var payloadDoc = JsonDocument.Parse("{\"icon\": \"🤺\"}");

        // Act
        var result = await controller.Update("000000000000000000000000", payloadDoc.RootElement);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}