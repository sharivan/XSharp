using System.Text.Json;

namespace XSharp.Engine.IO;

/// <summary>Imported resource selectors. IDs are authoring metadata, never ROM pointers.</summary>
public readonly record struct LevelResourceState(int ObjectTile, int BackgroundTile, int Palette)
{
    public string Key => $"{ObjectTile}-{BackgroundTile}-{Palette}";
    internal static LevelResourceState Read(JsonElement value)
    {
        return new(
        value.TryGetProperty("objectTile", out var obj) ? obj.GetInt32() : 0,
        value.TryGetProperty("backgroundTile", out var tile) ? tile.GetInt32() : 0,
        value.TryGetProperty("palette", out var pal) ? pal.GetInt32() : 0);
    }
}
