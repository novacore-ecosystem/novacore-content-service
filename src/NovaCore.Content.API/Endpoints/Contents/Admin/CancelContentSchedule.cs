using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.CancelContentSchedule;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class CancelContentScheduleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/contents/{id:guid}/schedule",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CancelContentScheduleCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Publish)
            .WithSummary("Content_CancelContentSchedule")
            .WithDisplayName("Cancel Content Schedule API")
            .Produces<ApiResponse<bool>>();
    }
}
