using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Common;

namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record ContentListItemDto(
    Guid Id,
    Guid ContentTypeId,
    string Slug,
    ContentStatus Status,
    ContentVisibility Visibility,
    Guid AuthorId,
    string ThumbnailUrl,
    DateTime? PublishedAt,
    DateTime UpdatedAt,
    string Culture,
    string Title,
    string Summary,
    Guid? ProductId,
    decimal? Rating)
{
    /// <summary>
    /// Maps a list row in the asked language.
    /// </summary>
    /// <param name="row">List row</param>
    /// <param name="culture">Asked language</param>
    /// <returns>The DTO</returns>
    public static ContentListItemDto From(
        ContentListRow row,
        string? culture)
    {
        var text = ContentLanguages.Pick(
            row.Titles,
            x => x.Culture,
            culture);

        return new ContentListItemDto(
            row.Id,
            row.ContentTypeId,
            row.Slug,
            row.Status,
            row.Visibility,
            row.AuthorId,
            row.ThumbnailUrl,
            row.PublishedAt,
            row.UpdatedAt,
            text?.Culture ?? string.Empty,
            text?.Title ?? string.Empty,
            text?.Summary ?? string.Empty,
            row.ProductId,
            row.Rating);
    }
}
