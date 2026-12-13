using NovaCore.Content.Persistence.Engine;

namespace NovaCore.Content.Persistence.Contexts.ContentTypes.Repositories;

public sealed class ContentTypeRepo(ContentDbContext context)
    : ContentBaseRepository<ContentType>(context), IContentTypeRepository
{
}
