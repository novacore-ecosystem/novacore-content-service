using NovaCore.Content.Application.Features.Embeds.DTOs;
using NovaCore.Content.Application.Features.Embeds.Queries.ListEmbedTemplates;
using NovaCore.Content.Domain.Embeds.Enums;

namespace NovaCore.Content.API.Endpoints.Embeds.Admin;

public sealed class ListEmbedTemplatesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Embed Templates API",
        "",
        "## User story",
        "As a content manager, I list the embed templates, optionally of one module.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:view`.",
        "- Filter by `module`.",
        "",
        "## Values",
        "- `module`: `Chat` | `Login` | `Articles` | `Products`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/embed-templates", async (
            [FromQuery] EmbedModule? module,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListEmbedTemplatesQuery(module);
            var templates = await sender.Send(query, ct);
            return ApiResponse<EmbedTemplateDto[]>.Ok(templates);
        })
        .WithTags("Embed Templates (Admin)")
        .RequirePermissions(ContentPermissions.Content.View)
        .WithSummary("Content_ListEmbedTemplates")
        .WithDisplayName("List Embed Templates API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<EmbedTemplateDto[]>>();
    }
}
