using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol;
using ShouldIDeployMCP.Tools;

var builder = Host.CreateEmptyApplicationBuilder(settings: null);

builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

Console.Error.WriteLine("🚀 Should I Deploy MCP Server Starting...");
Console.Error.WriteLine("📡 Ready to provide deployment advice!");
Console.Error.WriteLine("⚡ Tool available:");
Console.Error.WriteLine("   • GetDeploymentAdvice - Get funny advice from shouldideploy.today");

await app.RunAsync();
