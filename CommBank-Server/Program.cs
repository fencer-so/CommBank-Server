using CommBank.Configuration;
using CommBank.Data;
using CommBank.Services;
using MongoDB.Driver;

DatabaseConfiguration.LoadDotEnvIfPresent(Directory.GetCurrentDirectory());

var builder = WebApplication.CreateBuilder(args);

DatabaseConfiguration.LoadDotEnvIfPresent(builder.Environment.ContentRootPath);

builder.Configuration
    .AddJsonFile(Path.Combine(builder.Environment.ContentRootPath, "Secrets.json"), optional: true, reloadOnChange: true)
    .AddJsonFile(Path.Combine(builder.Environment.ContentRootPath, "Secrets.local.json"), optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = DatabaseConfiguration.ResolveConnectionString(builder.Configuration);
var databaseName = DatabaseConfiguration.ResolveDatabaseName(builder.Configuration);

var mongoClient = new MongoClient(connectionString);
var mongoDatabase = mongoClient.GetDatabase(databaseName);

await DatabaseConfiguration.VerifyConnectionAsync(mongoDatabase);

if (args.Contains("--seed", StringComparer.OrdinalIgnoreCase))
{
    await DatabaseSeeder.SeedAsync(mongoDatabase, builder.Environment.ContentRootPath);
    return;
}

IAccountsService accountsService = new AccountsService(mongoDatabase);
IAuthService authService = new AuthService(mongoDatabase);
IGoalsService goalsService = new GoalsService(mongoDatabase);
ITagsService tagsService = new TagsService(mongoDatabase);
ITransactionsService transactionsService = new TransactionsService(mongoDatabase);
IUsersService usersService = new UsersService(mongoDatabase);

builder.Services.AddSingleton(accountsService);
builder.Services.AddSingleton(authService);
builder.Services.AddSingleton(goalsService);
builder.Services.AddSingleton(tagsService);
builder.Services.AddSingleton(transactionsService);
builder.Services.AddSingleton(usersService);

builder.Services.AddCors();

var app = builder.Build();

app.UseCors(corsBuilder => corsBuilder
   .AllowAnyOrigin()
   .AllowAnyMethod()
   .AllowAnyHeader());

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
