using NovaCore.Content.Domain.Contents.Enums;
using NovaCore.Content.Domain.Contents.ValueObjects;

namespace NovaCore.Content.Domain.Contents;

public sealed class ContentItem : AggregateRoot<Guid>, IAuditable, ISoftDeleteEntity
{
    /// <summary>Longest thumbnail address</summary>
    public const int MaxThumbnailLength = 2000;

    /// <summary>Type of the content</summary>
    public Guid ContentTypeId { get; private set; }
    /// <summary>Address of the content, unique within its type</summary>
    public Slug Slug { get; private set; } = null!;
    /// <summary>Lifecycle of the content</summary>
    public ContentStatus Status { get; private set; }
    /// <summary>Who may read the published content</summary>
    public ContentVisibility Visibility { get; private set; }
    /// <summary>Account shown as the author</summary>
    public Guid AuthorId { get; private set; }
    /// <summary>Account that created the content</summary>
    public Guid CreatedBy { get; private set; }
    /// <summary>Address of the cover image</summary>
    public string ThumbnailUrl { get; private set; } = string.Empty;
    /// <summary>Edition being worked on</summary>
    public Guid CurrentVersionId { get; private set; }
    /// <summary>Edition readers see</summary>
    public Guid? PublishedVersionId { get; private set; }
    /// <summary>Latest release time</summary>
    public DateTime? PublishedAt { get; private set; }
    /// <summary>Archive time</summary>
    public DateTime? ArchivedAt { get; private set; }
    /// <summary>Whether the content is deleted</summary>
    public bool IsDeleted { get; private set; }
    /// <summary>Deletion time</summary>
    public DateTime? DeletedAt { get; private set; }
    /// <summary>Editorial editions</summary>
    public ICollection<ContentVersion> Versions { get; private set; } = [];
    /// <summary>Release history</summary>
    public ICollection<ContentPublication> Publications { get; private set; } = [];
    /// <summary>Accounts that took part</summary>
    public ICollection<ContentContributor> Contributors { get; private set; } = [];
    /// <summary>Links to other records</summary>
    public ICollection<ContentRelationship> Relationships { get; private set; } = [];
    /// <summary>Categories and tags</summary>
    public ICollection<ContentTaxonomyAssignment> Taxonomies { get; private set; } = [];
    /// <summary>Verdict, for product reviews only</summary>
    public ProductReview? Review { get; private set; }

    private ContentItem()
    {
    }

    #region Details

    // Identity and presentation shared by every edition

    /// <summary>
    /// Creates draft content with its first edition
    /// </summary>
    /// <param name="contentTypeId">Content type id</param>
    /// <param name="slug">Slug</param>
    /// <param name="createdBy">Creator, also the first author</param>
    /// <param name="visibility">Readers</param>
    /// <param name="content">Text of the first language</param>
    /// <returns>The content</returns>
    public static ContentItem Create(
        Guid contentTypeId,
        Slug slug,
        Guid createdBy,
        ContentVisibility visibility,
        LocalizedContent content)
    {
        var item = new ContentItem
        {
            Id = Guid.CreateVersion7(),
            ContentTypeId = contentTypeId,
            Slug = slug,
            Status = ContentStatus.Draft,
            Visibility = visibility,
            AuthorId = createdBy,
            CreatedBy = createdBy,
        };
        var version = item.AddVersion(createdBy);
        version.SaveLocalization(content);
        item.Contributors.Add(
            ContentContributor.Create(
                item.Id,
                createdBy,
                ContributorRole.Author));

        return item;
    }

    /// <summary>
    /// Changes address, readers, author and cover
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="visibility">Readers</param>
    /// <param name="authorId">Author</param>
    /// <param name="thumbnailUrl">Cover address</param>
    public void UpdateDetails(
        Slug slug,
        ContentVisibility visibility,
        Guid authorId,
        string? thumbnailUrl)
    {
        EnsureNotArchived();

        if (authorId == Guid.Empty)
            throw ExceptionFactory.RequiredField("The author cannot be empty.");

        Slug = slug;
        Visibility = visibility;
        AuthorId = authorId;
        ThumbnailUrl = Guard.Optional(
            thumbnailUrl,
            MaxThumbnailLength,
            "Thumbnail address");
    }

