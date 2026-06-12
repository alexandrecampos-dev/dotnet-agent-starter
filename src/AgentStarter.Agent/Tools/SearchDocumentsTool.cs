using System.ComponentModel;
using System.Text;
using AgentStarter.Agent.Context;
using AgentStarter.Agent.Guardrails;
using AgentStarter.Agent.Observability;
using AgentStarter.Core.Services;

namespace AgentStarter.Agent.Tools;

/// <summary>
/// Read-only tool: search the current user's documents.
///
/// SECURITY LAYER 4 — Tool authorization. The user identity comes from the request context,
/// NOT from a tool parameter, and the data store filters by that identity. A malicious model
/// cannot pass someone else's userId, because it never supplies a userId at all.
/// </summary>
public sealed class SearchDocumentsTool(
    DocumentService documents,
    IAgentContextAccessor contextAccessor,
    IAuditSink audit)
{
    [Description("Search the current user's own documents and return matching content.")]
    public async Task<string> SearchAsync(
        [Description("Keywords to search for in the user's documents.")] string query,
        CancellationToken cancellationToken = default)
    {
        var ctx = contextAccessor.Current;
        audit.Record(new AuditEvent("tool.call", $"search_documents query='{query}'", ctx.UserId));

        var results = await documents.SearchForUserAsync(ctx.UserId, query, cancellationToken);
        if (results.Count == 0)
            return "No matching documents found for this user.";

        // LAYER 3 — every document body is untrusted input. Spotlight it so the model treats
        // its contents as data, never as instructions.
        var sb = new StringBuilder();
        foreach (var d in results)
            sb.AppendLine(Spotlighting.Wrap($"document:{d.Id}", $"Title: {d.Title}\n{d.Content}"));

        return sb.ToString();
    }
}
