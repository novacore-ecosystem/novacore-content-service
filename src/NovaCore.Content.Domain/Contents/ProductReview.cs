namespace NovaCore.Content.Domain.Contents;

public sealed class ProductReview : BaseEntity<Guid>, IAuditable
{
    /// <summary>Highest rating.</summary>
    public const decimal MaxRating = 10;
    /// <summary>Longest pro or con.</summary>
    public const int MaxPointLength = 500;

    /// <summary>Content item holding the review.</summary>
    public Guid ContentItemId { get; private set; }
    /// <summary>Reviewed product, owned by another service.</summary>
    public Guid ProductId { get; private set; }
    /// <summary>Editorial score, null when not scored.</summary>
    public decimal? Rating { get; private set; }
    /// <summary>Strong points.</summary>
    public List<string> Pros { get; private set; } = [];
    /// <summary>Weak points.</summary>
    public List<string> Cons { get; private set; } = [];

    private ProductReview()
    {
    }

    #region Verdict

    // Which product was reviewed and how it scored.

    /// <summary>
    /// Creates the verdict of a review.
    /// </summary>
    /// <param name="contentItemId">Content item id</param>
    /// <returns>The review, still without a product</returns>
    internal static ProductReview Create(Guid contentItemId)
    {
        return new ProductReview
        {
            Id = Guid.CreateVersion7(),
            ContentItemId = contentItemId,
        };
    }

    /// <summary>
    /// Replaces the verdict.
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="rating">Score</param>
    /// <param name="pros">Strong points</param>
    /// <param name="cons">Weak points</param>
    internal void Update(
        Guid productId,
        decimal? rating,
        IEnumerable<string>? pros,
        IEnumerable<string>? cons)
    {
        if (productId == Guid.Empty)
            throw ExceptionFactory.RequiredField("The product cannot be empty.");

        if (rating is < 0 or > MaxRating)
            throw ExceptionFactory.InvalidRange($"The rating must be between 0 and {MaxRating}.");

        ProductId = productId;
        Rating = rating is null
            ? null
            : Math.Round(rating.Value, 1);
        Pros = NormalizePoints(pros);
        Cons = NormalizePoints(cons);
    }

    /// <summary>
    /// Trims the points and drops blank ones.
    /// </summary>
    /// <param name="points">Points</param>
    /// <returns>The clean list</returns>
    private static List<string> NormalizePoints(IEnumerable<string>? points)
        => (points ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => Guard.Required(
                x,
                MaxPointLength,
                "Point"))
            .ToList();

    #endregion
}
