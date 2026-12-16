using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.PublishContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record PublishContentRequest(
    Guid VersionId,
    DateTime? ExpiresAt);

public sealed class PublishContentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/contents/{id:guid}/publish",
                async (
                    [FromRoute] Guid id,
                    [FromBody] PublishContentRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new PublishContentCommand(
                        id,
                        request.VersionId,
                        request.ExpiresAt);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Publish)
            .WithSummary("Content_PublishContent")
            .WithDisplayName("Publish Content API")
            .Produces<ApiResponse<bool>>();
    }
}
