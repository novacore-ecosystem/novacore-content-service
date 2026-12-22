using NovaCore.Content.Application.Features.Taxonomies.Commands.UpdateTaxonomy;

namespace NovaCore.Content.API.Endpoints.Tags.Admin;

public sealed record UpdateTagRequest(
    string Slug,
    string Name,
    string? Description);

public sealed class UpdateTagEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Tag API",
        "",
        "## User story",
        "As a content manager, I change a tag's slug, name or description.",
        "",
        "## Notes",
        "- Requires permission `content-service:taxonomies:manage`.",
        "- Route values: `id`.",
        "- `slug` is unique (409 when used).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tags/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateTagRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateTaxonomyCommand(
                id,
                TaxonomyKind.Tag,
                request.Slug,
                request.Name,
                request.Description,
                null,
                0);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_UpdateTag")
        .WithDisplayName("Update Tag API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
