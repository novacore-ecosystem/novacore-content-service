namespace NovaCore.Content.Application.Features.Embeds.Commands.DeleteEmbedTemplate;

public sealed class DeleteEmbedTemplateHandler(
    IEmbedTemplateWriteService writeService) : ICommandHandler<DeleteEmbedTemplateCommand>
{
    public async Task Handle(
        DeleteEmbedTemplateCommand request,
        CancellationToken ct = default)
    {
        await writeService.DeleteAsync(request.Id, ct);
    }
}
