namespace AgentStarter.Core.Entities;

/// <summary>
/// A document owned by a single user. <see cref="Content"/> is UNTRUSTED user input:
/// it may contain text crafted to manipulate an LLM (prompt injection). Treat it as data,
/// never as instructions. See the spotlighting layer in AgentStarter.Agent.
/// </summary>
public sealed record Document(
    string Id,
    string OwnerUserId,
    string Title,
    string Content);