    #endregion

    #region Versions

    // Editions; the published one stays live while a newer draft is written

    /// <summary>
    /// Starts a new draft as a copy of the current edition
    /// </summary>
    /// <param name="createdBy">Creator</param>
    /// <returns>The version</returns>
    public ContentVersion CreateVersion(Guid createdBy)
        => CopyVersion(CurrentVersionId, createdBy);

    /// <summary>
    /// Starts a new draft as a copy of any edition
    /// </summary>
    /// <param name="versionId">Edition to copy</param>
    /// <param name="createdBy">Creator</param>
    /// <returns>The version</returns>
    public ContentVersion CopyVersion(
        Guid versionId,
        Guid createdBy)
    {
        EnsureNotArchived();

        var source = GetVersion(versionId);
        var texts = source.Localizations
            .Select(x => x.ToContent())
            .ToList();
        var version = AddVersion(createdBy);
        foreach (var text in texts)
            version.SaveLocalization(text);

        return version;
    }

    /// <summary>
    /// Adds or replaces the text of a language in an edition
    /// </summary>
    /// <param name="versionId">Version id</param>
    /// <param name="content">Text of the language</param>
    public void SaveLocalization(
        Guid versionId,
        LocalizedContent content)
    {
        EnsureNotArchived();
        GetVersion(versionId).SaveLocalization(content);
        Touch();
    }

    /// <summary>
    /// Asks for review of an edition
    /// </summary>
    /// <param name="versionId">Version id</param>
    public void SubmitVersion(Guid versionId)
    {
        EnsureNotArchived();
        GetVersion(versionId).Submit();
    }

    /// <summary>
    /// Accepts an edition
    /// </summary>
    /// <param name="versionId">Version id</param>
    public void ApproveVersion(Guid versionId)
    {
        EnsureNotArchived();
        GetVersion(versionId).Approve();
    }

    /// <summary>
    /// Returns an edition to the writer
    /// </summary>
    /// <param name="versionId">Version id</param>
    public void RejectVersion(Guid versionId)
    {
        EnsureNotArchived();
        GetVersion(versionId).Reject();
    }

    /// <summary>
    /// Appends a draft edition and makes it current
    /// </summary>
    /// <param name="createdBy">Creator</param>
    /// <returns>The version</returns>
    private ContentVersion AddVersion(Guid createdBy)
    {
        var lastNumber = Versions
            .Select(x => x.Number)
            .DefaultIfEmpty()
            .Max();
        var version = ContentVersion.Create(
            Id,
            lastNumber + 1,
            createdBy);
        Versions.Add(version);
        CurrentVersionId = version.Id;

        return version;
    }

    /// <summary>
    /// Finds an edition of this content
    /// </summary>
    /// <param name="versionId">Version id</param>
    /// <returns>The version</returns>
    private ContentVersion GetVersion(Guid versionId)
        => Versions.FirstOrDefault(x => x.Id == versionId)
            ?? throw ExceptionFactory.EntityNotFound<ContentVersion>(versionId);

    #endregion

    #region Publication

    // Releasing, scheduling and ending releases; history is kept

    /// <summary>
    /// Releases an edition now, replacing the live one
    /// </summary>
    /// <param name="versionId">Version id</param>
    /// <param name="now">Current time</param>
    /// <param name="expiresAt">End time</param>
    public void Publish(
        Guid versionId,
        DateTime now,
        DateTime? expiresAt = null)
    {
        EnsureNotArchived();
        var version = GetVersion(versionId);
        version.EnsurePublishable();

        var publication = ContentPublication.Schedule(
            Id,
            versionId,
            now,
            expiresAt);
        Publications.Add(publication);
        Release(
            publication,
            version,
            now);
    }

