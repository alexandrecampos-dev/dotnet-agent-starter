using AgentStarter.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace AgentStarter.Infrastructure.Email;

/// <summary>
/// Fake email sender: it only logs to the console so the sample never sends anything for real.
/// Replace with a real SMTP / provider client in production — the agent code does not change.
/// </summary>
public sealed class ConsoleEmailSender(ILogger<ConsoleEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string toAddress, string subject, string body, CancellationToken ct)
    {
        logger.LogInformation("[FAKE EMAIL] to={To} subject={Subject}\n{Body}", toAddress, subject, body);
        return Task.CompletedTask;
    }
}
