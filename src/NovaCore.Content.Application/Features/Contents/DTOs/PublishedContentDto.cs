namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record PublishedContentDto(
    Guid Id,
    string TypeKey,
    string Slug,
    Guid AuthorId,
    string ThumbnailUrl,
    DateTime? PublishedAt,
    LocalizationDto Text,
    Guid[] TaxonomyIds,
    ContributorDto[] Contributors,
    RelationshipDto[] Relationships,
    ProductReviewDto? Review)
{
    /// <summary>
    /// Maps live content in one language.
    /// </summary>
    /// <param name="item">Content holding its live version</param>
    /// <param name="typeKey">Key of the type</param>
    /// <param name="text">Text of the chosen language</param>
    /// <returns>The DTO</returns>
    public static PublishedContentDto From(
        ContentItem item,
        string typeKey,
        ContentLocalization text)
    {
        var taxonomyIds = item.Taxonomies
            .Select(x => x.TaxonomyId)
            .ToArray();
        var contributors = item.Contributors
            .Select(ContributorDto.From)
            .ToArray();
        var relationships = item.Relationships
            .Select(RelationshipDto.From)
            .ToArray();
        var review = item.Review is null
            ? null
            : ProductReviewDto.From(item.Review);

        return new PublishedContentDto(
            item.Id,
            typeKey,
            item.Slug.Value,
            item.AuthorId,
            item.ThumbnailUrl,
            item.PublishedAt,
            LocalizationDto.From(text),
            taxonomyIds,
            contributors,
            relationships,
            review);
    }
}
