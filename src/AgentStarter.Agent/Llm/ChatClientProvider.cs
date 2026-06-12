using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;

namespace AgentStarter.Agent.Llm;

/// <summary>Bound from the "Llm" configuration section.</summary>
public sealed class LlmOptions
{
    public string Provider { get; set; } = "stub";   // stub | ollama | openai
    public string Model { get; set; } = "";
    public string BaseUrl { get; set; } = "";
    public string ApiKey { get; set; } = "";
}

/// <summary>
/// SECURITY/ARCHITECTURE — the rest of the app depends only on <see cref="IChatClient"/>.
/// Swapping providers (or pointing at a cheaper/faster model) is configuration, not a rewrite.
/// </summary>
public static class ChatClientProvider
{
    public static IChatClient CreateInnerClient(LlmOptions o)
    {
        switch (o.Provider.Trim().ToLowerInvariant())
        {
            case "ollama":
            {
                var url = string.IsNullOrWhiteSpace(o.BaseUrl) ? "http://localhost:11434" : o.BaseUrl;
                var model = string.IsNullOrWhiteSpace(o.Model) ? "llama3.2" : o.Model;
                return new OllamaApiClient(new Uri(url), model);
            }

            case "openai":
            {
                if (string.IsNullOrWhiteSpace(o.ApiKey))
                    throw new InvalidOperationException("Llm:ApiKey is required when Llm:Provider = openai.");
                var model = string.IsNullOrWhiteSpace(o.Model) ? "gpt-4o-mini" : o.Model;
                return new OpenAIClient(o.ApiKey).GetChatClient(model).AsIChatClient();
            }

            default:
                return new StubChatClient();
        }
    }
}
