namespace NovaCore.Content.Application.Features.Embeds.Commands.CloneEmbedTemplate;

public sealed class CloneEmbedTemplateHandler(
    IEmbedTemplateReadService readService,
    IEmbedTemplateWriteService writeService) : ICommandHandler<CloneEmbedTemplateCommand, Guid>
{
    public async Task<Guid> Handle(
        CloneEmbedTemplateCommand request,
        CancellationToken ct = default)
    {
        var source = await readService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(EmbedTemplate), request.Id);

        var code = EmbedTemplate.NormalizeCode(request.Code);
        var taken = await readService.FindByCodeAsync(
            source.Module,
            code,
            ct);
        if (taken is not null)
            throw new ConflictException($"The code '{code}' is already used.");

        var copy = source.Clone(code, request.Name);
        await writeService.AddAsync(copy, ct);

        return copy.Id;
    }
}
