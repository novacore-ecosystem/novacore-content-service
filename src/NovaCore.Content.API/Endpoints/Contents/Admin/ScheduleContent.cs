using NovaCore.Content.Application.Features.Contents.Commands.ScheduleContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record ScheduleContentRequest(
    Guid VersionId,
    DateTime ScheduledAt,
    DateTime? ExpiresAt);

public sealed class ScheduleContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Schedule Content API",
        "",
        "## User story",
        "As a publisher, I publish a version at a future time.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:publish`.",
        "- Route values: `id`.",
        "- `scheduledAt` and `expiresAt` are UTC date-times.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contents/{id:guid}/schedule", async (
            [FromRoute] Guid id,
            [FromBody] ScheduleContentRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ScheduleContentCommand(
                id,
                request.VersionId,
                request.ScheduledAt,
                request.ExpiresAt);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Publish)
        .WithSummary("Content_ScheduleContent")
        .WithDisplayName("Schedule Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
