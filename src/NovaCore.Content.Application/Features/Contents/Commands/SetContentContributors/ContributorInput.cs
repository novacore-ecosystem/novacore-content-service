namespace NovaCore.Content.Application.Features.Contents.Commands.SetContentContributors;

public sealed record ContributorInput(
    Guid UserId,
    ContributorRole Role);
