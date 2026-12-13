namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record ProductReviewDto(
    Guid ProductId,
    decimal? Rating,
    string[] Pros,
    string[] Cons)
{
    /// <summary>
    /// Maps a verdict.
    /// </summary>
    /// <param name="review">Verdict</param>
    /// <returns>The DTO</returns>
    public static ProductReviewDto From(ProductReview review)
        => new(
            review.ProductId,
            review.Rating,
            [.. review.Pros],
            [.. review.Cons]);
}
