using System;
using System.IO;
using System.Text.Json;
using XSharp.Graphics;

namespace XSharp.Engine.Players;

internal class CapsuleAtlasMetadata
{
    public int Schema { get; set; }
    public string Game { get; set; }
    public int SpriteAssembly { get; set; }
    public int[][] Palette { get; set; }
    public Frame[] Frames { get; set; }

    internal sealed class Frame
    {
        public int Index { get; set; }
        public int Left { get; set; }
        public int Top { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int[] Origin { get; set; }
        public int[] MissingTiles { get; set; }
    }
}

/// <summary>Prepared capsule atlas loading shared by original-game content.
/// The caller supplies game, assembly and frame count; no ROM or other game package is required.</summary>
internal static class CapsuleAtlasPresentation
{
    internal static void Precache(BaseEngine engine, string name, string key, int assembly, int frameCount, bool player = false, string game = "X3", string category = "Capsules")
    {
        // Mixed armor/capsule profiles share the same prepared player poses.
        // More than one profile can request a sheet during level loading.
        if (engine.GetSpriteSheetByName(key) != null) return;
        string asset = category + "/" + game + "/" + name;
        using var source = engine.OpenAssetForPrecache(asset + ".json");
        var atlas = JsonSerializer.Deserialize<CapsuleAtlasMetadata>(source) ?? throw new InvalidDataException("Missing capsule atlas metadata.");
        Validate(atlas, assembly, frameCount, game);
        var colors = player ? (Color[])Entities.Player.PALETTE.Clone() :
            Array.ConvertAll(atlas.Palette, color => new Color(color[0], color[1], color[2], color[3]));
        colors[0] = Color.Transparent;
        var palette = engine.PrecachePalette(key, colors);
        var sheet = engine.CreateSpriteSheet(key, true, true);
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromAsset(asset + ".png");
        try
        {
            var sequence = sheet.AddFrameSquence("Original");
            foreach (var frame in atlas.Frames)
                sequence.AddFrame(frame.Origin[0], frame.Origin[1], frame.Left, frame.Top, frame.Width, frame.Height, 1, frame.Index == 0);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    internal static void Validate(CapsuleAtlasMetadata atlas, int assembly, int frameCount, string game = "X3")
    {
        if (atlas.Schema != 1 || atlas.Game != game || atlas.SpriteAssembly != assembly || atlas.Palette?.Length != 16 || atlas.Frames?.Length != frameCount)
            throw new InvalidDataException("Invalid capsule atlas identity.");
        foreach (var color in atlas.Palette)
            if (color?.Length != 4 || Array.Exists(color, component => component is < 0 or > 255))
                throw new InvalidDataException("Invalid capsule palette.");
        for (int index = 0; index < atlas.Frames.Length; index++)
        {
            var frame = atlas.Frames[index];
            if (frame == null || frame.Index != index || frame.Left is < 0 or > 8192 || frame.Top is < 0 or > 8192 ||
                frame.Width is < 1 or > 512 || frame.Height is < 1 or > 512 || frame.Origin?.Length != 2 ||
                Array.Exists(frame.Origin, origin => origin is < -512 or > 512) || frame.MissingTiles == null || frame.MissingTiles.Length != 0)
                throw new InvalidDataException("Invalid or unresolved capsule frame geometry.");
        }
    }
}
