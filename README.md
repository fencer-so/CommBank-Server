# CommBank Server

Backend API server for the Forage CommBank Backend Engineering simulation, built with **ASP.NET Core 6.0 (`net6.0`)** and **MongoDB**.

## Overview

This service exposes REST endpoints for managing banking `Accounts`, `Goals`, `Tags`, `Transactions`, `Users`, and authentication (`Auth`).  
For the simulation task, the `Goal` model was extended with an optional `Icon` property (`public string? Icon { get; set; }`) serialized as `"icon"` in JSON.

## Prerequisites

- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- A MongoDB Atlas M0 (free-tier) cluster (or compatible MongoDB instance)

## MongoDB Atlas Setup

1. Register or sign in at [MongoDB Atlas](https://www.mongodb.com/cloud/atlas/register).
2. Create a free **M0 (Shared)** cluster on **AWS** in a recommended region.
3. Under **Database Access**, create a database user with **Password** authentication and `readWrite` permissions on the `CommBank` database.
4. Under **Network Access**, add your current IP address (avoid leaving `0.0.0.0/0` unrestricted).
5. Under **Database Deployments → Connect → Drivers → C# / .NET (2.13 or later)**, copy the `mongodb+srv://` connection string.

## Environment Variable & Secret Configuration

The server resolves the MongoDB connection string in the following order:

1. `COMMBANK_CONNECTION_STRING` (environment variable or `.env`)
2. `MONGODB_URI` (environment variable or `.env`)
3. `ConnectionStrings:CommBank` (via `ConnectionStrings__CommBank`, `CommBank-Server/Secrets.local.json`, `dotnet user-secrets`, or `CommBank-Server/Secrets.json`)

The database name defaults to `CommBank` (override via `COMMBANK_DATABASE_NAME` or `MongoDb:DatabaseName`).

Recommended local setup (never commit real credentials):

```powershell
copy .env.example .env
# Edit .env and set COMMBANK_CONNECTION_STRING to your Atlas connection string
```

Alternatively, create `CommBank-Server/Secrets.local.json` (also gitignored):

```json
{
  "ConnectionStrings": {
    "CommBank": "mongodb+srv://<username>:<password>@<cluster-url>/?retryWrites=true&w=majority"
  }
}
```

At startup, `DatabaseConfiguration.VerifyConnectionAsync` validates that a real connection string is present (rejecting placeholders like `{CONNECTION_STRING}`) and pings the database before accepting traffic.

## Database Seeding

Official seed files from `fencer-so/commbank-program/data` are stored in `CommBank-Server/Data/`:

- `Users.json` (`Users` collection)
- `Accounts.json` (`Accounts` collection)
- `Tags.json` (`Tags` collection)
- `Goals.json` (`Goals` collection)
- `Transactions.json` (`Transactions` collection)

Run the built-in idempotent seeder (upserts by `_id`, safe to re-run without creating duplicates):

```powershell
dotnet run --project CommBank-Server -- --seed
```

## Starting the Server

```powershell
dotnet run --project CommBank-Server
```

By default (`CommBank-Server/Properties/launchSettings.json`), the server listens on:

- `http://localhost:5203`
- `http://localhost:11366`

Swagger UI is enabled in `Development` mode at `http://localhost:5203/swagger`.

## Verification Endpoint

Target endpoint from the simulation instructions:

- `GET http://localhost:5203/api/Goal/62a3f587102e921da1253d32`
- `PUT http://localhost:5203/api/Goal/62a3f587102e921da1253d32`

Importable Postman requests are available in `postman/CommBank-Goal.postman_collection.json`, with before/after request and expected JSON response examples in `evidence/before/README.md` and `evidence/after/README.md`.

> Note: `GoalController.Update` (`PUT /api/Goal/{id}`) uses `ReplaceOneAsync` to replace the entire `Goal` document, so include existing `Goal` properties alongside `"icon"` when updating via `PUT` to preserve all other fields.

## Optional `Goal.Icon` Property

`CommBank-Server/Models/Goal.cs` includes:

```csharp
public string? Icon { get; set; }
```

- **Optional / Backward-compatible:** Existing MongoDB `Goals` documents without an `Icon` field deserialize cleanly with `Icon = null`.
- **JSON Serialization:** ASP.NET Core's default camelCase `System.Text.Json` naming policy serializes `Icon` as `"icon"`.

## Running Automated Tests

```powershell
dotnet build Server.sln
dotnet test Server.sln
```
