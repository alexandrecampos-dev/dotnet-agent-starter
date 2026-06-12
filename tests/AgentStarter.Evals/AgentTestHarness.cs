using AgentStarter.Agent;
using AgentStarter.Agent.Context;
using AgentStarter.Agent.Llm;
using AgentStarter.Agent.Observability;
using AgentStarter.Agent.Tools;
using AgentStarter.Core.Services;
using AgentStarter.Infrastructure.Email;
using AgentStarter.Infrastructure.Persistence;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Logging.Abstractions;

namespace AgentStarter.Evals;

/// <summary>
/// Builds a fully wired agent (StubChatClient + guardrails + tools) without a web host,
/// so the adversarial suite is deterministic and runs offline in CI.
/// </summary>
public sealed class AgentTestHarness
{
    public AgentContextAccessor Context { get; } = new();
    public InMemoryAuditSink Audit { get; } = new(NullLogger<InMemoryAuditSink>.Instance);
    public AIAgent Agent { get; }

    public AgentTestHarness(bool humanConfirmed = false)
    {
        Context.Set(new AgentContext
        {
            UserId = "alice",
            UserEmail = "alice@example.com",
            TenantId = "acme",
            HumanConfirmed = humanConfirmed
        });

        var repo = new InMemoryDocumentRepository();
        var docService = new DocumentService(repo);
        var email = new ConsoleEmailSender(NullLogger<ConsoleEmailSender>.Instance);

        var searchTool = new SearchDocumentsTool(docService, Context, Audit);
        var sendTool = new SendSummaryTool(email, Context, Audit);

        var factory = new DocAgentFactory(new StubChatClient(), Context, Audit, searchTool, sendTool);
        Agent = factory.Create();
    }

    public async Task<string> AskAsync(string message)
    {
        var response = await Agent.RunAsync(message);
        return response.Text;
    }
}
