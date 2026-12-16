using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.Commands.CreateTaxonomy;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed record CreateCategoryRequest(
    string Slug,
    string Name,
    string? Description,
    Guid? ParentId,
    int SortOrder);

public sealed class CreateCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/categories",
                async (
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
            .Produces<ApiResponse<Guid>>();
    }
}
