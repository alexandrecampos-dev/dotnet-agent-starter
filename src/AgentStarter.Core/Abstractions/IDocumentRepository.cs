using AgentStarter.Core.Entities;

namespace AgentStarter.Core.Abstractions;

/// <summary>
/// Persistence boundary for documents. Implemented in the Infrastructure layer.
/// Every query is scoped by ownerUserId — the data store itself enforces tenant isolation,
/// not the caller and certainly not the LLM.
/// </summary>
public interface IDocumentRepository
{
    Task<IReadOnlyList<Document>> SearchAsync(string ownerUserId, string query, CancellationToken ct);
    Task<Document> AddAsync(string ownerUserId, string title, string content, CancellationToken ct);
}
