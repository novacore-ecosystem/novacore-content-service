namespace NovaCore.Content.Application.Features.Contents.Commands.SetContentContributors;

public sealed record SetContentContributorsCommand(
    Guid Id,
    ContributorInput[] Contributors) : ICommand;
