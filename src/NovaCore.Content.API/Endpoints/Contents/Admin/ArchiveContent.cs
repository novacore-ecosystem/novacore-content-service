using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.ArchiveContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class ArchiveContentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/contents/{id:guid}/archive",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ArchiveContentCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Manage)
            .WithSummary("Content_ArchiveContent")
            .WithDisplayName("Archive Content API")
            .Produces<ApiResponse<bool>>();
    }
}
