using AgentStarter.Core.Abstractions;
using AgentStarter.Core.Entities;

namespace AgentStarter.Core.Services;

/// <summary>
/// The real business logic for documents. Notice it knows nothing about agents, tools, or LLMs.
/// The same service can be called by an agent tool, an MCP tool, or a plain REST controller —
/// write the rule once, expose it many ways.
/// </summary>
public sealed class DocumentService(IDocumentRepository repository)
{
    public Task<IReadOnlyList<Document>> SearchForUserAsync(string userId, string query, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("A user context is required.", nameof(userId));

        query = (query ?? string.Empty).Trim();
        return repository.SearchAsync(userId, query, ct);
    }

    public Task<Document> AddForUserAsync(string userId, string title, string content, CancellationToken ct)
        => repository.AddAsync(userId, title, content, ct);
}
