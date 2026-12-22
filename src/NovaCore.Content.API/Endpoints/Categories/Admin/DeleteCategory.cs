using NovaCore.Content.Application.Features.Taxonomies.Commands.DeleteTaxonomy;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed class DeleteCategoryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Category API",
        "",
        "## User story",
        "As a content manager, I delete a category.",
        "",
        "## Notes",
        "- Requires permission `content-service:taxonomies:manage`.",
        "- Route values: `id`.",
        "- A category that still has subcategories or content returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/categories/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteTaxonomyCommand(
                id,
                TaxonomyKind.Category);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_DeleteCategory")
        .WithDisplayName("Delete Category API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
