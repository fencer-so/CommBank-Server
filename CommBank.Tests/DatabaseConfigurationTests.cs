using CommBank.Configuration;
using CommBank.Models;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;

namespace CommBank.Tests;

public class DatabaseConfigurationTests
{
    [Fact]
    public void ResolveConnectionString_UsesCommBankConnectionString_WhenValid()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:CommBank"] = "mongodb+srv://user:secret@cluster0.example.mongodb.net/?retryWrites=true&w=majority"
            })
            .Build();

        var resolved = DatabaseConfiguration.ResolveConnectionString(config);

        Assert.Equal("mongodb+srv://user:secret@cluster0.example.mongodb.net/?retryWrites=true&w=majority", resolved);
    }

    [Fact]
    public void ResolveConnectionString_PrefersEnvStyleKeyOverSecretsFallback()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["COMMBANK_CONNECTION_STRING"] = "mongodb+srv://envuser:envpass@cluster0.example.mongodb.net/",
                ["ConnectionStrings:CommBank"] = "mongodb+srv://jsonuser:jsonpass@cluster0.example.mongodb.net/"
            })
            .Build();

        var resolved = DatabaseConfiguration.ResolveConnectionString(config);

        Assert.Equal("mongodb+srv://envuser:envpass@cluster0.example.mongodb.net/", resolved);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("{CONNECTION_STRING}")]
    [InlineData("mongodb+srv://user:<password>@cluster0.example.mongodb.net/")]
    [InlineData("https://example.com/not-mongo")]
    public void ResolveConnectionString_ThrowsForMissingOrInvalidValues(string? value)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:CommBank"] = value
            })
            .Build();

        Assert.Throws<InvalidOperationException>(() => DatabaseConfiguration.ResolveConnectionString(config));
    }

    [Fact]
    public void ResolveDatabaseName_DefaultsToCommBank()
    {
        var config = new ConfigurationBuilder().Build();
        Assert.Equal("CommBank", DatabaseConfiguration.ResolveDatabaseName(config));
    }

    [Fact]
    public void OfficialSeedGoalsJson_DeserializesCleanlyIntoGoalModel()
    {
        var dataPath = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..", "CommBank-Server", "Data", "Goals.json"));

        Assert.True(File.Exists(dataPath), $"Expected official seed file at {dataPath}");

        var json = File.ReadAllText(dataPath);
        var bsonArray = BsonSerializer.Deserialize<BsonArray>(json);

        Assert.Equal(4, bsonArray.Count);

        var goals = bsonArray.Select(item => BsonSerializer.Deserialize<Goal>(item.AsBsonDocument)).ToList();
        var targetGoal = goals.Single(g => g.Id == "62a3f587102e921da1253d32");

        Assert.Equal("House Down Payment", targetGoal.Name);
        Assert.Equal((ulong)100000, targetGoal.TargetAmount);
        Assert.Equal(73501.82, targetGoal.Balance);
        Assert.Null(targetGoal.Icon);
    }

    [Theory]
    [InlineData("Users.json", 1)]
    [InlineData("Accounts.json", 1)]
    [InlineData("Tags.json", 5)]
    [InlineData("Goals.json", 4)]
    [InlineData("Transactions.json", 14)]
    public void OfficialSeedFiles_ParseCleanlyAsBsonArrays(string fileName, int expectedCount)
    {
        var dataPath = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..", "CommBank-Server", "Data", fileName));

        Assert.True(File.Exists(dataPath), $"Expected official seed file at {dataPath}");

        var json = File.ReadAllText(dataPath);
        var bsonArray = BsonSerializer.Deserialize<BsonArray>(json);

        Assert.Equal(expectedCount, bsonArray.Count);
        Assert.All(bsonArray, item => Assert.True(item.AsBsonDocument.Contains("_id")));
    }
}
