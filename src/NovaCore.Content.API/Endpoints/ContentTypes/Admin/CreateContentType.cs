using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.ContentTypes.Commands.CreateContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed record CreateContentTypeRequest(
    string Key,
    string Name,
    string? Description);

public sealed class CreateContentTypeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/content-types",
                async (
                    [FromBody] CreateContentTypeRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateContentTypeCommand(
                        request.Key,
                        request.Name,
                        request.Description);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("ContentTypes (Admin)")
            .RequirePermissions(ContentPermissions.ContentType.Manage)
            .WithSummary("Content_CreateContentType")
            .WithDisplayName("Create Content Type API")
            .Produces<ApiResponse<Guid>>();
    }
}
