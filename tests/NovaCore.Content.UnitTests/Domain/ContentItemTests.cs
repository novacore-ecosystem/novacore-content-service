using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Content.Domain.Contents;
using NovaCore.Content.Domain.Contents.Enums;
using NovaCore.Content.Domain.Contents.ValueObjects;
using NovaCore.Content.Domain.ValueObjects;

namespace NovaCore.Content.UnitTests.Domain;

public class ContentItemTests
{
    private static readonly DateTime _now = new(
        2026,
        1,
        10,
        8,
        0,
        0,
        DateTimeKind.Utc);

    [Fact]
    public void New_content_is_a_draft_with_one_version_and_its_author()
    {
        var item = CreateItem();

        item.Status.ShouldBe(ContentStatus.Draft);
        item.Versions.Single().Id.ShouldBe(item.CurrentVersionId);
        item.Contributors.Single().Role.ShouldBe(ContributorRole.Author);
    }

    [Fact]
    public void Publishing_makes_the_version_live_and_freezes_it()
    {
        var item = CreateItem();

        item.Publish(item.CurrentVersionId, _now);

        item.Status.ShouldBe(ContentStatus.Published);
        item.PublishedVersionId.ShouldBe(item.CurrentVersionId);
        Should.Throw<InvalidStatusException>(() => item.SaveLocalization(
            item.CurrentVersionId,
            Text("New")));
    }

    [Fact]
    public void A_new_version_copies_the_text_and_leaves_the_live_one()
    {
        var item = CreateItem();
        item.Publish(item.CurrentVersionId, _now);
        var live = item.CurrentVersionId;

        var version = item.CreateVersion(Guid.CreateVersion7());

        version.Number.ShouldBe(2);
        version.Localizations.Single().Title.ShouldBe("Title");
        item.PublishedVersionId.ShouldBe(live);
    }

    [Fact]
    public void Publishing_a_newer_version_ends_the_older_release()
    {
        var item = CreateItem();
        item.Publish(item.CurrentVersionId, _now);
        var version = item.CreateVersion(Guid.CreateVersion7());

        item.Publish(version.Id, _now.AddHours(1));

        item.Publications
            .Count(x => x.Status == PublicationStatus.Published)
            .ShouldBe(1);
        item.PublishedVersionId.ShouldBe(version.Id);
    }

    [Fact]
    public void A_version_in_review_cannot_be_published()
    {
        var item = CreateItem();
        item.SubmitVersion(item.CurrentVersionId);

        Should.Throw<InvalidStatusException>(() => item.Publish(
            item.CurrentVersionId,
            _now));
    }

    [Fact]
    public void A_scheduled_release_goes_live_only_when_due()
    {
        var item = CreateItem();
        item.Schedule(
            item.CurrentVersionId,
            _now.AddHours(1),
            expiresAt: null,
            _now);

        item.PublishDue(_now).ShouldBeFalse();
        item.PublishDue(_now.AddHours(2)).ShouldBeTrue();

        item.Status.ShouldBe(ContentStatus.Published);
    }

    [Fact]
    public void A_release_ends_at_its_expiry()
    {
        var item = CreateItem();
        item.Publish(
            item.CurrentVersionId,
            _now,
            _now.AddDays(1));

        item.ExpireDue(_now.AddDays(2)).ShouldBeTrue();

        item.Status.ShouldBe(ContentStatus.Unpublished);
        item.PublishedVersionId.ShouldBeNull();
    }

    [Fact]
    public void Published_content_is_unpublished_before_archiving()
    {
        var item = CreateItem();
        item.Publish(item.CurrentVersionId, _now);

        Should.Throw<InvalidStatusException>(() => item.Archive(_now));
        item.Unpublish(_now);
        item.Archive(_now);

        Should.Throw<InvalidStatusException>(() => item.CreateVersion(
            Guid.CreateVersion7()));
    }

    [Fact]
    public void Terms_are_replaced_as_a_set()
    {
        var item = CreateItem();
        var kept = Guid.CreateVersion7();
        item.SetTaxonomies([kept, Guid.CreateVersion7()]);

        item.SetTaxonomies([kept, kept]);

        item.Taxonomies.Single().TaxonomyId.ShouldBe(kept);
    }

    [Fact]
    public void A_target_is_linked_once()
    {
        var item = CreateItem();
        var target = Guid.CreateVersion7();
        item.AddRelationship(RelationshipType.RelatedContent, target);

        Should.Throw<BusinessRuleException>(() => item.AddRelationship(
            RelationshipType.RelatedContent,
            target));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    public void The_body_is_a_json_object(string body)
        => Should.Throw<InvalidArgumentException>(() => CreateItem(body));

    private static ContentItem CreateItem(string body = "{}")
        => ContentItem.Create(
            Guid.CreateVersion7(),
            Slug.Create("hello"),
            Guid.CreateVersion7(),
            ContentVisibility.Public,
            Text("Title", body));

    private static LocalizedContent Text(
        string title,
        string body = "{}")
        => new(
            "en",
            title,
            Summary: null,
            body);
}
