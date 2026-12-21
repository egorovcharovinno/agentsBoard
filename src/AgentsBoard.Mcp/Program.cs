using AgentsBoard.Mcp.Board;
using AgentsBoard.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Protocol;

if (!BoardApiAddress.TryParse(Environment.GetEnvironmentVariable(BoardApiAddress.EnvironmentVariable), out var boardAddress))
{
    await Console.Error.WriteLineAsync(
        $"{BoardApiAddress.EnvironmentVariable} must be an absolute http or https URL without credentials, query or fragment.");
    return 1;
}

var builder = Host.CreateApplicationBuilder(args);

// stdout carries the MCP protocol, so every log line goes to stderr.
builder.Logging.ClearProviders();
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);
builder.Logging.AddFilter("ModelContextProtocol", LogLevel.Warning);

builder.Services.AddHttpClient<BoardApiClient>(client =>
{
    client.BaseAddress = boardAddress;
    client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services
    .AddMcpServer(options => options.ServerInfo = new Implementation
    {
        Name = "agentsboard",
        Version = typeof(CardTools).Assembly.GetName().Version?.ToString(3) ?? "0.0.0",
    })
    .WithStdioServerTransport()
    .WithTools<CardTools>();

await builder.Build().RunAsync();
return 0;
