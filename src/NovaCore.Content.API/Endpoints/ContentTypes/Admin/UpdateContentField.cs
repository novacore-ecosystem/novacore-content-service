using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.ContentTypes.Commands.UpdateContentField;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed record UpdateContentFieldRequest(
    string Name,
    string? Description,
    bool IsRequired,
    int DisplayOrder);

public sealed class UpdateContentFieldEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/content-types/{id:guid}/fields/{fieldId:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid fieldId,
                    [FromBody] UpdateContentFieldRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateContentFieldCommand(
                        id,
                        fieldId,
                        request.Name,
                        request.Description,
                        request.IsRequired,
                        request.DisplayOrder);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("ContentTypes (Admin)")
            .RequirePermissions(ContentPermissions.ContentType.Manage)
            .WithSummary("Content_UpdateContentField")
            .WithDisplayName("Update Content Field API")
            .Produces<ApiResponse<bool>>();
    }
}
