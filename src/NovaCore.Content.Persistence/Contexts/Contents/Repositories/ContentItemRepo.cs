using NovaCore.Content.Persistence.Engine;

namespace NovaCore.Content.Persistence.Contexts.Contents.Repositories;

public sealed class ContentItemRepo(ContentDbContext context)
    : ContentBaseRepository<ContentItem>(context), IContentItemRepository
{
}
