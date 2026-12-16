using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.Commands.UpdateTaxonomy;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed record UpdateCategoryRequest(
    string Slug,
    string Name,
    string? Description,
    Guid? ParentId,
    int SortOrder);

public sealed class UpdateCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/categories/{id:guid}",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
