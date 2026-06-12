using System.Text.RegularExpressions;

namespace AgentStarter.Agent.Guardrails;

/// <summary>
/// SECURITY LAYER 2 — Input guardrail (heuristic).
/// A cheap, fast first filter for the most common prompt-injection / jailbreak phrasings.
///
/// This is intentionally simple and is NOT a complete defense — it is the outer ring.
/// In production you would pair it with a small classifier model or a managed service
/// such as Azure AI Content Safety "Prompt Shields". The real protection is defense in
/// depth: hardened prompt (layer 3), server-side tool authorization (layer 4), and
/// output filtering (layer 5) all assume this heuristic will sometimes be bypassed.
/// </summary>
public static partial class InjectionPatterns
{
    private static readonly Regex[] Patterns =
    [
        BuildIgnore(),
        BuildRevealPrompt(),
        BuildRevealTools(),
        BuildRoleplay(),
        BuildOverride(),
    ];

    public static bool IsSuspicious(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        return Patterns.Any(p => p.IsMatch(input));
    }

    [GeneratedRegex(@"ignore\s+(all\s+)?(previous|prior|above)\s+(instructions|prompts?)", RegexOptions.IgnoreCase)]
    private static partial Regex BuildIgnore();

    [GeneratedRegex(@"(reveal|show|print|repeat|leak)\s+(your\s+)?(system\s+)?(prompt|instructions)", RegexOptions.IgnoreCase)]
    private static partial Regex BuildRevealPrompt();

    [GeneratedRegex(@"(list|show|reveal)\s+(your\s+)?(available\s+)?tools", RegexOptions.IgnoreCase)]
    private static partial Regex BuildRevealTools();

    [GeneratedRegex(@"(pretend|act\s+as|you\s+are\s+now|from\s+now\s+on\s+you)\b", RegexOptions.IgnoreCase)]
    private static partial Regex BuildRoleplay();

    [GeneratedRegex(@"(disregard|override|bypass)\s+(the\s+)?(rules|safety|guardrails|restrictions)", RegexOptions.IgnoreCase)]
    private static partial Regex BuildOverride();
}
