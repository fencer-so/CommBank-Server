using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CommBank.Tests;

public class TransactionControllerTests
{
    private readonly FakeCollections collections;

    public TransactionControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async Task GetAll()
    {
        var transactions = collections.GetTransactions();
        var users = collections.GetUsers();

        string userId = users[0].Id!;

        foreach (var transaction in transactions)
        {
            transaction.UserId = userId;
        }

        ITransactionsService transactionsService =
            new FakeTransactionsService(transactions, transactions[0]);

        IGoalsService goalsService =
            new FakeGoalsService(collections.GetGoals(), collections.GetGoals()[0]);

        IAccountsService accountsService =
            new FakeAccountsService(collections.GetAccounts(), collections.GetAccounts()[0]);

        IUsersService usersService =
            new FakeUsersService(users, users[0]);

        TransactionController controller =
            new(transactionsService, goalsService, accountsService, usersService);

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
        var returnedTransactions =
            Assert.IsAssignableFrom<List<Transaction>>(okResult.Value);

        Assert.Equal(transactions.Count, returnedTransactions.Count);
    }

    [Fact]
    public async Task Get()
    {
        var transactions = collections.GetTransactions();
        var users = collections.GetUsers();

        string userId = users[0].Id!;
        transactions[0].UserId = userId;

        ITransactionsService transactionsService =
            new FakeTransactionsService(transactions, transactions[0]);

        IGoalsService goalsService =
            new FakeGoalsService(collections.GetGoals(), collections.GetGoals()[0]);

        IAccountsService accountsService =
            new FakeAccountsService(collections.GetAccounts(), collections.GetAccounts()[0]);

        IUsersService usersService =
            new FakeUsersService(users, users[0]);

        TransactionController controller =
            new(transactionsService, goalsService, accountsService, usersService);

        var httpContext = new DefaultHttpContext();

        httpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId)
                },
                "TestAuthentication"));

        controller.ControllerContext.HttpContext = httpContext;

        var result = await controller.Get(transactions[0].Id!);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        Assert.Equal(transactions[0], okResult.Value);
    }
}