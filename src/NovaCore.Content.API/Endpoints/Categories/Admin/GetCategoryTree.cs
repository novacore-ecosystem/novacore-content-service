using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.DTOs;
using NovaCore.Content.Application.Features.Taxonomies.Queries.GetCategoryTree;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed class GetCategoryTreeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/categories/tree",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetCategoryTreeQuery();
                    var tree = await sender.Send(query, ct);
                    return ApiResponse<IReadOnlyList<CategoryNodeDto>>.Ok(tree);
                })
            .WithTags("Categories (Admin)")
            .RequirePermissions(ContentPermissions.Taxonomy.View)
            .WithSummary("Content_GetCategoryTree")
            .WithDisplayName("Get Category Tree API")
            .Produces<ApiResponse<IReadOnlyList<CategoryNodeDto>>>();
    }
}
