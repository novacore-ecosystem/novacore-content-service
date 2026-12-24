using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Content.Application.Abstractions.Persistence.Embeds;
using NovaCore.Content.Application.Features.Embeds.Commands.CreateEmbedTemplate;
using NovaCore.Content.Application.Features.Embeds.Queries.GetPublicEmbedTemplate;
using NovaCore.Content.Domain.Embeds;
using NovaCore.Content.Domain.Embeds.Enums;

namespace NovaCore.Content.UnitTests.Application;

public class EmbedTemplateHandlerTests
{
    private const string _settings = """{"primary":"#0a84ff"}""";
    private readonly IEmbedTemplateReadService _reads = Substitute.For<IEmbedTemplateReadService>();
    private readonly IEmbedTemplateWriteService _writes = Substitute.For<IEmbedTemplateWriteService>();

    [Fact]
    public async Task A_known_code_returns_its_own_template()
    {
        var template = EmbedTemplate.Create(
            EmbedModule.Chat,
            "summer",
            "Summer",
            _settings);
        _reads.FindByCodeAsync(EmbedModule.Chat, "summer", Arg.Any<CancellationToken>())
            .Returns(template);
        var handler = new GetPublicEmbedTemplateHandler(_reads);

        var result = await handler.Handle(new GetPublicEmbedTemplateQuery(EmbedModule.Chat, "summer"));

        result.Code.ShouldBe("summer");
        result.IsFallback.ShouldBeFalse();
    }

    [Fact]
    public async Task A_wrong_code_falls_back_to_the_default_template()
    {
        var fallback = EmbedTemplate.Create(
            EmbedModule.Chat,
            "main",
            "Main",
            _settings);
        _reads.FindDefaultAsync(EmbedModule.Chat, Arg.Any<CancellationToken>())
            .Returns(fallback);
        var handler = new GetPublicEmbedTemplateHandler(_reads);

        var result = await handler.Handle(new GetPublicEmbedTemplateQuery(EmbedModule.Chat, "nope"));

        result.Code.ShouldBe("main");
        result.IsFallback.ShouldBeTrue();
    }

    [Fact]
    public async Task A_module_without_any_template_is_not_found()
    {
        var handler = new GetPublicEmbedTemplateHandler(_reads);

        await Should.ThrowAsync<NotFoundException>(
            () => handler.Handle(new GetPublicEmbedTemplateQuery(EmbedModule.Login, null)));
    }

    [Fact]
    public async Task A_code_already_used_in_the_module_is_refused()
    {
        var existing = EmbedTemplate.Create(
            EmbedModule.Chat,
            "summer",
            "Summer",
            _settings);
        _reads.FindByCodeAsync(EmbedModule.Chat, "summer", Arg.Any<CancellationToken>())
            .Returns(existing);
        var handler = new CreateEmbedTemplateHandler(_reads, _writes);

        await Should.ThrowAsync<ConflictException>(() => handler.Handle(new CreateEmbedTemplateCommand(
            EmbedModule.Chat,
            "Summer",
            "Again",
            _settings)));
        await _writes.DidNotReceiveWithAnyArgs().AddAsync(default!);
    }
}
