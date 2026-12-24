namespace NovaCore.Content.Application.Features.Embeds.DTOs;

public sealed record EmbedTemplateDto(
    Guid Id,
    EmbedModule Module,
    string Code,
    string Name,
    string Settings,
    bool IsDefault)
{
    public static EmbedTemplateDto From(EmbedTemplate template)
        => new(
            template.Id,
            template.Module,
            template.Code,
            template.Name,
            template.Settings,
            template.IsDefault);
}
