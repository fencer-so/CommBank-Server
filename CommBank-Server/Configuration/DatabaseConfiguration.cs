using MongoDB.Bson;
using MongoDB.Driver;

namespace CommBank.Configuration;

public static class DatabaseConfiguration
{
    private const string DefaultDatabaseName = "CommBank";
    private const string PlaceholderConnectionString = "{CONNECTION_STRING}";

    public static void LoadDotEnvIfPresent(string contentRootPath)
    {
        var candidatePaths = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), ".env"),
            Path.Combine(contentRootPath, ".env"),
            Path.GetFullPath(Path.Combine(contentRootPath, "..", ".env"))
        };

        foreach (var path in candidatePaths.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!File.Exists(path))
            {
                continue;
            }

            foreach (var rawLine in File.ReadAllLines(path))
            {
                var line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                {
                    continue;
                }

                if (line.StartsWith("export ", StringComparison.OrdinalIgnoreCase))
                {
                    line = line[7..].Trim();
                }

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex <= 0)
                {
                    continue;
                }

                var key = line[..separatorIndex].Trim();
                var value = line[(separatorIndex + 1)..].Trim();

                if (value.Length >= 2 &&
                    ((value.StartsWith('"') && value.EndsWith('"')) ||
                     (value.StartsWith('\'') && value.EndsWith('\''))))
                {
                    value = value[1..^1];
                }

                if (!string.IsNullOrEmpty(key) && Environment.GetEnvironmentVariable(key) is null)
                {
                    Environment.SetEnvironmentVariable(key, value);
                }
            }

            break;
        }
    }

    public static string ResolveConnectionString(IConfiguration configuration)
    {
        var candidates = new[]
        {
            configuration["COMMBANK_CONNECTION_STRING"],
            configuration["MONGODB_URI"],
            configuration.GetConnectionString("CommBank")
        };

        var connectionString = candidates.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c))?.Trim();

        if (string.IsNullOrWhiteSpace(connectionString) ||
            connectionString.Contains(PlaceholderConnectionString, StringComparison.OrdinalIgnoreCase) ||
            connectionString.Contains("<password>", StringComparison.OrdinalIgnoreCase) ||
            connectionString.Contains("<username>", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "MongoDB connection string is not configured. Set COMMBANK_CONNECTION_STRING in .env / environment variables, " +
                "or configure ConnectionStrings:CommBank in Secrets.local.json or dotnet user-secrets.");
        }

        if (!connectionString.StartsWith("mongodb://", StringComparison.OrdinalIgnoreCase) &&
            !connectionString.StartsWith("mongodb+srv://", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "MongoDB connection string must start with 'mongodb://' or 'mongodb+srv://'.");
        }

        return connectionString;
    }

    public static string ResolveDatabaseName(IConfiguration configuration)
    {
        var configured = configuration["COMMBANK_DATABASE_NAME"]
            ?? configuration["MongoDb:DatabaseName"];

        return string.IsNullOrWhiteSpace(configured) ? DefaultDatabaseName : configured.Trim();
    }

    public static async Task VerifyConnectionAsync(IMongoDatabase database, TimeSpan? timeout = null)
    {
        using var cts = new CancellationTokenSource(timeout ?? TimeSpan.FromSeconds(10));
        try
        {
            await database.RunCommandAsync<BsonDocument>(
                new BsonDocument("ping", 1),
                cancellationToken: cts.Token);
        }
        catch (Exception ex) when (ex is MongoException or TimeoutException or OperationCanceledException)
        {
            throw new InvalidOperationException(
                $"Unable to connect to MongoDB database '{database.DatabaseNamespace.DatabaseName}'. " +
                "Verify your Atlas cluster status, database user credentials, and Network Access IP allowlist.",
                ex);
        }
    }
}
