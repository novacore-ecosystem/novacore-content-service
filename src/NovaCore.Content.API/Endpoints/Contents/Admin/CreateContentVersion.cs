using NovaCore.Content.Application.Features.Contents.Commands.CreateContentVersion;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class CreateContentVersionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Content Version API",
        "",
        "## User story",
        "As an author, I start a new draft version, optionally copied from an older one.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- Route values: `id`.",
        "- Omit `sourceVersionId` to copy the current version.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/contents/{id:guid}/versions", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
