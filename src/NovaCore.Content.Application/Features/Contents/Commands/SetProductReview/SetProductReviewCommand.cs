using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.SetProductReview;

public sealed record SetProductReviewCommand(
    Guid Id,
    ReviewVerdict Verdict) : ICommand;
