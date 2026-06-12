using AgentStarter.Agent;
using AgentStarter.Host.Endpoints;
using AgentStarter.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Composition root: wire the layers. Order is just registration; resolution is by DI.
builder.Services.AddInfrastructure();                 // Core services + in-memory store + fake email
builder.Services.AddAgent(builder.Configuration);     // model client, guardrails, tools, agent factory

var app = builder.Build();

app.MapGet("/", () => Results.Text(
    """
    dotnet-agent-starter is running.

      POST /chat        { "message": "what's in my documents?", "confirm": false }
      POST /documents   { "title": "...", "content": "..." }

    Optional headers: X-Demo-User (default: alice), X-Demo-Tenant (default: acme)
    """, "text/plain"));

app.MapChatEndpoint();
app.MapDocumentEndpoint();

app.Run();

// Exposed so the test/eval projects can spin up the host with WebApplicationFactory if desired.
public partial class Program;
