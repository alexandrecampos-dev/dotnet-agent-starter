namespace AgentStarter.Agent.Context;

/// <summary>
/// The authenticated identity the agent runs as, for a single request.
///
/// SECURITY LAYER 1 — Identity. These values come from the request's verified credential
/// (a JWT in production; a dev header in this sample). They are NEVER taken from an argument
/// produced by the model. Tools read identity from here, not from their parameters.
/// </summary>
public sealed class AgentContext
{
    public string UserId { get; init; } = "";
    public string UserEmail { get; init; } = "";
    public string TenantId { get; init; } = "";

    /// <summary>
    /// HITL flag. External-effect tools (e.g. sending email) only proceed when the human
    /// has explicitly confirmed this turn. Set by the host from the request, never by the model.
    /// </summary>
    public bool HumanConfirmed { get; init; }
}

/// <summary>Scoped accessor so tools can read the current request's identity via DI.</summary>
public interface IAgentContextAccessor
{
    AgentContext Current { get; }
    void Set(AgentContext context);
}

public sealed class AgentContextAccessor : IAgentContextAccessor
{
    private AgentContext? _current;

    public AgentContext Current =>
        _current ?? throw new InvalidOperationException("AgentContext was not set for this request.");

    public void Set(AgentContext context) => _current = context;
}
