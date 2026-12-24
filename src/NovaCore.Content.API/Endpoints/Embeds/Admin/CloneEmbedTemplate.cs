using NovaCore.Content.Application.Features.Embeds.Commands.CloneEmbedTemplate;

namespace NovaCore.Content.API.Endpoints.Embeds.Admin;

public sealed record CloneEmbedTemplateRequest(
    string Code,
    string Name);

public sealed class CloneEmbedTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Clone Embed Template API",
        "",
        "## User story",
        "As a content manager, I copy a template to try another look without losing the first.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- Route values: `id`. The copy keeps the module and settings, gets the new code and name, and is never the default.",
        "- A code that is already used returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/embed-templates/{id:guid}/clone", async (
            [FromRoute] Guid id,
            [FromBody] CloneEmbedTemplateRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CloneEmbedTemplateCommand(
                id,
                request.Code,
                request.Name);
            var copyId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(copyId);
        })
        .WithTags("Embed Templates (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_CloneEmbedTemplate")
        .WithDisplayName("Clone Embed Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
