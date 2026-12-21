using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

/// <summary>Load the authored pose origins and indexed colors during level precache only.</summary>
internal static class X3DynamicBossAtlas
{
    internal static void PrecacheFlash(BaseEngine engine, string name, ReadOnlySpan<byte> indices, ReadOnlySpan<Color> palette)
    {
        if (indices.Length != palette.Length - 1) throw new InvalidDataException($"Invalid flash mapping for {name}.");
        var colors = palette.ToArray();
        for (int i = 0; i < indices.Length; i++)
            if (indices[i] != 0)
                colors[i + 1] = XSharp.Engine.Entities.Enemies.Enemy.FLASHING_PALETTE[indices[i]];
        engine.PrecachePalette(name + ".Hit", colors);
    }

    private sealed record Art(string Game, int EventId, string RomSha1, int AssemblyId, int GraphicsId,
        int PaletteIndex, int[][] Palette, Frame[] Frames);
    private sealed record Frame(int Left, int Top, int Width, int Height, int OriginX, int OriginY);

    internal static void Precache(BaseEngine engine, string name, string body, int eventId,
        int graphics, int palette, int bodyGroup, int poses, int shots, string? fixedRow = null)
    {
        var sheet = engine.CreateSpriteSheet(name, true, true);
        Load("Body", body, bodyGroup, poses);
        // Crawfish reuses its body assembly for the detachable claw and volley.
        if (shots != 0)
            Load("Shot", body + "Projectile", bodyGroup + 1, shots);

        void Load(string sequenceName, string asset, int group, int count)
        {
            var assembly = typeof(X3DynamicBossAtlas).Assembly;
            using var stream = assembly.GetManifestResourceStream($"{assembly.GetName().Name}.Assets.Enemies.{asset}.json")
                ?? throw new InvalidDataException($"Missing {asset} manifest.");
            var art = JsonSerializer.Deserialize<Art>(stream);
            if (art == null || art.Game != "x3" || art.EventId != eventId ||
                art.AssemblyId != group || art.GraphicsId != graphics || art.PaletteIndex != palette ||
                !string.Equals(art.RomSha1, "B226F7EC59283B05C1E276E2F433893F45027CAC", StringComparison.OrdinalIgnoreCase) ||
                art.Frames?.Length != count || art.Palette is not { Length: 16 } ||
                art.Palette.Any(c => c is not { Length: 4 } || c.Any(v => (uint)v > 255)))
                throw new InvalidDataException($"Invalid {asset} manifest.");

            // Both textures were exported against row 4. The shot uses row 5 only at draw time.
            if (group == bodyGroup)
            {
                var colors = art.Palette.Select(c => new Color(c[0], c[1], c[2], c[3])).ToArray();
                colors[0] = Color.Transparent;
                sheet.CurrentPalette = engine.PrecachePalette(name, colors);
                if (fixedRow != null) engine.PrecachePalette(fixedRow, colors);
            }
            var sequence = sheet.AddFrameSquence(sequenceName);
            sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(assembly, $"Enemies.{asset}.png");
            try
            {
                foreach (var cut in art.Frames)
                    sequence.AddFrame(cut.OriginX, cut.OriginY, cut.Left, cut.Top, cut.Width, cut.Height, 1);
            }
            finally
            {
                sheet.ReleaseCurrentTexture();
            }
        }
    }
}
