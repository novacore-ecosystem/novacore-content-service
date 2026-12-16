using NovaCore.Content.Application.Common;
using NovaCore.Content.Domain.Taxonomies;
using NovaCore.Content.Domain.Taxonomies.Enums;
using NovaCore.Content.Domain.ValueObjects;

namespace NovaCore.Content.UnitTests.Application;

public class CategoryTreeTests
{
    private readonly Taxonomy _root = CreateCategory("root");
    private readonly Taxonomy _child;
    private readonly Taxonomy _leaf;

    public CategoryTreeTests()
    {
        _child = CreateCategory("child", _root.Id);
        _leaf = CreateCategory("leaf", _child.Id);
    }

    [Fact]
    public void A_category_cannot_move_under_its_own_branch()
        => CategoryTree.WouldLoop(
            [_root, _child, _leaf],
            _root.Id,
            _leaf.Id)
            .ShouldBeTrue();

    [Fact]
    public void A_category_can_move_up()
        => CategoryTree.WouldLoop(
            [_root, _child, _leaf],
            _leaf.Id,
            _root.Id)
            .ShouldBeFalse();

    [Fact]
    public void A_branch_holds_the_category_and_everything_below()
        => CategoryTree.SelfAndBelow([_root, _child, _leaf], _child.Id)
            .ShouldBe([_child.Id, _leaf.Id], ignoreOrder: true);

    private static Taxonomy CreateCategory(
        string slug,
        Guid? parentId = null)
        => Taxonomy.Create(
            TaxonomyKind.Category,
            Slug.Create(slug),
            slug,
            parentId: parentId);
}
