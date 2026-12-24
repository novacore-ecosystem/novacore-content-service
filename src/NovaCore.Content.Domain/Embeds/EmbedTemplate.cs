using System.Text.Json;
using System.Text.RegularExpressions;

using NovaCore.Content.Domain.Embeds.Enums;

namespace NovaCore.Content.Domain.Embeds;

/// <summary>
/// Look and options of one embedded module, picked by a code on the embed address
/// </summary>
public sealed partial class EmbedTemplate : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest code</summary>
    public const int MaxCodeLength = 64;
    /// <summary>Longest name</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest settings text</summary>
    public const int MaxSettingsLength = 8000;

    /// <summary>Module the template styles</summary>
    public EmbedModule Module { get; private set; }
    /// <summary>Code on the embed address, unique per module</summary>
    public string Code { get; private set; } = string.Empty;
    /// <summary>Label shown to editors</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Colors, radius, font sizes and module options as a JSON object</summary>
    public string Settings { get; private set; } = "{}";
    /// <summary>Whether an unknown code falls back to this template</summary>
    public bool IsDefault { get; private set; }

    private EmbedTemplate()
    {
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9-]*$")]
    private static partial Regex CodePattern();

    /// <summary>
    /// Creates a template
    /// </summary>
    /// <param name="module">Module</param>
    /// <param name="code">Code</param>
    /// <param name="name">Name</param>
    /// <param name="settings">Settings as a JSON object</param>
    /// <returns>The template</returns>
    public static EmbedTemplate Create(
        EmbedModule module,
        string code,
        string name,
        string settings)
    {
        var template = new EmbedTemplate
        {
            Id = Guid.CreateVersion7(),
            Module = module,
            Code = NormalizeCode(code),
        };
        template.Update(name, settings);

        return template;
    }

    /// <summary>
    /// Replaces the name and settings
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="settings">Settings as a JSON object</param>
    public void Update(
        string name,
        string settings)
    {
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Settings = ValidateSettings(settings);
    }

    /// <summary>
    /// Makes a copy that is never the default
    /// </summary>
    /// <param name="code">Code of the copy</param>
    /// <param name="name">Name of the copy</param>
    /// <returns>The copy</returns>
    public EmbedTemplate Clone(
        string code,
        string name)
        => Create(
            Module,
            code,
            name,
            Settings);

    /// <summary>
    /// Marks the template as the fallback of its module
    /// </summary>
    public void MakeDefault() => IsDefault = true;

    /// <summary>
    /// Removes the fallback mark
    /// </summary>
    public void ClearDefault() => IsDefault = false;

    /// <summary>
    /// Checks the template can be deleted
    /// </summary>
    public void EnsureDeletable()
    {
        if (IsDefault)
            throw new InvalidStatusException("The default template cannot be deleted; pick another default first.");
    }

    /// <summary>
    /// Lowercases and checks a code
    /// </summary>
    /// <param name="code">Code</param>
    /// <returns>The normalized code</returns>
    public static string NormalizeCode(string code)
    {
        var value = Guard.Required(
            code,
            MaxCodeLength,
            "Code").ToLowerInvariant();
        if (!CodePattern().IsMatch(value))
            throw ExceptionFactory.InvalidFormat("Code allows letters, digits and dashes only.");

        return value;
    }

    private static string ValidateSettings(string settings)
    {
        var text = Guard.MaxLength(
            settings?.Trim() ?? string.Empty,
            MaxSettingsLength,
            "Settings");
        Guard.Json(text, "Settings");

        using var document = JsonDocument.Parse(text);
        if (document.RootElement.ValueKind != JsonValueKind.Object)
            throw ExceptionFactory.InvalidFormat("Settings must be a JSON object.");

        return text;
    }
}
