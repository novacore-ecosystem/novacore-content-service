using System.Text.Json;

namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record LocalizationDto(
    string Culture,
    string Title,
    string Summary,
    JsonElement Body,
    JsonElement Fields,
    SeoMetadata Seo)
{
    /// <summary>
    /// Maps the text of a language.
    /// </summary>
    /// <param name="localization">Localization</param>
    /// <returns>The DTO</returns>
    public static LocalizationDto From(ContentLocalization localization)
        => new(
            localization.Culture.Value,
            localization.Title,
            localization.Summary,
            JsonSerializer.Deserialize<JsonElement>(localization.Body),
            JsonSerializer.Deserialize<JsonElement>(localization.Fields),
            localization.Seo);
}
