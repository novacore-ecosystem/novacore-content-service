using NovaCore.Content.Application.Features.Taxonomies.Commands.UpdateTaxonomy;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed record UpdateCategoryRequest(
    string Slug,
    string Name,
    string? Description,
    Guid? ParentId,
    int SortOrder);

public sealed class UpdateCategoryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Category API",
        "",
        "## User story",
        "As a user with the right permission, I can update category.",
        "",
        "## Notes",
        "- Requires permission `content-taxonomy:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/categories/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateCategoryRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateTaxonomyCommand(
                id,
                TaxonomyKind.Category,
                request.Slug,
                request.Name,
                request.Description,
                request.ParentId,
                request.SortOrder);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_UpdateCategory")
        .WithDisplayName("Update Category API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
