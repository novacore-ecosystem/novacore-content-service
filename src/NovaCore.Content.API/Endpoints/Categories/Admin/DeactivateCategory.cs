using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.Commands.DeactivateTaxonomy;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed class DeactivateCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/categories/{id:guid}/deactivate",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
