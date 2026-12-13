using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.ContentTypes.Commands.RenameContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes;

public sealed record RenameContentTypeRequest(
    string Name,
    string? Description);

public sealed class RenameContentTypeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/content-types/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] RenameContentTypeRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RenameContentTypeCommand(
                id,
                request.Name,
                request.Description);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContentTypes")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_RenameContentType")
        .WithDisplayName("Rename Content Type API")
        .Produces<ApiResponse<bool>>();
    }
}
