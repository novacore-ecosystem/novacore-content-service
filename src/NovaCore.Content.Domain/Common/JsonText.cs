using System.Text.Json;

namespace NovaCore.Content.Domain.Common;

public static class JsonText
{
    /// <summary>
    /// Whether the text is a JSON object.
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>True for a JSON object</returns>
    public static bool IsObject(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        try
        {
            using var document = JsonDocument.Parse(value);

            return document.RootElement.ValueKind == JsonValueKind.Object;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
