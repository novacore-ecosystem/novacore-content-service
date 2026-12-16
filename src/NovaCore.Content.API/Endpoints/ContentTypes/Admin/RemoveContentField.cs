using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.ContentTypes.Commands.RemoveContentField;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed class RemoveContentFieldEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/content-types/{id:guid}/fields/{fieldId:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid fieldId,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RemoveContentFieldCommand(
                        id,
                        fieldId);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("ContentTypes (Admin)")
            .RequirePermissions(ContentPermissions.ContentType.Manage)
            .WithSummary("Content_RemoveContentField")
            .WithDisplayName("Remove Content Field API")
            .Produces<ApiResponse<bool>>();
    }
}
