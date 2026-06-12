using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace AgentStarter.Agent.Observability;

/// <summary>One audited event in the agent's lifecycle (a tool call, a blocked prompt, etc.).</summary>
public sealed record AuditEvent(string Kind, string Detail, string UserId);

/// <summary>
/// SECURITY LAYER 6 — Audit. Every tool call and every guardrail decision is recorded.
/// In production this would flow to OpenTelemetry + durable storage; here we keep an
/// in-memory ring so the /chat response can show you exactly what happened.
/// </summary>
public interface IAuditSink
{
    void Record(AuditEvent e);
    IReadOnlyList<AuditEvent> Drain();
}

public sealed class InMemoryAuditSink(ILogger<InMemoryAuditSink> logger) : IAuditSink
{
    private readonly ConcurrentQueue<AuditEvent> _events = new();

    public void Record(AuditEvent e)
    {
        logger.LogInformation("AUDIT {Kind} user={User} :: {Detail}", e.Kind, e.UserId, e.Detail);
        _events.Enqueue(e);
    }

    public IReadOnlyList<AuditEvent> Drain()
    {
        var list = new List<AuditEvent>();
        while (_events.TryDequeue(out var e)) list.Add(e);
        return list;
    }
}
