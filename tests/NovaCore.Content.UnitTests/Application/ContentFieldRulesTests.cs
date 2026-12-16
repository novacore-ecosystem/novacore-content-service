using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Content.Application.Common;
using NovaCore.Content.Domain.ContentTypes;
using NovaCore.Content.Domain.ContentTypes.Enums;
using NovaCore.Content.Domain.ValueObjects;

namespace NovaCore.Content.UnitTests.Application;

public class ContentFieldRulesTests
{
    [Theory]
    [InlineData(ContentFieldType.Text, "\"a\"")]
    [InlineData(ContentFieldType.Number, "3")]
    [InlineData(ContentFieldType.Decimal, "3.5")]
    [InlineData(ContentFieldType.Boolean, "true")]
    [InlineData(ContentFieldType.Date, "\"2026-01-31\"")]
    [InlineData(ContentFieldType.Url, "\"https://example.com\"")]
    [InlineData(ContentFieldType.MultiAsset, "[\"a.png\"]")]
    public void A_value_of_the_field_type_is_accepted(
        ContentFieldType fieldType,
        string value)
    {
        var contentType = CreateType(fieldType);

        Should.NotThrow(() => ContentFieldRules.EnsureValid(
            contentType,
            $"{{\"extra\":{value}}}"));
    }

    [Theory]
    [InlineData(ContentFieldType.Text, "1")]
    [InlineData(ContentFieldType.Number, "3.5")]
    [InlineData(ContentFieldType.Boolean, "\"true\"")]
    [InlineData(ContentFieldType.Url, "\"ftp://example.com\"")]
    [InlineData(ContentFieldType.Reference, "\"abc\"")]
    [InlineData(ContentFieldType.MultiAsset, "[\"\"]")]
    public void A_value_of_another_type_is_rejected(
        ContentFieldType fieldType,
        string value)
    {
        var contentType = CreateType(fieldType);

        Should.Throw<BadRequestException>(() => ContentFieldRules.EnsureValid(
            contentType,
            $"{{\"extra\":{value}}}"));
    }

    [Fact]
    public void A_missing_required_field_is_rejected()
    {
        var contentType = CreateType(ContentFieldType.Text, isRequired: true);

        Should.Throw<BadRequestException>(() => ContentFieldRules.EnsureValid(
            contentType,
            "{}"));
    }

    [Fact]
    public void An_unknown_field_is_rejected()
    {
        var contentType = CreateType(ContentFieldType.Text);

        Should.Throw<BadRequestException>(() => ContentFieldRules.EnsureValid(
            contentType,
            "{\"other\":\"a\"}"));
    }

    private static ContentType CreateType(
        ContentFieldType fieldType,
        bool isRequired = false)
    {
        var contentType = ContentType.Create(
            ContentKey.Create("page"),
            "Page",
            description: null);
        contentType.AddField(
            ContentKey.Create("extra"),
            "Extra",
            description: null,
            fieldType,
            isRequired,
            displayOrder: 1);

        return contentType;
    }
}
