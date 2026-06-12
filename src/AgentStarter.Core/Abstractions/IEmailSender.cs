namespace AgentStarter.Core.Abstractions;

/// <summary>
/// Outbound, external-effect operation. Sending an email is irreversible and leaves the system,
/// so the agent may only trigger it behind an explicit human confirmation (HITL).
/// </summary>
public interface IEmailSender
{
    Task SendAsync(string toAddress, string subject, string body, CancellationToken ct);
}
