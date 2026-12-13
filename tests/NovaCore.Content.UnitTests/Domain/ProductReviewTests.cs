using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Content.Domain.Contents;
using NovaCore.Content.Domain.Contents.Enums;
using NovaCore.Content.Domain.Contents.ValueObjects;
using NovaCore.Content.Domain.ValueObjects;

namespace NovaCore.Content.UnitTests.Domain;

public class ProductReviewTests
{
    [Fact]
    public void The_verdict_is_rounded_and_cleaned()
    {
        var item = CreateItem();

        item.SetReview(
            Guid.CreateVersion7(),
            8.25m,
            [" Fast ", " "],
            cons: null);

        item.Review!.Rating.ShouldBe(8.2m);
        item.Review.Pros.ShouldBe(["Fast"]);
        item.Review.Cons.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(11)]
    public void The_rating_stays_in_range(int rating)
        => Should.Throw<InvalidArgumentException>(() => CreateItem().SetReview(
            Guid.CreateVersion7(),
            rating,
            pros: null,
            cons: null));

    private static ContentItem CreateItem()
    {
        var text = new LocalizedContent(
            "en",
            "Title",
            Summary: null,
            "{}");

        return ContentItem.Create(
            Guid.CreateVersion7(),
            Slug.Create("phone-review"),
            Guid.CreateVersion7(),
            ContentVisibility.Public,
            text);
    }
}
