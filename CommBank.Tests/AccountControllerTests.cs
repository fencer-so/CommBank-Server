
using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CommBank.Tests;

public class AccountControllerTests
{
    private readonly FakeCollections collections;

    public AccountControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async Task GetAll()
    {
        var accounts = collections.GetAccounts();
        var users = collections.GetUsers();

        string userId = users[0].Id!;
        users[0].AccountIds = accounts.Select(a => a.Id!).ToList();

        IAccountsService accountsService =
            new FakeAccountsService(accounts, accounts[0]);

        IUsersService usersService =
            new FakeUsersService(users, users[0]);

        AccountController controller =
            new(accountsService, usersService);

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
        var returnedAccounts =
            Assert.IsAssignableFrom<List<Account>>(okResult.Value);

        Assert.Equal(accounts.Count, returnedAccounts.Count);
    }

    [Fact]
    public async Task Get()
    {
        var accounts = collections.GetAccounts();
        var users = collections.GetUsers();

        string userId = users[0].Id!;
        users[0].AccountIds = new List<string> { accounts[0].Id! };

        IAccountsService accountsService =
            new FakeAccountsService(accounts, accounts[0]);

        IUsersService usersService =
            new FakeUsersService(users, users[0]);

        AccountController controller =
            new(accountsService, usersService);

        var httpContext = new DefaultHttpContext();
        httpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId)
                },
                "TestAuthentication"));

        controller.ControllerContext.HttpContext = httpContext;

        var result = await controller.Get(accounts[0].Id!);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(accounts[0], okResult.Value);
    }
}
