using NovaCore.Content.Domain.Embeds;
using NovaCore.Content.Domain.Embeds.Enums;

namespace NovaCore.Content.UnitTests.Domain;

public class EmbedTemplateTests
{
    private const string _settings = """{"primary":"#0a84ff","radius":12}""";

    [Fact]
    public void A_code_is_lowercased_and_limited_to_letters_digits_and_dashes()
    {
        var template = EmbedTemplate.Create(
            EmbedModule.Chat,
            " Summer-2026 ",
            "Summer",
            _settings);

        template.Code.ShouldBe("summer-2026");
        Should.Throw<DomainException>(() => EmbedTemplate.NormalizeCode("bad code"));
        Should.Throw<DomainException>(() => EmbedTemplate.NormalizeCode("-leading"));
    }

    [Fact]
    public void Settings_must_be_a_json_object()
    {
        Should.Throw<DomainException>(() => EmbedTemplate.Create(
            EmbedModule.Chat,
            "a",
            "A",
            "not json"));
        Should.Throw<DomainException>(() => EmbedTemplate.Create(
            EmbedModule.Chat,
            "a",
            "A",
            "[1,2]"));
    }

    [Fact]
    public void A_clone_keeps_module_and_settings_but_is_never_the_default()
    {
        var source = EmbedTemplate.Create(
            EmbedModule.Products,
            "grid",
            "Grid",
            _settings);
        source.MakeDefault();

        var copy = source.Clone("grid-2", "Grid copy");

        copy.Module.ShouldBe(EmbedModule.Products);
        copy.Settings.ShouldBe(source.Settings);
        copy.IsDefault.ShouldBeFalse();
        copy.Id.ShouldNotBe(source.Id);
    }

    [Fact]
    public void The_default_template_cannot_be_deleted()
    {
        var template = EmbedTemplate.Create(
            EmbedModule.Login,
            "main",
            "Main",
            _settings);
        template.MakeDefault();

        Should.Throw<InvalidStatusException>(() => template.EnsureDeletable());

        template.ClearDefault();
        Should.NotThrow(() => template.EnsureDeletable());
    }
}
