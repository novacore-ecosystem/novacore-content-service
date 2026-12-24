namespace NovaCore.Content.Persistence.Contexts.Embeds.Repositories;

public sealed class EmbedTemplateRepo(ContentDbContext context)
    : ContentBaseRepository<EmbedTemplate>(context), IEmbedTemplateRepository
{
}