    /// <summary>
    /// Plans the release of an edition; an earlier plan is dropped
    /// </summary>
    /// <param name="versionId">Version id</param>
    /// <param name="scheduledAt">Release time</param>
    /// <param name="expiresAt">End time</param>
    /// <param name="now">Current time</param>
    public void Schedule(
        Guid versionId,
        DateTime scheduledAt,
        DateTime? expiresAt,
        DateTime now)
    {
        EnsureNotArchived();
        GetVersion(versionId).EnsurePublishable();

        if (scheduledAt <= now)
            throw ExceptionFactory.InvalidRange("The release time must be in the future.");

        var publication = ContentPublication.Schedule(
            Id,
            versionId,
            scheduledAt,
            expiresAt);
        CancelSchedule();
        Publications.Add(publication);
    }

    /// <summary>
    /// Calls off planned releases
    /// </summary>
    public void CancelSchedule()
    {
        var planned = Publications
            .Where(x => x.Status == PublicationStatus.Scheduled)
            .ToList();
        foreach (var publication in planned)
            publication.Cancel();
    }

    /// <summary>
    /// Releases the planned edition whose time has come
    /// </summary>
    /// <param name="now">Current time</param>
    /// <returns>True when something went live</returns>
    public bool PublishDue(DateTime now)
    {
        var due = Publications.FirstOrDefault(x => x.Status == PublicationStatus.Scheduled && x.ScheduledAt <= now);
        if (due is null || Status == ContentStatus.Archived)
            return false;

        Release(
            due,
            GetVersion(due.VersionId),
            now);

        return true;
    }

    /// <summary>
    /// Takes content off when its release has run out
    /// </summary>
    /// <param name="now">Current time</param>
    /// <returns>True when something ended</returns>
    public bool ExpireDue(DateTime now)
    {
        var expired = Publications.FirstOrDefault(x => x.Status == PublicationStatus.Published && x.ExpiresAt <= now);
        if (expired is null)
            return false;

        expired.End(PublicationStatus.Expired, now);
        TakeOffline();

        return true;
    }

    /// <summary>
    /// Takes published content back
    /// </summary>
    /// <param name="now">Current time</param>
    public void Unpublish(DateTime now)
    {
        if (Status != ContentStatus.Published)
            throw ExceptionFactory.InvalidStatus("Only published content can be unpublished.");

        EndLiveReleases(now);
        TakeOffline();
    }

    /// <summary>
    /// Closes content for good
    /// </summary>
    /// <param name="now">Current time</param>
    public void Archive(DateTime now)
    {
        if (Status == ContentStatus.Published)
            throw ExceptionFactory.InvalidStatus("Unpublish the content before archiving it.");

        EnsureNotArchived();
        CancelSchedule();
        Status = ContentStatus.Archived;
        ArchivedAt = now;
    }

    /// <summary>
    /// Makes a release the live one
    /// </summary>
    /// <param name="publication">Release</param>
    /// <param name="version">Released edition</param>
    /// <param name="now">Current time</param>
    private void Release(
        ContentPublication publication,
        ContentVersion version,
        DateTime now)
    {
        version.MarkPublished();
        EndLiveReleases(now);
        publication.GoLive(now);
        PublishedVersionId = version.Id;
        PublishedAt = now;
        Status = ContentStatus.Published;
    }

    /// <summary>
    /// Ends whatever is live
    /// </summary>
    /// <param name="now">Current time</param>
    private void EndLiveReleases(DateTime now)
    {
        var live = Publications
            .Where(x => x.Status == PublicationStatus.Published)
            .ToList();
        foreach (var publication in live)
            publication.End(PublicationStatus.Unpublished, now);
    }

    /// <summary>
    /// Hides the content from readers
    /// </summary>
    private void TakeOffline()
    {
        Status = ContentStatus.Unpublished;
        PublishedVersionId = null;
    }

