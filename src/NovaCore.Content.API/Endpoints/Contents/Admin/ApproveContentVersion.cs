using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.ApproveContentVersion;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class ApproveContentVersionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/contents/{id:guid}/versions/{versionId:guid}/approve",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid versionId,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ApproveContentVersionCommand(
                        id,
                        versionId);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Publish)
            .WithSummary("Content_ApproveContentVersion")
            .WithDisplayName("Approve Content Version API")
            .Produces<ApiResponse<bool>>();
    }
}
