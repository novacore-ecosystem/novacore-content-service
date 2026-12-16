using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Content.Domain.Taxonomies;
using NovaCore.Content.Domain.Taxonomies.Enums;
using NovaCore.Content.Domain.ValueObjects;

namespace NovaCore.Content.UnitTests.Domain;

public class TaxonomyTests
{
    [Fact]
    public void A_category_can_sit_under_another()
    {
        var parentId = Guid.CreateVersion7();

        var category = CreateTaxonomy(TaxonomyKind.Category, parentId);

        category.ParentId.ShouldBe(parentId);
        category.IsActive.ShouldBeTrue();
    }

    [Fact]
    public void A_tag_has_no_parent()
        => Should.Throw<InvalidStateException>(() => CreateTaxonomy(
            TaxonomyKind.Tag,
            Guid.CreateVersion7()));

    [Fact]
    public void A_category_is_not_its_own_parent()
    {
        var category = CreateTaxonomy(TaxonomyKind.Category);

        Should.Throw<InvalidStateException>(() => category.MoveUnder(category.Id));
    }

    private static Taxonomy CreateTaxonomy(
        TaxonomyKind kind,
        Guid? parentId = null)
        => Taxonomy.Create(
            kind,
            Slug.Create("phones"),
            "Phones",
            parentId: parentId);
}
