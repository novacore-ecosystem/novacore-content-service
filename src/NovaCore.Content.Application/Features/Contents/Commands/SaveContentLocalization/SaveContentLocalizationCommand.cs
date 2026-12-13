namespace NovaCore.Content.Application.Features.Contents.Commands.SaveContentLocalization;

public sealed record SaveContentLocalizationCommand(
    Guid Id,
    Guid VersionId,
    LocalizedContent Text) : ICommand;
