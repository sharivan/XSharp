using System;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal static (NativeObjectArt.Group Burst, NativeObjectArt.Group Smoke, Color[] Colors)
        ReadDefeatEffects(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        // $D000 is tile $80 within the common OBJ page, not index zero.
        var tiles = new byte[8192];
        stream.ReadExactly(tiles.AsSpan(4096));
        var burst = NativeObjectArt.ReadGroup(reader, "Explosion", 9, tiles, colors);
        var smoke = NativeObjectArt.ReadGroup(reader, "Smoke", 6, tiles, colors);
        var palette = Array.ConvertAll(colors, Color.FromBgra);
        palette[0] = Color.Transparent;
        return (burst, smoke, palette);
    }

    internal string DefeatEffectSheet => CurrentGame switch
    {
        OriginalGame.X2 => "X2DefeatEffects",
        OriginalGame.X3 => "X3DefeatEffects",
        _ => null
    };

    private void PrepareNativeDefeatEffects()
    {
        if (DefeatEffectSheet is not { } name || GetSpriteSheetByName(name) != null) return;
        string path = $"Objects/{CurrentGame}/{name}.bin";
        if (!AssetExistsForPrecache(path)) return;
        using var stream = OpenAssetForPrecache(path);
        var (burst, smoke, colors) = ReadDefeatEffects(stream);
        var sheet = CreateSpriteSheet(name, true, true);
        sheet.CurrentPalette = PrecachePalette(name, colors);
        // $2F:A982 / $3F:8598 and $2F:C69B / $3F:A98E. Smoke advances
        // on entry, then holds its final image until its velocity expires.
        UploadObjectGroup(sheet, burst, [1, 2, 3, 3, 3, 3, 3, 2, 2]);
        UploadObjectGroup(sheet, smoke, [5, 5, 5, 3, 3, 3]);
    }
}
