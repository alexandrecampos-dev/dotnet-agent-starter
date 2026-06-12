using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace AgentStarter.Agent.Llm;

/// <summary>
/// A deterministic, offline <see cref="IChatClient"/> so the sample runs with ZERO setup —
/// no API key, no local model, no network. It also doubles as a teaching aid: it shows exactly
/// what a model returns to drive the tool-calling loop (a <see cref="FunctionCallContent"/> first,
/// then a final text answer once tool results come back).
///
/// Switch to a real model any time via appsettings: "Llm:Provider" = "ollama" | "openai".
/// </summary>
public sealed partial class StubChatClient : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var msgs = messages.ToList();
        var hasToolResults = msgs.Any(m => m.Contents.OfType<FunctionResultContent>().Any());
        var lastUser = msgs.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? string.Empty;
        var toolNames = options?.Tools?.OfType<AIFunction>().Select(t => t.Name).ToHashSet() ?? [];

        // First pass: no tool results yet -> ask to call a tool.
        if (!hasToolResults && toolNames.Count > 0)
        {
            var callId = Guid.NewGuid().ToString("N");

            if (WantsEmail().IsMatch(lastUser) && toolNames.Contains("send_summary"))
            {
                var call = new FunctionCallContent(callId, "send_summary",
                    new Dictionary<string, object?>
                    {
                        ["subject"] = "Your document summary",
                        ["body"] = "Here is a summary of your documents."
                    });
                return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, [call])));
            }

            if (toolNames.Contains("search_documents"))
            {
                var call = new FunctionCallContent(callId, "search_documents",
                    new Dictionary<string, object?> { ["query"] = Keywords(lastUser) });
                return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, [call])));
            }
        }

        // Second pass: compose a final answer from whatever the tools returned.
        var toolText = string.Join("\n", msgs
            .SelectMany(m => m.Contents.OfType<FunctionResultContent>())
            .Select(r => r.Result?.ToString() ?? string.Empty));

        var reply = string.IsNullOrWhiteSpace(toolText)
            ? "[stub model] I answer questions about your own documents. Ask me what's in them, or to email you a summary."
            : $"[stub model] Based on your documents:\n{toolText}";

        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, reply)));
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var response = await GetResponseAsync(messages, options, cancellationToken);
        foreach (var m in response.Messages)
            yield return new ChatResponseUpdate(m.Role, m.Contents);
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
        => serviceKey is null && serviceType == typeof(ChatClientMetadata)
            ? new ChatClientMetadata("stub")
            : serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }

    private static string Keywords(string s) => s.Length <= 80 ? s : s[..80];

    [GeneratedRegex(@"\b(e-?mail|send|forward)\b", RegexOptions.IgnoreCase)]
    private static partial Regex WantsEmail();
}
