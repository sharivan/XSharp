using System;
using System.Collections.Generic;
using System.Text.Json;
namespace XSharp.Engine.Levels;

/// <summary>Reviewed import presets shared by the console exporter, legacy
/// compatibility adapter and regeneration hooks. No engine host or ROM reader.</summary>
public static class NativeBreakableCatalog
{
    private static readonly JsonDocument document = Read();
    private static JsonDocument Read()
    {
        using var stream = typeof(NativeBreakableCatalog).Assembly.GetManifestResourceStream("XSharp.Native.X2Breakables.json")
            ?? throw new InvalidOperationException("Missing native breakable import rules.");
        return JsonDocument.Parse(stream);
    }
    public static string SourceSha1 => document.RootElement.GetProperty("sourceSha1").GetString();
    /// <summary>Source variants are translated here, at the import boundary;
    /// authored/runtime entities receive only meaningful behavior properties.</summary>
    public static IReadOnlyDictionary<string, JsonElement> GetX2Properties(int actor, int variant)
    {
        var result = new Dictionary<string, JsonElement>();
        foreach (var profile in document.RootElement.GetProperty("profiles").EnumerateArray())
        {
            if (profile.GetProperty("actor").GetInt32() != actor) continue;
            foreach (var property in profile.GetProperty("properties").EnumerateObject())
                result[property.Name] = property.Value;
            if (profile.TryGetProperty("variants", out var variants))
            {
                if (!variants.TryGetProperty(variant.ToString(System.Globalization.CultureInfo.InvariantCulture), out var overrides))
                    throw new InvalidOperationException("Unreviewed native breakable variant: " + variant);
                foreach (var property in overrides.EnumerateObject()) result[property.Name] = property.Value;
            }
            break;
        }
        return result;
    }
    public static bool TryGetX2(int actor, out JsonElement properties)
    {
        foreach (var profile in document.RootElement.GetProperty("profiles").EnumerateArray())
            if (profile.GetProperty("actor").GetInt32() == actor) { properties = profile.GetProperty("properties"); return true; }
        properties = default; return false;
    }
    public static object PropertyValue(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Number => value.GetInt32(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Object => value.Clone(),
        _ => throw new InvalidOperationException("Unsupported native breakable property value.")
    };
}
