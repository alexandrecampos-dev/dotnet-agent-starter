using AgentStarter.Agent.Context;
using AgentStarter.Agent.Llm;
using AgentStarter.Agent.Observability;
using AgentStarter.Agent.Tools;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgentStarter.Agent;

public static class DependencyInjection
{
    public static IServiceCollection AddAgent(this IServiceCollection services, IConfiguration configuration)
    {
        // Bind the "Llm" section manually (no Configuration.Binder dependency needed).
        var llm = new LlmOptions
        {
            Provider = configuration["Llm:Provider"] ?? "stub",
            Model = configuration["Llm:Model"] ?? "",
            BaseUrl = configuration["Llm:BaseUrl"] ?? "",
            ApiKey = configuration["Llm:ApiKey"] ?? "",
        };
        services.AddSingleton(llm);

        // The model client is vendor-neutral and stateless -> singleton.
        services.AddSingleton<IChatClient>(_ => ChatClientProvider.CreateInnerClient(llm));

        // Per-request scope: identity, audit trail, tools, and the agent factory.
        services.AddScoped<IAgentContextAccessor, AgentContextAccessor>();
        services.AddScoped<IAuditSink, InMemoryAuditSink>();
        services.AddScoped<SearchDocumentsTool>();
        services.AddScoped<SendSummaryTool>();
        services.AddScoped<DocAgentFactory>();

        return services;
    }
}