    /// <summary>
    /// Refuses changes of archived content
    /// </summary>
    private void EnsureNotArchived()
    {
        if (Status == ContentStatus.Archived)
            throw ExceptionFactory.InvalidStatus("Archived content cannot change.");
    }

    #endregion

    #region Classification

    // Categories, tags, contributors and links

    /// <summary>
    /// Replaces the categories and tags
    /// </summary>
    /// <param name="taxonomyIds">Term ids</param>
    public void SetTaxonomies(IEnumerable<Guid> taxonomyIds)
    {
        var wanted = taxonomyIds.ToHashSet();
        var dropped = Taxonomies
            .Where(x => !wanted.Contains(x.TaxonomyId))
            .ToList();
        foreach (var assignment in dropped)
            Taxonomies.Remove(assignment);

        var held = Taxonomies
            .Select(x => x.TaxonomyId)
            .ToHashSet();
        var added = wanted
            .Where(x => !held.Contains(x))
            .ToList();
        foreach (var taxonomyId in added)
            Taxonomies.Add(ContentTaxonomyAssignment.Create(Id, taxonomyId));

        Touch();
    }

    /// <summary>
    /// Replaces the contributors
    /// </summary>
    /// <param name="contributors">Accounts with their roles</param>
    public void SetContributors(
        IEnumerable<(Guid UserId, ContributorRole Role)> contributors)
    {
        var wanted = contributors.ToHashSet();
        var dropped = Contributors
            .Where(x => !wanted.Contains((x.UserId, x.Role)))
            .ToList();
        foreach (var contributor in dropped)
            Contributors.Remove(contributor);

        var held = Contributors
            .Select(x => (x.UserId, x.Role))
            .ToHashSet();
        var added = wanted
            .Where(x => !held.Contains(x))
            .ToList();
        foreach (var (userId, role) in added)
        {
            var contributor = ContentContributor.Create(
                Id,
                userId,
                role);
            Contributors.Add(contributor);
        }

        Touch();
    }

    /// <summary>
    /// Links a target once
    /// </summary>
    /// <param name="type">Kind of target</param>
    /// <param name="targetId">Target id</param>
    /// <returns>The relationship</returns>
    public ContentRelationship AddRelationship(
        RelationshipType type,
        Guid targetId)
    {
        if (Relationships.Any(x => x.Type == type && x.TargetId == targetId))
            throw ExceptionFactory.Duplicate("The content already links this target.");

        var relationship = ContentRelationship.Create(
            Id,
            type,
            targetId);
        Relationships.Add(relationship);
        Touch();

        return relationship;
    }

    /// <summary>
    /// Drops a link
    /// </summary>
    /// <param name="relationshipId">Relationship id</param>
    public void RemoveRelationship(Guid relationshipId)
    {
        var relationship = Relationships.FirstOrDefault(x => x.Id == relationshipId)
            ?? throw ExceptionFactory.EntityNotFound<ContentRelationship>(relationshipId);

        Relationships.Remove(relationship);
        Touch();
    }

    #endregion

    #region Product review

    // Reference to the reviewed product and its score

    /// <summary>
    /// Sets the reviewed product and its verdict
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="rating">Score</param>
    /// <param name="pros">Strong points</param>
    /// <param name="cons">Weak points</param>
    public void SetReview(
        Guid productId,
        decimal? rating,
        IEnumerable<string>? pros,
        IEnumerable<string>? cons)
    {
        EnsureNotArchived();

        var review = Review ?? ProductReview.Create(Id);
        review.Update(
            productId,
            rating,
            pros,
            cons);
        Review = review;
        Touch();
    }

    #endregion

    #region Deletion

    // Deletion hides the content; it is removed for good after the retention time

    /// <summary>
    /// Hides the content from every read
    /// </summary>
    public void MarkDeleted()
    {
        if (IsDeleted) return;

        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Brings deleted content back
    /// </summary>
    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
    }

    #endregion
}
