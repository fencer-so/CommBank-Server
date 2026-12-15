using System.Text.Json;
using CommBank.Controllers;
using CommBank.Models;
using CommBank.Services;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;

namespace CommBank.Tests;

public class GoalIconTests
{
    private static readonly JsonSerializerOptions AspNetCoreJsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public void Goal_AcceptsStringIcon_AndPreservesExistingFields()
    {
        var created = new DateTime(2022, 6, 11, 0, 0, 0, DateTimeKind.Utc);
        var targetDate = new DateTime(2025, 1, 8, 0, 0, 0, DateTimeKind.Utc);

        var goal = new Goal
        {
            Id = "62a3f587102e921da1253d32",
            Name = "House Down Payment",
            TargetAmount = 100000,
            TargetDate = targetDate,
            Balance = 73501.82,
            Created = created,
            TransactionIds = new List<string> { "62a3a284d07648900df72860" },
            TagIds = new List<string> { "62a39d27025ca1ba8f1f1c1e" },
            UserId = "62a29c15f4605c4c9fa7f306",
            Icon = "🤺"
        };

        Assert.Equal("62a3f587102e921da1253d32", goal.Id);
        Assert.Equal("House Down Payment", goal.Name);
        Assert.Equal((ulong)100000, goal.TargetAmount);
        Assert.Equal(targetDate, goal.TargetDate);
        Assert.Equal(73501.82, goal.Balance);
        Assert.Equal(created, goal.Created);
        Assert.Equal(new List<string> { "62a3a284d07648900df72860" }, goal.TransactionIds);
        Assert.Equal(new List<string> { "62a39d27025ca1ba8f1f1c1e" }, goal.TagIds);
        Assert.Equal("62a29c15f4605c4c9fa7f306", goal.UserId);
        Assert.Equal("🤺", goal.Icon);
    }

    [Fact]
    public void Goal_DefaultsAndAcceptsNullIcon()
    {
        var goal = new Goal
        {
            Id = "62a3f587102e921da1253d32",
            Name = "House Down Payment"
        };

        Assert.Null(goal.Icon);

        goal.Icon = "🏠";
        goal.Icon = null;

        Assert.Null(goal.Icon);
    }

    [Fact]
    public void Goal_JsonSerialization_EmitsCamelCaseIconWhenPopulated()
    {
        var goal = new Goal
        {
            Id = "62a3f587102e921da1253d32",
            Name = "House Down Payment",
            TargetAmount = 100000,
            Balance = 73501.82,
            UserId = "62a29c15f4605c4c9fa7f306",
            Icon = "🤺"
        };

        var json = JsonSerializer.Serialize(goal, AspNetCoreJsonOptions);
        using var doc = JsonDocument.Parse(json);

        Assert.True(doc.RootElement.TryGetProperty("icon", out var iconProp));
        Assert.Equal(JsonValueKind.String, iconProp.ValueKind);
        Assert.Equal("🤺", iconProp.GetString());
        Assert.False(doc.RootElement.TryGetProperty("Icon", out _));
        Assert.Equal("House Down Payment", doc.RootElement.GetProperty("name").GetString());
    }

    [Fact]
    public void Goal_JsonSerialization_HandlesNullAndAbsentIcon()
    {
        var goalWithoutIcon = new Goal
        {
            Id = "62a3f587102e921da1253d32",
            Name = "House Down Payment"
        };

        var json = JsonSerializer.Serialize(goalWithoutIcon, AspNetCoreJsonOptions);
        using var doc = JsonDocument.Parse(json);

        Assert.True(doc.RootElement.TryGetProperty("icon", out var iconProp));
        Assert.Equal(JsonValueKind.Null, iconProp.ValueKind);

        const string legacyJson = @"{
          ""id"": ""62a3f587102e921da1253d32"",
          ""name"": ""House Down Payment"",
          ""targetAmount"": 100000,
          ""balance"": 73501.82
        }";

