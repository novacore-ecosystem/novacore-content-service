namespace NovaCore.Content.Application.Features.Embeds.Commands.CreateEmbedTemplate;

public sealed class CreateEmbedTemplateHandler(
    IEmbedTemplateReadService readService,
    IEmbedTemplateWriteService writeService) : ICommandHandler<CreateEmbedTemplateCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateEmbedTemplateCommand request,
        CancellationToken ct = default)
    {
        var code = EmbedTemplate.NormalizeCode(request.Code);
        var taken = await readService.FindByCodeAsync(
            request.Module,
            code,
            ct);
        if (taken is not null)
            throw new ConflictException($"The code '{code}' is already used.");

        var template = EmbedTemplate.Create(
            request.Module,
            code,
            request.Name,
            request.Settings);
        await writeService.AddAsync(template, ct);

        return template.Id;
    }
}
