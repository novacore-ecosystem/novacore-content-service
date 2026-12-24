namespace NovaCore.Content.Application.Features.Embeds.Commands.SetDefaultEmbedTemplate;

public sealed class SetDefaultEmbedTemplateHandler(
    IEmbedTemplateWriteService writeService) : ICommandHandler<SetDefaultEmbedTemplateCommand>
{
    public async Task Handle(
        SetDefaultEmbedTemplateCommand request,
        CancellationToken ct = default)
    {
        await writeService.SetDefaultAsync(request.Id, ct);
    }
}
