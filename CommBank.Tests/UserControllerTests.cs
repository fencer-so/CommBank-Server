using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CommBank.Tests;

public class UserControllerTests
{
    private readonly FakeCollections collections;

    public UserControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async Task GetAll()
    {
        var users = collections.GetUsers();
        string userId = users[0].Id!;

        IUsersService service =
            new FakeUsersService(users, users[0]);

        UserController controller = new(service);

        var httpContext = new DefaultHttpContext();

        httpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId)
                },
                "TestAuthentication"));

        controller.ControllerContext.HttpContext = httpContext;

        var result = await controller.Get();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedUser =
            Assert.IsAssignableFrom<UserResponse>(okResult.Value);

        Assert.Equal(users[0].Id, returnedUser.Id);
        Assert.Equal(users[0].Name, returnedUser.Name);
    }

    [Fact]
    public async Task Get()
    {
        var users = collections.GetUsers();
        string userId = users[0].Id!;

        IUsersService service =
            new FakeUsersService(users, users[0]);

        UserController controller = new(service);

        var httpContext = new DefaultHttpContext();

        httpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId)
                },
                "TestAuthentication"));

        controller.ControllerContext.HttpContext = httpContext;

        var result = await controller.Get(userId);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedUser =
            Assert.IsAssignableFrom<UserResponse>(okResult.Value);

        Assert.Equal(users[0].Id, returnedUser.Id);
        Assert.Equal(users[0].Name, returnedUser.Name);
        Assert.NotEqual(users[1].Id, returnedUser.Id);
    }
}