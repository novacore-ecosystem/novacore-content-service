namespace NovaCore.Content.Application.Features.Embeds.Commands.UpdateEmbedTemplate;

public sealed record UpdateEmbedTemplateCommand(
    Guid Id,
    string Name,
    string Settings) : ICommand;
