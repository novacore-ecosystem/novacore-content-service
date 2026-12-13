namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record ContentDto(
    Guid Id,
    Guid ContentTypeId,
    string Slug,
    ContentStatus Status,
    ContentVisibility Visibility,
    Guid AuthorId,
    Guid CreatedBy,
    string ThumbnailUrl,
    Guid CurrentVersionId,
    Guid? PublishedVersionId,
    DateTime? PublishedAt,
    DateTime? ArchivedAt,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    ContentVersionSummaryDto[] Versions,
    PublicationDto[] Publications,
    ContributorDto[] Contributors,
    RelationshipDto[] Relationships,
    Guid[] TaxonomyIds,
    ProductReviewDto? Review)
{
    /// <summary>
    /// Maps content with everything it holds.
    /// </summary>
    /// <param name="item">Content</param>
    /// <returns>The DTO</returns>
    public static ContentDto From(ContentItem item)
    {
        var versions = item.Versions
            .OrderByDescending(x => x.Number)
            .Select(ContentVersionSummaryDto.From)
            .ToArray();
        var publications = item.Publications
            .OrderByDescending(x => x.CreatedAt)
            .Select(PublicationDto.From)
            .ToArray();
        var contributors = item.Contributors
            .Select(ContributorDto.From)
            .ToArray();
        var relationships = item.Relationships
            .Select(RelationshipDto.From)
            .ToArray();
        var taxonomyIds = item.Taxonomies
            .Select(x => x.TaxonomyId)
            .ToArray();
        var review = item.Review is null
            ? null
            : ProductReviewDto.From(item.Review);

        return new ContentDto(
            item.Id,
            item.ContentTypeId,
            item.Slug.Value,
            item.Status,
            item.Visibility,
            item.AuthorId,
            item.CreatedBy,
            item.ThumbnailUrl,
            item.CurrentVersionId,
            item.PublishedVersionId,
            item.PublishedAt,
            item.ArchivedAt,
            item.CreatedAt,
            item.UpdatedAt,
            versions,
            publications,
            contributors,
            relationships,
            taxonomyIds,
            review);
    }
}
