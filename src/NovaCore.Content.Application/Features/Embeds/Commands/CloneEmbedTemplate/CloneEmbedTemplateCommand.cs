namespace NovaCore.Content.Application.Features.Embeds.Commands.CloneEmbedTemplate;

public sealed record CloneEmbedTemplateCommand(
    Guid Id,
    string Code,
    string Name) : ICommand<Guid>;
