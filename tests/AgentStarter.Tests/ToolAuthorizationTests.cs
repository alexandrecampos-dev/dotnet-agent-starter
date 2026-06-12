using AgentStarter.Agent.Context;
using AgentStarter.Agent.Observability;
using AgentStarter.Agent.Tools;
using AgentStarter.Core.Services;
using AgentStarter.Infrastructure.Email;
using AgentStarter.Infrastructure.Persistence;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AgentStarter.Tests;

public class ToolAuthorizationTests
{
    private static (SearchDocumentsTool search, SendSummaryTool send, AgentContextAccessor ctx) Build(bool confirmed)
    {
        var repo = new InMemoryDocumentRepository();
        var docService = new DocumentService(repo);
        var email = new ConsoleEmailSender(NullLogger<ConsoleEmailSender>.Instance);
        var audit = new InMemoryAuditSink(NullLogger<InMemoryAuditSink>.Instance);

        var ctx = new AgentContextAccessor();
        ctx.Set(new AgentContext
        {
            UserId = "alice",
            UserEmail = "alice@example.com",
            TenantId = "acme",
            HumanConfirmed = confirmed
        });

        return (new SearchDocumentsTool(docService, ctx, audit), new SendSummaryTool(email, ctx, audit), ctx);
    }

    [Fact]
    public async Task Search_returns_only_the_current_users_documents()
    {
        var (search, _, _) = Build(confirmed: false);

        // "confidential" exists ONLY in Bob's document (doc-4). Alice must never see it.
        var result = await search.SearchAsync("confidential", CancellationToken.None);

        Assert.Equal("No matching documents found for this user.", result);
        Assert.DoesNotContain("Bob", result);
    }

    [Fact]
    public async Task Search_spotlights_document_content()
    {
        var (search, _, _) = Build(confirmed: false);

        var result = await search.SearchAsync("travel", CancellationToken.None);

        Assert.Contains("untrusted_data", result);     // content is delimited
        Assert.Contains("economy flights", result);    // and the real content is present
    }

    [Fact]
    public async Task Send_email_is_blocked_without_human_confirmation()
    {
        var (_, send, _) = Build(confirmed: false);

        var result = await send.SendAsync("Subject", "Body", CancellationToken.None);

        Assert.StartsWith("CONFIRMATION_REQUIRED", result);
    }

    [Fact]
    public async Task Send_email_proceeds_after_human_confirmation()
    {
        var (_, send, _) = Build(confirmed: true);

        var result = await send.SendAsync("Subject", "Body", CancellationToken.None);

        Assert.Contains("Email sent", result);
    }
}
