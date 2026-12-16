using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.SubmitContentVersion;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class SubmitContentVersionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/contents/{id:guid}/versions/{versionId:guid}/submit",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid versionId,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SubmitContentVersionCommand(
                        id,
                        versionId);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Manage)
            .WithSummary("Content_SubmitContentVersion")
            .WithDisplayName("Submit Content Version API")
            .Produces<ApiResponse<bool>>();
    }
}
