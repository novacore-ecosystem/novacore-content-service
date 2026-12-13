using NovaCore.Content.Domain.Contents.Enums;
using NovaCore.Content.Domain.Contents.ValueObjects;

namespace NovaCore.Content.Domain.Contents;

public sealed class ContentVersion : BaseEntity<Guid>, IAuditable
{
    /// <summary>Content item the edition belongs to.</summary>
    public Guid ContentItemId { get; private set; }
    /// <summary>Order of the edition.</summary>
    public int Number { get; private set; }
    /// <summary>Review state of the edition.</summary>
    public VersionStatus Status { get; private set; }
    /// <summary>Who started the edition.</summary>
    public Guid CreatedBy { get; private set; }
    /// <summary>Text per language.</summary>
    public ICollection<ContentLocalization> Localizations { get; private set; } = [];

    private ContentVersion()
    {
    }

    #region Text

    // One editorial edition and its languages.

    /// <summary>
    /// Creates an empty draft edition.
    /// </summary>
    /// <param name="contentItemId">Content item id</param>
    /// <param name="number">Order</param>
    /// <param name="createdBy">Creator</param>
    /// <returns>The version</returns>
    internal static ContentVersion Create(
        Guid contentItemId,
        int number,
        Guid createdBy)
    {
        return new ContentVersion
        {
            Id = Guid.CreateVersion7(),
            ContentItemId = contentItemId,
            Number = number,
            Status = VersionStatus.Draft,
            CreatedBy = createdBy,
        };
    }

    /// <summary>
    /// Adds or replaces the text of a language; a reviewed edition returns to draft.
    /// </summary>
    /// <param name="content">Text of the language</param>
    internal void SaveLocalization(LocalizedContent content)
    {
        if (Status == VersionStatus.Published)
            throw ExceptionFactory.InvalidStatus("A published version cannot change; create a new version.");

        var existing = Localizations.FirstOrDefault(x => x.Culture.Value == content.Culture);
        if (existing is null)
            Localizations.Add(ContentLocalization.Create(Id, content));
        else
            existing.Update(content);

        Status = VersionStatus.Draft;
    }

    #endregion

    #region Review

    // Optional approval before publishing.

    /// <summary>
    /// Asks for review.
    /// </summary>
    internal void Submit()
    {
        if (Status is not (VersionStatus.Draft or VersionStatus.Rejected))
            throw ExceptionFactory.InvalidStatus("Only a draft or rejected version can be submitted.");

        Status = VersionStatus.InReview;
    }

    /// <summary>
    /// Accepts the edition.
    /// </summary>
    internal void Approve()
    {
        EnsureInReview();
        Status = VersionStatus.Approved;
    }

    /// <summary>
    /// Returns the edition to the writer.
    /// </summary>
    internal void Reject()
    {
        EnsureInReview();
        Status = VersionStatus.Rejected;
    }

    /// <summary>
    /// Freezes the edition as it goes live.
    /// </summary>
    internal void MarkPublished()
    {
        EnsurePublishable();
        Status = VersionStatus.Published;
    }

    /// <summary>
    /// Refuses an edition that may not go live.
    /// </summary>
    internal void EnsurePublishable()
    {
        if (Status is VersionStatus.InReview or VersionStatus.Rejected)
            throw ExceptionFactory.InvalidStatus("A version under review or rejected cannot be published.");

        if (Localizations.Count == 0)
            throw ExceptionFactory.InvalidState("A version without text cannot be published.");
    }

    /// <summary>
    /// Refuses a version nobody submitted.
    /// </summary>
    private void EnsureInReview()
    {
        if (Status != VersionStatus.InReview)
            throw ExceptionFactory.InvalidStatus("Only a version in review can be decided.");
    }

    #endregion
}
