using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

using NovaCore.Content.Domain.Contents;
using NovaCore.Content.Persistence.Engine;

namespace NovaCore.Content.UnitTests.Persistence;

public class ModelTests
{
    [Theory]
    [InlineData("content_types")]
    [InlineData("content_field_definitions")]
    [InlineData("taxonomies")]
    [InlineData("content_items")]
    [InlineData("content_versions")]
    [InlineData("content_localizations")]
    [InlineData("content_publications")]
    [InlineData("content_contributors")]
    [InlineData("content_relationships")]
    [InlineData("content_taxonomy_assignments")]
    [InlineData("product_reviews")]
    public void Every_table_is_mapped(string table)
    {
        var tables = BuildModel()
            .GetEntityTypes()
            .Select(x => x.GetTableName())
            .ToList();

        tables.ShouldContain(table);
    }

    [Fact]
    public void Deleted_content_is_filtered_out()
    {
        var entity = BuildModel().FindEntityType(typeof(ContentItem))!;

        entity.GetDeclaredQueryFilters().ShouldNotBeEmpty();
    }

    private static IModel BuildModel()
    {
        using var context = new ContentDbContextFactory().CreateDbContext([]);

        return context.Model;
    }
}
