namespace NovaCore.Content.Domain.Contents.ValueObjects;

public sealed record LocalizedContent(
    string Culture,
    string Title,
    string? Summary,
    string Body,
    string? Fields = null,
    SeoMetadata? Seo = null);
