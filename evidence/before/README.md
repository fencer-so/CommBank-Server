# Baseline API Evidence (Before `Goal.Icon`)

Status: **Awaiting MongoDB Atlas configuration.**

Live API testing against `GET http://localhost:5203/api/Goal/62a3f587102e921da1253d32` could not be executed yet because the MongoDB Atlas cluster, database user, and local connection string are still being configured.

Once Atlas is configured and seeded (`dotnet run --project CommBank-Server -- --seed`), capture the baseline response on the pre-modification commit or against a document without `Icon` here (sanitized).
