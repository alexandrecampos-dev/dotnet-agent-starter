using AgentStarter.Agent;
using AgentStarter.Agent.Context;
using AgentStarter.Agent.Observability;
using AgentStarter.Host.Auth;

namespace AgentStarter.Host.Endpoints;

public sealed record ChatRequest(string Message, bool Confirm = false);

public static class ChatEndpoint
{
    public static void MapChatEndpoint(this WebApplication app)
    {
        app.MapPost("/chat", async (
            ChatRequest request,
            HttpContext http,
            IAgentContextAccessor contextAccessor,
            DocAgentFactory factory,
            IAuditSink audit,
            CancellationToken cancellationToken) =>
        {
            // Set identity for this request BEFORE building the agent (layer 1).
            contextAccessor.Set(DevIdentity.FromRequest(http, request.Confirm));

            var agent = factory.Create();
            var response = await agent.RunAsync(request.Message ?? string.Empty);

            // Return the reply plus the audit trail so you can SEE the guardrails working.
            return Results.Ok(new
            {
                reply = response.Text,
                audit = audit.Drain()
            });
        });
    }
}
