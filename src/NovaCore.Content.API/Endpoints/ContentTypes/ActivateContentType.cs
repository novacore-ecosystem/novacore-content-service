using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.ContentTypes.Commands.ActivateContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes;

public sealed class ActivateContentTypeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/content-types/{id:guid}/activate", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ActivateContentTypeCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContentTypes")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_ActivateContentType")
        .WithDisplayName("Activate Content Type API")
        .Produces<ApiResponse<bool>>();
    }
}
