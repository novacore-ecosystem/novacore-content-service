using System.Text.Json;

namespace NovaCore.Content.Application.Common;

public static class ContentFieldRules
{
    /// <summary>
    /// Refuses field values that do not fit the fields of the type
    /// </summary>
    /// <param name="contentType">Content type</param>
    /// <param name="fields">Values as a JSON object</param>
    public static void EnsureValid(
        ContentType contentType,
        string? fields)
    {
        var values = Read(fields);
        var definitions = contentType.Fields.ToDictionary(x => x.Key.Value);

        var unknown = values.Keys.FirstOrDefault(x => !definitions.ContainsKey(x));
        if (unknown is not null)
            throw new BadRequestException($"The type '{contentType.Key}' has no field '{unknown}'.");

        foreach (var (key, definition) in definitions)
        {
            var isFilled = values.TryGetValue(
                key,
                out var value) && value.ValueKind != JsonValueKind.Null;
            if (!isFilled && definition.IsRequired)
                throw new BadRequestException($"The field '{key}' is required.");

            if (isFilled && !Fits(definition.FieldType, value))
                throw new BadRequestException($"The field '{key}' is not a valid {definition.FieldType}.");
        }
    }

    /// <summary>
    /// Splits the object into its values
    /// </summary>
    /// <param name="fields">Values as a JSON object</param>
    /// <returns>Values by key</returns>
    private static Dictionary<string, JsonElement> Read(string? fields)
    {
        if (string.IsNullOrWhiteSpace(fields))
            return [];

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(fields) ?? [];
        }
        catch (JsonException)
        {
            throw new BadRequestException("Fields must be a JSON object.");
        }
    }

    /// <summary>
    /// Whether a value matches the kind of its field
    /// </summary>
    /// <param name="fieldType">Kind of value</param>
    /// <param name="value">Value</param>
    /// <returns>True when it matches</returns>
    private static bool Fits(
        ContentFieldType fieldType,
        JsonElement value)
        => fieldType switch
        {
            ContentFieldType.Text or ContentFieldType.LongText => IsText(value),
            ContentFieldType.RichText => IsText(value) || value.ValueKind == JsonValueKind.Object,
            ContentFieldType.Number => value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out _),
            ContentFieldType.Decimal => value.ValueKind == JsonValueKind.Number,
            ContentFieldType.Boolean => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
            ContentFieldType.Date => IsText(value) && DateOnly.TryParse(
                value.GetString(),
                out _),
            ContentFieldType.DateTime => IsText(value) && value.TryGetDateTimeOffset(out _),
            ContentFieldType.Url => IsHttpUrl(value),
            ContentFieldType.Reference => IsId(value),
            ContentFieldType.MultiReference => IsListOf(value, IsId),
            ContentFieldType.Asset => IsFilledText(value),
            ContentFieldType.MultiAsset => IsListOf(value, IsFilledText),
            _ => true,
        };

    /// <summary>
    /// Whether the value is a text
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>True for a text</returns>
    private static bool IsText(
        JsonElement value) => value.ValueKind == JsonValueKind.String;

    /// <summary>
    /// Whether the value is a text with something in it
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>True for a filled text</returns>
    private static bool IsFilledText(
        JsonElement value) => IsText(value) && !string.IsNullOrWhiteSpace(value.GetString());

    /// <summary>
    /// Whether the value is an id
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>True for an id</returns>
    private static bool IsId(
        JsonElement value) => IsText(value) && value.TryGetGuid(out _);

    /// <summary>
    /// Whether the value is a web address
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>True for an http or https address</returns>
    private static bool IsHttpUrl(JsonElement value)
        => IsText(value)
            && Uri.TryCreate(
                value.GetString(),
                UriKind.Absolute,
                out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    /// <summary>
    /// Whether the value is a list whose items all match
    /// </summary>
    /// <param name="value">Value</param>
    /// <param name="matches">Check of one item</param>
    /// <returns>True when every item matches</returns>
    private static bool IsListOf(
        JsonElement value,
        Func<JsonElement, bool> matches)
        => value.ValueKind == JsonValueKind.Array && value
            .EnumerateArray()
            .All(matches);
}
