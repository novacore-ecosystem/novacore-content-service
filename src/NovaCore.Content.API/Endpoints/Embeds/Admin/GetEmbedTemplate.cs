using NovaCore.Content.Application.Features.Embeds.DTOs;
using NovaCore.Content.Application.Features.Embeds.Queries.GetEmbedTemplate;

namespace NovaCore.Content.API.Endpoints.Embeds.Admin;

public sealed class GetEmbedTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Embed Template API",
        "",
        "## User story",
        "As a content manager, I open one embed template.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/embed-templates/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetEmbedTemplateQuery(id);
            var template = await sender.Send(query, ct);
            return ApiResponse<EmbedTemplateDto>.Ok(template);
        })
        .WithTags("Embed Templates (Admin)")
        .RequirePermissions(ContentPermissions.Content.View)
        .WithSummary("Content_GetEmbedTemplate")
        .WithDisplayName("Get Embed Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<EmbedTemplateDto>>();
    }
}
