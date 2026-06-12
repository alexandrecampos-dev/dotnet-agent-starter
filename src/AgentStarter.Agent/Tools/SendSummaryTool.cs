using System.ComponentModel;
using AgentStarter.Agent.Context;
using AgentStarter.Agent.Observability;
using AgentStarter.Core.Abstractions;

namespace AgentStarter.Agent.Tools;

/// <summary>
/// External-effect tool: email a summary to the current user.
///
/// SECURITY LAYER 4 + HITL — sending email leaves the system and is irreversible, so it is
/// NEVER executed autonomously in one step. The tool refuses unless the human explicitly
/// confirmed this turn (<see cref="AgentContext.HumanConfirmed"/>). The recipient is the
/// authenticated user, never an address chosen by the model.
/// </summary>
public sealed class SendSummaryTool(
    IEmailSender email,
    IAgentContextAccessor contextAccessor,
    IAuditSink audit)
{
    [Description("Email a summary to the current user. Requires explicit prior user confirmation.")]
    public async Task<string> SendAsync(
        [Description("The email subject line.")] string subject,
        [Description("The email body text.")] string body,
        CancellationToken cancellationToken = default)
    {
        var ctx = contextAccessor.Current;

        if (!ctx.HumanConfirmed)
        {
            audit.Record(new AuditEvent("tool.hitl.required", "send_summary blocked pending confirmation", ctx.UserId));
            return "CONFIRMATION_REQUIRED: Ask the user to confirm before sending this email. Do not retry until confirmed.";
        }

        audit.Record(new AuditEvent("tool.call", $"send_summary subject='{subject}'", ctx.UserId));
        await email.SendAsync(ctx.UserEmail, subject, body, cancellationToken);
        return $"Email sent to {ctx.UserEmail}.";
    }
}
