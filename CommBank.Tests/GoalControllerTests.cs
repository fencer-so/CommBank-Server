
using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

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

        string userId = users[0].Id!;

        foreach (var goal in goals)
        {
            goal.UserId = userId;
        }

        IGoalsService goalsService =
            new FakeGoalsService(goals, goals[0]);

        GoalController controller = new(goalsService);

        var httpContext = new DefaultHttpContext();
        httpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId)
                },
                "TestAuthentication"));

        controller.ControllerContext.HttpContext = httpContext;

        // Act
        var result = await controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedGoals =
            Assert.IsAssignableFrom<List<Goal>>(okResult.Value);

        Assert.Equal(goals.Count, returnedGoals.Count);
    }

    [Fact]
    public async Task Get()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();

        string userId = users[0].Id!;
        goals[0].UserId = userId;

        IGoalsService goalsService =
            new FakeGoalsService(goals, goals[0]);

        GoalController controller = new(goalsService);

        var httpContext = new DefaultHttpContext();
        httpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId)
                },
                "TestAuthentication"));

        controller.ControllerContext.HttpContext = httpContext;

        // Act
        var result = await controller.Get(goals[0].Id!);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(goals[0], okResult.Value);
    }

    [Fact]
    public async Task GetForUser()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();

        string userId = users[0].Id!;

        goals[0].UserId = userId;
        goals[1].UserId = users[1].Id!;
        goals[2].UserId = userId;

        IGoalsService goalsService =
            new FakeGoalsService(goals, goals[0]);

        GoalController controller = new(goalsService);

        var httpContext = new DefaultHttpContext();
        httpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId)
                },
                "TestAuthentication"));

        controller.ControllerContext.HttpContext = httpContext;

        // Act
        var result = await controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedGoals =
            Assert.IsAssignableFrom<List<Goal>>(okResult.Value);

        Assert.Equal(2, returnedGoals.Count);

        foreach (var goal in returnedGoals)
        {
            Assert.Equal(userId, goal.UserId);
        }
    }
}
