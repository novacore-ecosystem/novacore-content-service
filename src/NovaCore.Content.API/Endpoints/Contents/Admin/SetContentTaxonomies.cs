using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.SetContentTaxonomies;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record SetContentTaxonomiesRequest(Guid[] TaxonomyIds);

public sealed class SetContentTaxonomiesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/contents/{id:guid}/taxonomies",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetContentTaxonomiesRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetContentTaxonomiesCommand(
                        id,
                        request.TaxonomyIds);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Manage)
            .WithSummary("Content_SetContentTaxonomies")
            .WithDisplayName("Set Content Taxonomies API")
            .Produces<ApiResponse<bool>>();
    }
}
