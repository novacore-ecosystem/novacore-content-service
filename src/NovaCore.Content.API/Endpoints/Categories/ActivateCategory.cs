using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.Commands.ActivateTaxonomy;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Categories;

public sealed class ActivateCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/categories/{id:guid}/activate", async (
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
        .WithTags("Categories")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_ActivateCategory")
        .WithDisplayName("Activate Category API")
        .Produces<ApiResponse<bool>>();
    }
}