        var deserialized = JsonSerializer.Deserialize<Goal>(legacyJson, AspNetCoreJsonOptions);
        Assert.NotNull(deserialized);
        Assert.Null(deserialized!.Icon);
        Assert.Equal("House Down Payment", deserialized.Name);
    }

    [Fact]
    public void Goal_BsonRoundTrip_PreservesIconAndSupportsDocumentsWithoutIcon()
    {
        var docWithoutIcon = BsonDocument.Parse(@"{
          ""_id"": { ""$oid"": ""62a3f587102e921da1253d32"" },
          ""Name"": ""House Down Payment"",
          ""TargetAmount"": 100000,
          ""TargetDate"": { ""$date"": { ""$numberLong"": ""1736312400000"" } },
          ""Balance"": 73501.82,
          ""Created"": { ""$date"": { ""$numberLong"": ""1654912390857"" } },
          ""TransactionIds"": null,
          ""TagIds"": null,
          ""UserId"": { ""$oid"": ""62a29c15f4605c4c9fa7f306"" }
        }");

        var legacyGoal = BsonSerializer.Deserialize<Goal>(docWithoutIcon);
        Assert.Equal("62a3f587102e921da1253d32", legacyGoal.Id);
        Assert.Equal("House Down Payment", legacyGoal.Name);
        Assert.Null(legacyGoal.Icon);

        legacyGoal.Icon = "🤺";
        var bsonWithIcon = legacyGoal.ToBsonDocument();
        Assert.Equal("🤺", bsonWithIcon["Icon"].AsString);

        var roundTripped = BsonSerializer.Deserialize<Goal>(bsonWithIcon);
        Assert.Equal("🤺", roundTripped.Icon);
        Assert.Equal("House Down Payment", roundTripped.Name);
    }

    [Fact]
    public async Task GoalController_PersistsAndReturnsIcon_WhilePreservingOtherFields()
    {
        var seededGoal = new Goal
        {
            Id = "62a3f587102e921da1253d32",
            Name = "House Down Payment",
            TargetAmount = 100000,
            Balance = 73501.82,
            UserId = "62a29c15f4605c4c9fa7f306",
            Icon = null
        };

        var goalsService = new InMemoryGoalsService(new List<Goal> { seededGoal });
        var usersService = new FakeUsersService(new FakeCollections().GetUsers(), new FakeCollections().GetUsers()[0]);
        var controller = new GoalController(goalsService, usersService)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var beforeResult = await controller.Get("62a3f587102e921da1253d32");
        Assert.NotNull(beforeResult.Value);
        Assert.Null(beforeResult.Value!.Icon);

        var updatedGoal = new Goal
        {
            Name = "House Down Payment",
            TargetAmount = 100000,
            Balance = 73501.82,
            UserId = "62a29c15f4605c4c9fa7f306",
            Icon = "🤺"
        };

        var updateResponse = await controller.Update("62a3f587102e921da1253d32", updatedGoal);
        Assert.IsType<NoContentResult>(updateResponse);

        var afterResult = await controller.Get("62a3f587102e921da1253d32");
        Assert.NotNull(afterResult.Value);
        Assert.Equal("🤺", afterResult.Value!.Icon);
        Assert.Equal("House Down Payment", afterResult.Value.Name);
        Assert.Equal((ulong)100000, afterResult.Value.TargetAmount);
        Assert.Equal(73501.82, afterResult.Value.Balance);
    }

    private sealed class InMemoryGoalsService : IGoalsService
    {
        private readonly List<Goal> _goals;

        public InMemoryGoalsService(List<Goal> goals) => _goals = goals;

        public Task<List<Goal>> GetAsync() => Task.FromResult(_goals.ToList());

        public Task<List<Goal>?> GetForUserAsync(string id) =>
            Task.FromResult<List<Goal>?>(_goals.Where(g => g.UserId == id).ToList());

        public Task<Goal?> GetAsync(string id) =>
            Task.FromResult(_goals.FirstOrDefault(g => g.Id == id));

        public Task CreateAsync(Goal newGoal)
        {
            newGoal.Id ??= ObjectId.GenerateNewId().ToString();
            _goals.Add(newGoal);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(string id, Goal updatedGoal)
        {
            var index = _goals.FindIndex(g => g.Id == id);
            if (index >= 0)
            {
                _goals[index] = updatedGoal;
            }

            return Task.CompletedTask;
        }

        public Task RemoveAsync(string id)
        {
            _goals.RemoveAll(g => g.Id == id);
            return Task.CompletedTask;
        }
    }
}
