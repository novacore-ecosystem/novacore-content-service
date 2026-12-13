namespace NovaCore.Content.Application.Features.Contents.Commands.ScheduleContent;

public sealed record ScheduleContentCommand(
    Guid Id,
    Guid VersionId,
    DateTime ScheduledAt,
    DateTime? ExpiresAt) : ICommand;
