using NovaCore.Content.Application.Features.Taxonomies.Commands.ActivateTaxonomy;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed class ActivateCategoryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Activate Category API",
        "",
        "## User story",
        "As a content manager, I re-enable a category so it can be used again.",
        "",
        "## Notes",
        "- Requires permission `content-service:taxonomies:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/categories/{id:guid}/activate", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ActivateTaxonomyCommand(
                id,
                TaxonomyKind.Category);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_ActivateCategory")
        .WithDisplayName("Activate Category API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
