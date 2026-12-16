using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Content.Domain.ContentTypes;
using NovaCore.Content.Domain.ContentTypes.Enums;
using NovaCore.Content.Domain.ValueObjects;

namespace NovaCore.Content.UnitTests.Domain;

public class ContentTypeTests
{
    [Fact]
    public void Adding_a_field_raises_the_schema_version()
    {
        var contentType = CreateType();

        AddSubtitle(contentType);

        contentType.SchemaVersion.ShouldBe(2);
        contentType.Fields.Count.ShouldBe(1);
    }

    [Fact]
    public void A_field_key_is_used_once()
    {
        var contentType = CreateType();
        AddSubtitle(contentType);

        Should.Throw<BusinessRuleException>(() => AddSubtitle(contentType));
    }

    [Fact]
    public void A_missing_field_cannot_be_removed()
        => Should.Throw<EntityNotFoundException>(() => CreateType()
            .RemoveField(Guid.CreateVersion7()));

    [Fact]
    public void A_system_type_stays_active()
    {
        var contentType = CreateType(isSystem: true);

        Should.Throw<InvalidStateException>(contentType.Deactivate);

        contentType.Status.ShouldBe(ContentTypeStatus.Active);
    }

    private static ContentType CreateType(bool isSystem = false)
        => ContentType.Create(
            ContentKey.Create("news"),
            "News",
            description: null,
            isSystem);

    private static void AddSubtitle(ContentType contentType)
        => contentType.AddField(
            ContentKey.Create("subtitle"),
            "Subtitle",
            description: null,
            ContentFieldType.Text,
            isRequired: false,
            displayOrder: 0);
}
