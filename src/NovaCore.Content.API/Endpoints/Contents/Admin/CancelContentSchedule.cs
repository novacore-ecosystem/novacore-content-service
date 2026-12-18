using NovaCore.Content.Application.Features.Contents.Commands.CancelContentSchedule;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class CancelContentScheduleEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Cancel Content Schedule API",
        "",
        "## User story",
        "As a user with the right permission, I can cancel content schedule.",
        "",
        "## Notes",
        "- Requires permission `content:publish`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/contents/{id:guid}/schedule", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
