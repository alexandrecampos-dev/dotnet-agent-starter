using AgentStarter.Agent.Context;

namespace AgentStarter.Host.Auth;

/// <summary>
/// SECURITY LAYER 1 — Identity, demo edition.
///
/// To keep the sample runnable with zero setup, identity is read from request headers
/// (X-Demo-User / X-Demo-Tenant), defaulting to "alice"/"acme".
///
/// IN PRODUCTION: replace this with a validated credential. Add JWT bearer auth
/// (builder.Services.AddAuthentication().AddJwtBearer(...)) and build the AgentContext
/// from the verified claims. The critical invariant is unchanged: identity comes from a
/// trusted source on the server, NEVER from anything the model produced.
/// </summary>
public static class DevIdentity
{
    public static AgentContext FromRequest(HttpContext http, bool humanConfirmed)
    {
        var userId = Header(http, "X-Demo-User", "alice");
        var tenant = Header(http, "X-Demo-Tenant", "acme");

        return new AgentContext
        {
            UserId = userId,
            UserEmail = $"{userId}@example.com",
            TenantId = tenant,
            HumanConfirmed = humanConfirmed
        };
    }

    private static string Header(HttpContext http, string key, string fallback)
        => http.Request.Headers.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value.ToString()
            : fallback;
}
