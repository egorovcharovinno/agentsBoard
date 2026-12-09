using System.Text.Json;
using AgentsBoard.Api.Api.Cards;
using AgentsBoard.Api.Application.Cards;
using AgentsBoard.Api.Infrastructure;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = DatabasePath.AnchorToContentRoot(
    builder.Configuration.GetConnectionString("Board")
        ?? throw new InvalidOperationException("Connection string 'Board' is not configured."),
    builder.Environment.ContentRootPath,
    out var databaseFile);

// Validation error keys follow the camelCase JSON field names of the contract.
ValidatorOptions.Global.PropertyNameResolver = (_, member, _) =>
    member is null ? null : JsonNamingPolicy.CamelCase.ConvertName(member.Name);

builder.Services.AddProblemDetails();
builder.Services.AddDbContext<BoardDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ICardRepository, CardRepository>();
builder.Services.AddScoped<ListCardsHandler>();
builder.Services.AddScoped<GetCardHandler>();
builder.Services.AddScoped<CreateCardHandler>();
builder.Services.AddScoped<UpdateCardHandler>();
builder.Services.AddScoped<ChangeCardStatusHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateCardRequestValidator>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<BoardDbContext>().Database.MigrateAsync();
}

app.Logger.LogInformation("Board database file: {DatabaseFile}", databaseFile);

app.MapCardEndpoints();

await app.RunAsync();
