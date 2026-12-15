using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace CommBank.Data;

public static class DatabaseSeeder
{
    private static readonly (string FileName, string CollectionName)[] SeedFiles =
    {
        ("Users.json", "Users"),
        ("Accounts.json", "Accounts"),
        ("Tags.json", "Tags"),
        ("Goals.json", "Goals"),
        ("Transactions.json", "Transactions")
    };

    public static async Task SeedAsync(IMongoDatabase database, string contentRootPath, TextWriter? output = null)
    {
        output ??= Console.Out;
        var dataDirectory = ResolveDataDirectory(contentRootPath);

        foreach (var (fileName, collectionName) in SeedFiles)
        {
            var filePath = Path.Combine(dataDirectory, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed file not found: {filePath}", filePath);
            }

            var json = await File.ReadAllTextAsync(filePath);
            var bsonArray = BsonSerializer.Deserialize<BsonArray>(json);
            var collection = database.GetCollection<BsonDocument>(collectionName);

            long upserted = 0;
            long modified = 0;
            long matched = 0;

            foreach (var item in bsonArray)
            {
                var doc = item.AsBsonDocument;
                if (!doc.Contains("_id"))
                {
                    throw new InvalidDataException($"Document in {fileName} is missing required '_id' field.");
                }

                var filter = Builders<BsonDocument>.Filter.Eq("_id", doc["_id"]);
                var result = await collection.ReplaceOneAsync(
                    filter,
                    doc,
                    new ReplaceOptions { IsUpsert = true });

                if (result.UpsertedId is not null)
                {
                    upserted++;
                }
                else
                {
                    matched += result.MatchedCount;
                    modified += result.ModifiedCount;
                }
            }

            await output.WriteLineAsync(
                $"Seeded {collectionName}: {bsonArray.Count} documents (inserted: {upserted}, matched: {matched}, modified: {modified}).");
        }
    }

    private static string ResolveDataDirectory(string contentRootPath)
    {
        var candidate = Path.Combine(contentRootPath, "Data");
        if (Directory.Exists(candidate))
        {
            return candidate;
        }

        var fallback = Path.Combine(AppContext.BaseDirectory, "Data");
        if (Directory.Exists(fallback))
        {
            return fallback;
        }

        throw new DirectoryNotFoundException($"Could not locate seed Data directory under '{contentRootPath}'.");
    }
}
