using CommBank.Models;
using CommBank.Services;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Configuration.SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("Secrets.json");

var mongoClient = new MongoClient(builder.Configuration.GetConnectionString("Commbank"));

var mongoDatabase = mongoClient.GetDatabase("Commbank");

var collections = await mongoDatabase.ListCollectionNames().ToListAsync();
var goalCount = await mongoDatabase
    .GetCollection<Goal>("goals")
    .CountDocumentsAsync(FilterDefinition<Goal>.Empty);
var testGoals = await mongoDatabase
    .GetCollection<Goal>("goals")
    .Find(_ => true)
    .ToListAsync();
var testGoal = await mongoDatabase
    .GetCollection<Goal>("goals")
    .Find(x => x.Id == "62a3f587102e921da1253d32")
    .FirstOrDefaultAsync();

Console.WriteLine("Goal found by ID: " + (testGoal != null));
Console.WriteLine("Goals successfully mapped: " + testGoals.Count);

Console.WriteLine("Number of goals found: " + goalCount);
Console.WriteLine("Collections found: " + string.Join(", ", collections));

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

app.UseCors(builder => builder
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

