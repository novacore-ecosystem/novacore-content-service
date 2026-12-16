using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.Commands.DeactivateTaxonomy;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Tags.Admin;

public sealed class DeactivateTagEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/tags/{id:guid}/deactivate",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new DeactivateTaxonomyCommand(
                        id,
                        TaxonomyKind.Tag);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Tags (Admin)")
            .RequirePermissions(ContentPermissions.Taxonomy.Manage)
            .WithSummary("Content_DeactivateTag")
            .WithDisplayName("Deactivate Tag API")
            .Produces<ApiResponse<bool>>();
    }
}
