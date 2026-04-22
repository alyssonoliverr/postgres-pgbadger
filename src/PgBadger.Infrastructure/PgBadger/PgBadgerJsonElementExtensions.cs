using System.Globalization;
using System.Text.Json;

namespace PgBadger.Infrastructure.PgBadger;

internal static class PgBadgerJsonElementExtensions
{
    public static JsonElement? GetPropertyOrNull(this JsonElement element, string propertyName)
    {
        return element.ValueKind == JsonValueKind.Object && element.TryGetProperty(propertyName, out var property)
            ? property
            : null;
    }

    public static JsonElement? GetObjectProperty(this JsonElement element, string propertyName)
    {
        var property = element.GetPropertyOrNull(propertyName);
        return property?.ValueKind == JsonValueKind.Object ? property : null;
    }

    public static long? GetInt64Property(this JsonElement element, string propertyName) =>
        element.GetPropertyOrNull(propertyName)?.GetInt64Value();

    public static double? GetDoubleProperty(this JsonElement element, string propertyName) =>
        element.GetPropertyOrNull(propertyName)?.GetDoubleValue();

    public static DateTime? GetDateTimeProperty(this JsonElement element, string propertyName) =>
        element.GetPropertyOrNull(propertyName)?.GetDateTimeValue();

    public static string? GetArrayString(this JsonElement element, int index) =>
        element.GetArrayItem(index)?.GetStringValue();

    public static double? GetArrayDouble(this JsonElement element, int index) =>
        element.GetArrayItem(index)?.GetDoubleValue();

    public static DateTime? GetArrayDateTime(this JsonElement element, int index) =>
        element.GetArrayItem(index)?.GetDateTimeValue();

    public static long? GetInt64Value(this JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Number when element.TryGetInt64(out var value) => value,
            JsonValueKind.String when long.TryParse(element.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var value) => value,
            _ => null
        };
    }

    public static double? GetDoubleValue(this JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Number when element.TryGetDouble(out var value) => value,
            JsonValueKind.String when double.TryParse(element.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var value) => value,
            _ => null
        };
    }

    public static string? GetStringValue(this JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.GetRawText(),
            JsonValueKind.True => bool.TrueString,
            JsonValueKind.False => bool.FalseString,
            _ => null
        };
    }

    public static DateTime? GetDateTimeValue(this JsonElement element)
    {
        return element.ValueKind == JsonValueKind.String
            && DateTime.TryParse(element.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var value)
                ? value
                : null;
    }

    private static JsonElement? GetArrayItem(this JsonElement element, int index)
    {
        if (element.ValueKind != JsonValueKind.Array || index < 0 || index >= element.GetArrayLength())
        {
            return null;
        }

        return element[index];
    }
}
