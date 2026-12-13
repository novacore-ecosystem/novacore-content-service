using NovaCore.Content.Persistence.Engine;

namespace NovaCore.Content.Persistence.Contexts.Taxonomies.Repositories;

public sealed class TaxonomyRepo(ContentDbContext context)
    : ContentBaseRepository<Taxonomy>(context), ITaxonomyRepository
{
}
