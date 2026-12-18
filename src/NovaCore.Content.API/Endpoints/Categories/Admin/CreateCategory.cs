using NovaCore.Content.Application.Features.Taxonomies.Commands.CreateTaxonomy;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed record CreateCategoryRequest(
    string Slug,
    string Name,
    string? Description,
    Guid? ParentId,
    int SortOrder);

public sealed class CreateCategoryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Category API",
        "",
        "## User story",
        "As a user with the right permission, I can create category.",
        "",
        "## Notes",
        "- Requires permission `content-taxonomy:manage`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/categories", async (
            [FromBody] CreateCategoryRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTaxonomyCommand(
                TaxonomyKind.Category,
                request.Slug,
                request.Name,
                request.Description,
                request.ParentId,
                request.SortOrder);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_CreateCategory")
        .WithDisplayName("Create Category API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
