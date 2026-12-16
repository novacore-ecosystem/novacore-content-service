using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Domain.ContentTypes.Catalogs;

namespace NovaCore.Content.Application.Common.ContentTypes;

/// <summary>
/// Creates the content types the service ships in the current database
/// </summary>
/// <remarks>
/// A type that already exists is left as it is, so changes made by editors survive.
/// </remarks>
public sealed class SystemContentTypeProvisioner(
    IContentTypeReadService contentTypeReadService,
    IContentTypeWriteService contentTypeWriteService) : ISystemContentTypeProvisioner
{
    public async Task EnsureDefaultsAsync(CancellationToken ct = default)
    {
        await EnsureAsync(
            SystemContentTypes.Article,
            "Article",
            ct);
        await EnsureAsync(
            SystemContentTypes.ProductReview,
            "Product review",
            ct);
    }

    /// <summary>
    /// Adds one type when its key is free
    /// </summary>
    /// <param name="key">Key</param>
    /// <param name="name">Name</param>
    private async Task EnsureAsync(
        string key,
        string name,
        CancellationToken ct)
    {
        var contentKey = ContentKey.Create(key);
        var existing = await contentTypeReadService.FindByKeyAsync(
            contentKey,
            ct);
        if (existing is not null) return;

        var contentType = ContentType.Create(
            contentKey,
            name,
            description: null,
            isSystem: true);
        await contentTypeWriteService.AddAsync(contentType, ct);
    }
}
