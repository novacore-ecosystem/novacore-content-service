using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Content.Domain.Common;
using NovaCore.Content.Domain.ValueObjects;

namespace NovaCore.Content.UnitTests.Domain;

public class ValueObjectTests
{
    [Theory]
    [InlineData(" Hello-World ", "hello-world")]
    [InlineData("a1", "a1")]
    public void Slug_is_trimmed_and_lowercased(string value, string expected)
        => Slug.Create(value).Value.ShouldBe(expected);

    [Theory]
    [InlineData("")]
    [InlineData("two words")]
    [InlineData("-leading")]
    [InlineData("double--hyphen")]
    public void Slug_refuses_other_shapes(string value)
        => Should.Throw<InvalidArgumentException>(() => Slug.Create(value));

    [Theory]
    [InlineData("article", true)]
    [InlineData("product-review.v2", true)]
    [InlineData("has space", false)]
    public void Key_accepts_segments(string value, bool expected)
        => ContentKey.IsValid(value).ShouldBe(expected);

    [Theory]
    [InlineData("{\"blocks\":[]}", true)]
    [InlineData("[1]", false)]
    [InlineData("text", false)]
    [InlineData("", false)]
    public void Json_text_must_be_an_object(string value, bool expected)
        => JsonText.IsObject(value).ShouldBe(expected);
}
