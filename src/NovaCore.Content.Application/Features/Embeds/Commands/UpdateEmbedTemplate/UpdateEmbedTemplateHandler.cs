namespace NovaCore.Content.Application.Features.Embeds.Commands.UpdateEmbedTemplate;

public sealed class UpdateEmbedTemplateHandler(
    IEmbedTemplateWriteService writeService) : ICommandHandler<UpdateEmbedTemplateCommand>
{
    public async Task Handle(
        UpdateEmbedTemplateCommand request,
        CancellationToken ct = default)
    {
        await writeService.UpdateAsync(
            request.Id,
            request.Name,
            request.Settings,
            ct);
    }
}
