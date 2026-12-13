using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.Commands.DeleteTaxonomy;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Tags;

public sealed class DeleteTagEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/tags/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteTaxonomyCommand(
                id,
                TaxonomyKind.Tag);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Tags")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_DeleteTag")
        .WithDisplayName("Delete Tag API")
        .Produces<ApiResponse<bool>>();
    }
}
