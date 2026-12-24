using NovaCore.Content.Application.Features.Taxonomies.Commands.DeactivateTaxonomy;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed class DeactivateCategoryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Deactivate Category API",
        "",
        "## User story",
        "As a content manager, I disable a category without deleting it.",
        "",
        "## Notes",
        "- Requires permission `content-service:taxonomies:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/categories/{id:guid}/deactivate", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeactivateTaxonomyCommand(
                id,
                TaxonomyKind.Category);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_DeactivateCategory")
        .WithDisplayName("Deactivate Category API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
