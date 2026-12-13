using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.UnpublishContent;

namespace NovaCore.Content.API.Endpoints.Contents;

public sealed class UnpublishContentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/contents/{id:guid}/unpublish", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UnpublishContentCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents")
        .RequirePermissions(ContentPermissions.Content.Publish)
        .WithSummary("Content_UnpublishContent")
        .WithDisplayName("Unpublish Content API")
        .Produces<ApiResponse<bool>>();
    }
}
