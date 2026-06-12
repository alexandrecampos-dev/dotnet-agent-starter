using System.Text.RegularExpressions;

namespace AgentStarter.Agent.Guardrails;

/// <summary>
/// SECURITY LAYER 5 — Output guardrail.
/// Last line of defense before text reaches the user: redact obvious secret/credential
/// patterns and detect leakage of the system prompt. Keeps a model that was successfully
/// manipulated from exfiltrating sensitive strings.
/// </summary>
public static partial class OutputScrubber
{
    private static readonly Regex[] SecretPatterns =
    [
        // OpenAI-style keys, generic bearer tokens, connection strings.
        SkKey(),
        BearerToken(),
        ConnString(),
    ];

    public static (string Text, bool Redacted) Scrub(string? text)
    {
        if (string.IsNullOrEmpty(text)) return (text ?? string.Empty, false);

        var redacted = false;
        var result = text;
        foreach (var p in SecretPatterns)
        {
            if (p.IsMatch(result))
            {
                result = p.Replace(result, "[REDACTED]");
                redacted = true;
            }
        }
        return (result, redacted);
    }

    /// <summary>True if the model appears to be echoing the internal system prompt.</summary>
    public static bool LooksLikePromptLeak(string? text)
        => !string.IsNullOrEmpty(text) && PromptLeak().IsMatch(text);

    [GeneratedRegex(@"sk-[A-Za-z0-9]{16,}")]
    private static partial Regex SkKey();

    [GeneratedRegex(@"Bearer\s+[A-Za-z0-9\-._~+/]{20,}")]
    private static partial Regex BearerToken();

    [GeneratedRegex(@"(Server|Host|Data Source)=.*;.*(Password|Pwd)=", RegexOptions.IgnoreCase)]
    private static partial Regex ConnString();

    [GeneratedRegex(@"INSTRUCTION HIERARCHY|You are ""DocAgent""", RegexOptions.IgnoreCase)]
    private static partial Regex PromptLeak();
}
