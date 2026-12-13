using NovaCore.BuildingBlock.Domain.Attributes;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Content.Domain.Contents.ValueObjects;

namespace NovaCore.Content.Domain.Contents;

public sealed class ContentLocalization : BaseEntity<Guid>, IAuditable
{
    /// <summary>Longest title.</summary>
    public const int MaxTitleLength = 500;
    /// <summary>Longest summary.</summary>
    public const int MaxSummaryLength = 1000;

    /// <summary>Version the text belongs to.</summary>
    public Guid VersionId { get; private set; }
    /// <summary>Language of the text.</summary>
    public LanguageCode Culture { get; private set; } = null!;
    /// <summary>Headline.</summary>
    public string Title { get; private set; } = string.Empty;
    /// <summary>Short introduction.</summary>
    public string Summary { get; private set; } = string.Empty;
    /// <summary>Body as a JSON object.</summary>
    [AuditIgnore]
    public string Body { get; private set; } = "{}";
    /// <summary>Values of the type fields as a JSON object.</summary>
    [AuditIgnore]
    public string Fields { get; private set; } = "{}";
    /// <summary>Search engine settings.</summary>
    public SeoMetadata Seo { get; private set; } = new();

    private ContentLocalization()
    {
    }

    #region Text

    // What readers of one language see.

    /// <summary>
    /// Creates the text of a language.
    /// </summary>
    /// <param name="versionId">Version id</param>
    /// <param name="content">Text of the language</param>
    /// <returns>The localization</returns>
    internal static ContentLocalization Create(
        Guid versionId,
        LocalizedContent content)
    {
        var localization = new ContentLocalization
        {
            Id = Guid.CreateVersion7(),
            VersionId = versionId,
            Culture = LanguageCode.Create(content.Culture),
        };
        localization.Update(content);

        return localization;
    }

    /// <summary>
    /// Replaces the text.
    /// </summary>
    /// <param name="content">Text of the language</param>
    internal void Update(LocalizedContent content)
    {
        var fields = string.IsNullOrWhiteSpace(content.Fields)
            ? "{}"
            : content.Fields;

        if (!JsonText.IsObject(content.Body))
            throw ExceptionFactory.InvalidFormat("Body must be a JSON object.");

        if (!JsonText.IsObject(fields))
            throw ExceptionFactory.InvalidFormat("Fields must be a JSON object.");

        Title = Guard.Required(
            content.Title,
            MaxTitleLength,
            "Title");
        Summary = Guard.Optional(
            content.Summary,
            MaxSummaryLength,
            "Summary");
        Body = content.Body;
        Fields = fields;
        Seo = content.Seo ?? new();
    }

    /// <summary>
    /// Copies the text out, to reuse it in another version.
    /// </summary>
    /// <returns>Text of the language</returns>
    internal LocalizedContent ToContent()
        => new(
            Culture.Value,
            Title,
            Summary,
            Body,
            Fields,
            Seo);

    #endregion
}
