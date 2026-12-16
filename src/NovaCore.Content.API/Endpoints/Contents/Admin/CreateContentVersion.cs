using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.CreateContentVersion;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class CreateContentVersionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/contents/{id:guid}/versions",
                async (
                    [FromRoute] Guid id,
                    [FromQuery] Guid? sourceVersionId,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateContentVersionCommand(
                        id,
                        sourceVersionId);
                    var versionId = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(versionId);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Manage)
            .WithSummary("Content_CreateContentVersion")
            .WithDisplayName("Create Content Version API")
            .Produces<ApiResponse<Guid>>();
    }
}
