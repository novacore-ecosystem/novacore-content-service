using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.ContentTypes.Commands.DeactivateContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes;

public sealed class DeactivateContentTypeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/content-types/{id:guid}/deactivate", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeactivateContentTypeCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContentTypes")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_DeactivateContentType")
        .WithDisplayName("Deactivate Content Type API")
        .Produces<ApiResponse<bool>>();
    }
}
