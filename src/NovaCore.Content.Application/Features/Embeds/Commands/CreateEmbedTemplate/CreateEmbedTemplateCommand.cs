namespace NovaCore.Content.Application.Features.Embeds.Commands.CreateEmbedTemplate;

public sealed record CreateEmbedTemplateCommand(
    EmbedModule Module,
    string Code,
    string Name,
    string Settings) : ICommand<Guid>;
