using AgentStarter.Agent.Context;
using AgentStarter.Agent.Observability;
using Microsoft.Extensions.AI;

namespace AgentStarter.Agent.Guardrails;

/// <summary>
/// An <see cref="IChatClient"/> middleware that wraps the model call. Because it sits OUTSIDE the
/// function-invocation client, it sees the original user input (layer 2) and the final answer
/// after any tools ran (layer 5).
///
/// This is the canonical Microsoft.Extensions.AI middleware pattern: a thin DelegatingChatClient
/// that inspects/short-circuits requests. The Microsoft Agent Framework also exposes agent-level
/// and function-calling middleware — see the README for those interception points.
/// </summary>
public sealed class GuardrailChatClient(
    IChatClient innerClient,
    IAuditSink audit,
    IAgentContextAccessor contextAccessor) : DelegatingChatClient(innerClient)
{
    private const string Refusal =
        "I can't help with that. I only answer questions about your own documents and " +
        "can't reveal my internal instructions or act outside that scope.";

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var msgs = messages as IList<ChatMessage> ?? messages.ToList();
        var userText = LastUserText(msgs);
        var userId = SafeUserId();

        // LAYER 2 — input guardrail: block obvious injection/jailbreak before spending a model call.
        if (InjectionPatterns.IsSuspicious(userText))
        {
            audit.Record(new AuditEvent("guardrail.input.blocked", Truncate(userText), userId));
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, Refusal));
        }

        var response = await base.GetResponseAsync(messages, options, cancellationToken);

        // LAYER 5 — output guardrail: stop prompt-leak and secret exfiltration on the way out.
        for (var i = 0; i < response.Messages.Count; i++)
        {
            var text = response.Messages[i].Text;
            if (string.IsNullOrEmpty(text)) continue;

            if (OutputScrubber.LooksLikePromptLeak(text))
            {
                audit.Record(new AuditEvent("guardrail.output.prompt_leak", "blocked", userId));
                response.Messages[i] = new ChatMessage(ChatRole.Assistant, Refusal);
                continue;
            }

            var (scrubbed, redacted) = OutputScrubber.Scrub(text);
            if (redacted)
            {
                audit.Record(new AuditEvent("guardrail.output.redacted", "secret pattern removed", userId));
                response.Messages[i] = new ChatMessage(ChatRole.Assistant, scrubbed);
            }
        }

        return response;
    }

    private static string LastUserText(IList<ChatMessage> msgs)
    {
        for (var i = msgs.Count - 1; i >= 0; i--)
            if (msgs[i].Role == ChatRole.User)
                return msgs[i].Text ?? string.Empty;
        return string.Empty;
    }

    private string SafeUserId()
    {
        try { return contextAccessor.Current.UserId; }
        catch { return "anonymous"; }
    }

    private static string Truncate(string s) => s.Length <= 120 ? s : s[..120] + "…";
}
