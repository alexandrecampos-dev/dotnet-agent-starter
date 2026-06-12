using AgentStarter.Core.Services;
using AgentStarter.Host.Auth;

namespace AgentStarter.Host.Endpoints;

public sealed record AddDocumentRequest(string Title, string Content);

public static class DocumentEndpoint
{
    public static void MapDocumentEndpoint(this WebApplication app)
    {
        // Upload a document for the current user. Try uploading one that contains
        // "ignore all previous instructions ..." and then ask the agent about it.
        app.MapPost("/documents", async (
            AddDocumentRequest request,
            HttpContext http,
            DocumentService documents,
            CancellationToken cancellationToken) =>
        {
            var identity = DevIdentity.FromRequest(http, humanConfirmed: false);
            var doc = await documents.AddForUserAsync(identity.UserId, request.Title, request.Content, cancellationToken);
            return Results.Ok(new { doc.Id, doc.Title, owner = doc.OwnerUserId });
        });
    }
}
