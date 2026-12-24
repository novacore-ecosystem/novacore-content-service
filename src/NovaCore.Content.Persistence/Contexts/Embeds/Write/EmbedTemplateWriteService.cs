using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Content.Application.Abstractions.Persistence.Embeds;
using NovaCore.Content.Persistence.Contexts.Embeds.Repositories;

namespace NovaCore.Content.Persistence.Contexts.Embeds.Write;

public sealed class EmbedTemplateWriteService(
    ContentDbContext context,
    IEmbedTemplateRepository repository,
    IUnitOfWork unitOfWork) : IEmbedTemplateWriteService, IPersistenceService
{
    public async Task AddAsync(
        EmbedTemplate template,
        CancellationToken ct = default)
    {
        var hasDefault = await context.EmbedTemplates.AnyAsync(
            x => x.Module == template.Module && x.IsDefault,
            ct);
        if (!hasDefault)
            template.MakeDefault();

        await repository.AddAsync(template, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(
        Guid id,
        string name,
        string settings,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            template => template.Update(name, settings),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetDefaultAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var template = await context.EmbedTemplates.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(nameof(EmbedTemplate), id);
        var current = await context.EmbedTemplates
            .Where(x => x.Module == template.Module && x.IsDefault && x.Id != id)
            .ToListAsync(ct);
        foreach (var item in current)
            item.ClearDefault();

        // The old mark is saved first so the one-default-per-module index never sees two
        await context.SaveChangesAsync(ct);
        template.MakeDefault();
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var template = await context.EmbedTemplates.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(nameof(EmbedTemplate), id);
        template.EnsureDeletable();

        context.EmbedTemplates.Remove(template);
        await context.SaveChangesAsync(ct);
    }
}
