using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.ContentTypes.Commands.AddContentField;
using NovaCore.Content.Domain.ContentTypes.Enums;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed record AddContentFieldRequest(
    string Key,
    ContentFieldType FieldType,
    string Name,
    string? Description,
    bool IsRequired,
    int DisplayOrder);

public sealed class AddContentFieldEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/content-types/{id:guid}/fields",
                async (
                    [FromRoute] Guid id,
                    [FromBody] AddContentFieldRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new AddContentFieldCommand(
                        id,
                        request.Key,
                        request.FieldType,
                        request.Name,
                        request.Description,
                        request.IsRequired,
                        request.DisplayOrder);
                    var fieldId = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(fieldId);
                })
            .WithTags("ContentTypes (Admin)")
            .RequirePermissions(ContentPermissions.ContentType.Manage)
            .WithSummary("Content_AddContentField")
            .WithDisplayName("Add Content Field API")
            .Produces<ApiResponse<Guid>>();
    }
}
