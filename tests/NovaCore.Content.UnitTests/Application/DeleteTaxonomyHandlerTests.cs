using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Application.Features.Taxonomies.Commands.DeleteTaxonomy;
using NovaCore.Content.Domain.Taxonomies;
using NovaCore.Content.Domain.Taxonomies.Enums;
using NovaCore.Content.Domain.ValueObjects;

namespace NovaCore.Content.UnitTests.Application;

public class DeleteTaxonomyHandlerTests
{
    private readonly ITaxonomyReadService _reads = Substitute.For<ITaxonomyReadService>();
    private readonly ITaxonomyWriteService _writes = Substitute.For<ITaxonomyWriteService>();
    private readonly Taxonomy _category = Taxonomy.Create(
        TaxonomyKind.Category,
        Slug.Create("phones"),
        "Phones");

    public DeleteTaxonomyHandlerTests()
    {
        _reads
            .FindAsync(_category.Id, Arg.Any<CancellationToken>())
            .Returns(_category);
    }

    [Fact]
    public async Task A_category_in_use_stays()
    {
        _reads
            .IsInUseAsync(_category.Id, Arg.Any<CancellationToken>())
            .Returns(true);

        await Should.ThrowAsync<ConflictException>(() => Delete(
            TaxonomyKind.Category));

        await _writes.DidNotReceiveWithAnyArgs().DeleteAsync(default);
    }

    [Fact]
    public async Task A_category_is_not_deleted_as_a_tag()
        => await Should.ThrowAsync<NotFoundException>(() => Delete(TaxonomyKind.Tag));

    private Task Delete(TaxonomyKind kind)
    {
        var handler = new DeleteTaxonomyHandler(_reads, _writes);
        var command = new DeleteTaxonomyCommand(_category.Id, kind);

        return handler.Handle(command);
    }
}
