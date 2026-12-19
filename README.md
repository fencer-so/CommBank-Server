# CommBank Server (.NET 6 Web API)

An ASP.NET Core 6 REST API backend for managing users, bank accounts, transactions, tags, and financial savings goals backed by MongoDB Atlas.

## Requirements

- [.NET 6.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)
- A free [MongoDB Atlas](https://www.mongodb.com/cloud/atlas/register) cluster (or local MongoDB instance) with a database named `CommBank`

## Project Structure

```text
CommBank-Server/
├── CommBank-Server/
│   ├── Controllers/      # REST API endpoints (Account, Auth, Goal, Tag, Transaction, User)
│   ├── Models/           # MongoDB BSON models (including Goal with optional Icon)
│   ├── Services/         # MongoDB collection data access services
│   ├── Properties/       # Local launchSettings (http://localhost:5203 & 11366)
│   ├── Program.cs        # DI setup, Swagger, CORS, and configuration loading
│   ├── CommBank.csproj   # .NET 6 Web API project configuration
│   └── Secrets.json      # Tracked placeholder template (never commit real secrets here)
├── CommBank.Tests/       # xUnit controller tests using Fake service implementations
├── Server.sln            # Visual Studio / dotnet CLI solution file
└── .gitignore
```

## Setup & MongoDB Configuration (No Credentials Committed)

The tracked `CommBank-Server/Secrets.json` file contains only a placeholder connection string. `Program.cs` loads configuration in the following override order:

1. `Secrets.json` (optional placeholder baseline)
2. **.NET User Secrets** (`UserSecretsId` configured in `CommBank.csproj`)
3. **Environment Variables** (`ConnectionStrings__CommBank`)

Configure your MongoDB Atlas connection string safely outside Git using **either** option:

### Option 1: .NET User Secrets (Recommended for Local Development)
```bash
dotnet user-secrets set "ConnectionStrings:CommBank" "<YOUR_MONGODB_ATLAS_URI>" --project CommBank-Server/CommBank.csproj
```

### Option 2: Environment Variable
```powershell
$env:ConnectionStrings__CommBank = "<YOUR_MONGODB_ATLAS_URI>"
```

## Running the Backend

1. Restore dependencies and build the solution:
   ```bash
   dotnet restore Server.sln
   dotnet build Server.sln
   ```
2. Start the API server:
   ```bash
   dotnet run --project CommBank-Server/CommBank.csproj --urls "http://localhost:5203"
   ```
3. Explore Swagger UI in Development mode at `http://localhost:5203/swagger` or test endpoints such as `GET http://localhost:5203/api/Goal`.

## Running Tests

Run the xUnit test suite:
```bash
dotnet test Server.sln
```

## Implementation Summary (`Goal.Icon` Enhancement)

- **Goal Model (`CommBank-Server/Models/Goal.cs`):** Added an optional, nullable `public string? Icon { get; set; }` property. Existing documents in MongoDB without an `Icon` field continue to deserialize cleanly with `Icon = null`.
- **Safe Partial & Full Updates (`CommBank-Server/Controllers/GoalController.cs`):** Updated `PUT /api/Goal/{id}` (`Update`) to inspect the incoming JSON object keys and apply only provided properties onto the existing `Goal` document. This ensures partial payloads such as `{"icon": "🤺"}` update `Icon` without overwriting `Name`, `TargetAmount`, `TargetDate`, `Balance`, `Created`, or `UserId` with default values, while preserving full `Goal` replacement behavior.
- **Configuration Safety (`CommBank-Server/Program.cs` & `.gitignore`):** Added `AddUserSecrets<Program>(optional: true)` and `AddEnvironmentVariables()` after `Secrets.json` (`optional: true`) so local credentials never need to be stored in tracked files.
- **Automated Tests (`CommBank.Tests/GoalControllerTests.cs` & `FakeGoalsService.cs`):** Added unit tests covering `GetForUser`, creating goals with and without `Icon`, partial `Icon` updates preserving existing fields, and `404 NotFound` handling.
