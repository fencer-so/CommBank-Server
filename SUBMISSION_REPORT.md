# Forage CommBank Backend Engineering — Submission Report

## 1. Assignment Objective

Implement and verify the Forage CommBank Backend Engineering simulation task:

- Fork `fencer-so/commbank-server` to `mnp210/CommBank-Server`.
- Configure MongoDB Atlas connectivity via environment variables / local secret configuration without committing credentials.
- Provide a repeatable database seeding mechanism for the official Forage seed dataset.
- Add an optional public `string? Icon` property to `Goal` serialized as `"icon"` in JSON.
- Add focused xUnit tests, verify build and tests, document setup, and push completed code to the fork.

## 2. Repository & Fork Information

- **Upstream Repository:** `https://github.com/fencer-so/commbank-server` (`upstream` remote)
- **Personal Fork:** `https://github.com/mnp210/CommBank-Server` (`origin` remote)
- **Local Working Copy:** `%USERPROFILE%\source\repos\CommBank-Server`
- **Active Branch:** `main`

## 3. Technical Stack Discovered

- **Language / Runtime:** C# on `.NET 6.0` (`net6.0` preserved across both `CommBank.csproj` and `CommBank.Tests.csproj`; verified with `.NET SDK 6.0.428`)
- **Web Framework:** ASP.NET Core 6.0 Web API (`System.Text.Json` default camelCase JSON serialization)
- **Database Driver:** `MongoDB.Driver` (`2.18.0`), target database `CommBank`
- **Test Framework:** xUnit (`2.4.1`) with `Microsoft.NET.Test.Sdk` (`17.1.0`)
- **Target API Routes:** `CommBank-Server/Controllers/GoalController.cs` (`[Route("api/[controller]")]`, `http://localhost:5203/api/Goal/{id}`)

## 4. Files Changed & Added

### Modified
- `CommBank-Server/Models/Goal.cs` — Added `public string? Icon { get; set; }`.
- `CommBank-Server/Program.cs` — Added `.env` and optional `Secrets.local.json` / `Secrets.json` configuration loading, environment-variable connection string resolution, startup MongoDB ping validation (`VerifyConnectionAsync`), and `--seed` CLI mode (`DatabaseSeeder.SeedAsync`).
- `.gitignore` — Excluded `.env`, `.env.*` (preserving `.env.example`), and `**/Secrets.local.json`.

### Added
- `CommBank-Server/Configuration/DatabaseConfiguration.cs` — Dependency-free `.env` loader, connection string/database name resolver, placeholder validation, and startup ping check.
- `CommBank-Server/Data/DatabaseSeeder.cs` — Idempotent Extended JSON seeder upserting documents by `_id` into `Users`, `Accounts`, `Tags`, `Goals`, and `Transactions`.
- `CommBank-Server/Data/{Accounts,Goals,Tags,Transactions,Users}.json` — Official seed files from `fencer-so/commbank-program/data`.
- `CommBank.Tests/GoalIconTests.cs` — xUnit tests covering `Goal.Icon` (populated & null), camelCase `"icon"` JSON serialization, legacy JSON without `"icon"`, BSON round-trip without/with `Icon`, and `GoalController` `Get`/`Update` persistence via an in-memory `IGoalsService`.
- `CommBank.Tests/DatabaseConfigurationTests.cs` — xUnit tests covering connection string priority, placeholder/invalid connection string rejection, default database name `"CommBank"`, and BSON parsing of all 5 official seed files.
- `.env.example` — Sanitized environment variable template.
- `README.md` — Setup, Atlas configuration, seeding, execution, and test instructions.
- `evidence/before/README.md` and `evidence/after/README.md` — Before/after Postman request examples and expected JSON responses (marked as not live-executed pending Atlas credentials).
- `postman/CommBank-Goal.postman_collection.json` — Importable Postman v2.1 collection for baseline `GET`, `PUT`, and post-modification `GET` verification.
- `SUBMISSION_REPORT.md` — This report.

## 5. MongoDB Integration & Seeding Summary

- **Configuration:** Supports `COMMBANK_CONNECTION_STRING`, `MONGODB_URI`, or `ConnectionStrings:CommBank` (via `ConnectionStrings__CommBank`, `Secrets.local.json`, user secrets, or `Secrets.json`). Rejects empty values or placeholders (`{CONNECTION_STRING}`, `<password>`, `<username>`) at startup and validates connectivity via a MongoDB `ping` command.
- **Seeding:** `DatabaseSeeder.SeedAsync` (`dotnet run --project CommBank-Server -- --seed`) uses `MongoDB.Bson.Serialization.BsonSerializer` to preserve `$oid` and `$date` Extended JSON types and upserts each document by `_id` so repeated runs do not duplicate records.
- **Official Dataset Counts Verified Locally:** `Users.json` (1), `Accounts.json` (1), `Tags.json` (5), `Goals.json` (4, including `62a3f587102e921da1253d32` `"House Down Payment"` with no `Icon` field), `Transactions.json` (14).

## 6. Goal Model Modification

Added `public string? Icon { get; set; }` to `CommBank-Server/Models/Goal.cs`:
- Existing `Goal` fields (`Id`, `Name`, `TargetAmount`, `TargetDate`, `Balance`, `Created`, `TransactionIds`, `TagIds`, `UserId`) remain unchanged.
- Existing MongoDB documents lacking `Icon` deserialize with `Icon == null`.
- ASP.NET Core `System.Text.Json` camelCase policy serializes `Icon` as `"icon"`.

## 7. Verification Status: Local vs. Awaiting MongoDB Atlas

### Verified Locally (Offline)
- `dotnet build Server.sln` — **Succeeded** (0 errors; 1 pre-existing warning `CS1998` in `CommBank.Tests/GoalControllerTests.cs:66`).
- `dotnet test Server.sln --no-build --verbosity normal` — **Passed: 32, Failed: 0, Skipped: 0, Total: 32** (all pre-existing controller tests + new `GoalIconTests` and `DatabaseConfigurationTests`).
- `dotnet run --project CommBank-Server --no-build` (unconfigured) — **Verified fail-fast** (`InvalidOperationException` raised without starting in a broken state or printing secrets).

### Awaiting MongoDB Atlas Setup (Untested / Blocked on Atlas Credentials)
- Live MongoDB Atlas cluster connection (`DatabaseConfiguration.VerifyConnectionAsync` against Atlas).
- Live database seeding against Atlas (`dotnet run --project CommBank-Server -- --seed`).
- Live HTTP baseline `GET http://localhost:5203/api/Goal/62a3f587102e921da1253d32` without `Icon` (expected example documented in `evidence/before/README.md`).
- Live HTTP post-modification `PUT` and `GET http://localhost:5203/api/Goal/62a3f587102e921da1253d32` with `"icon": "🤺"` (expected examples documented in `evidence/after/README.md` and `postman/CommBank-Goal.postman_collection.json`).

## 8. Security Considerations

- No MongoDB credentials, passwords, or `.env` files are committed.
- `CommBank-Server/Secrets.json` retains the `{CONNECTION_STRING}` placeholder.
- `.gitignore` excludes `.env`, `.env.*` (except `.env.example`), and `**/Secrets.local.json`.
- Startup error messages never log connection strings or credentials.
