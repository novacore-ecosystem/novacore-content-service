using NovaCore.Content.Application.Features.Embeds.Commands.CreateEmbedTemplate;
using NovaCore.Content.Domain.Embeds.Enums;

namespace NovaCore.Content.API.Endpoints.Embeds.Admin;

public sealed record CreateEmbedTemplateRequest(
    EmbedModule Module,
    string Code,
    string Name,
    string Settings);

public sealed class CreateEmbedTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Embed Template API",
        "",
        "## User story",
        "As a content manager, I create a look for an embedded module such as chat, login, articles or products.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- `code` is lowercase letters, digits and dashes, unique per module; it goes on the embed address.",
        "- `settings` is a JSON object with colors, radius, font sizes and module options (up to 8000 characters).",
        "- The first template of a module becomes its default; a second code returns 409.",
        "",
        "## Values",
        "- `module`: `Chat` | `Login` | `Articles` | `Products`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/embed-templates", async (
            [FromBody] CreateEmbedTemplateRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateEmbedTemplateCommand(
                request.Module,
                request.Code,
                request.Name,
                request.Settings);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Embed Templates (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_CreateEmbedTemplate")
        .WithDisplayName("Create Embed Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
