using AgentStarter.Core.Abstractions;
using AgentStarter.Core.Services;
using AgentStarter.Infrastructure.Email;
using AgentStarter.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace AgentStarter.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the Core services and their Infrastructure implementations.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Singleton because the in-memory store holds the seed data for the app lifetime.
        services.AddSingleton<IDocumentRepository, InMemoryDocumentRepository>();
        services.AddSingleton<IEmailSender, ConsoleEmailSender>();

        services.AddScoped<DocumentService>();
        return services;
    }
}
