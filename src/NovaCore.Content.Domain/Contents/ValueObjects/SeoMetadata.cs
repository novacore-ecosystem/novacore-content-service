namespace NovaCore.Content.Domain.Contents.ValueObjects;

public sealed record SeoMetadata(
    string? Title = null,
    string? Description = null,
    string? CanonicalUrl = null);
