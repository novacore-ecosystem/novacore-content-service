namespace NovaCore.Content.Application.Common.ContentTypes;

public interface ISystemContentTypeProvisioner
{
    /// <summary>
    /// Adds the content types the service ships, leaving the ones already there.
    /// </summary>
    Task EnsureDefaultsAsync(CancellationToken ct = default);
}
