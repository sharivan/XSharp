using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

/// <summary>Load the authored pose origins and indexed colors during level precache only.</summary>
internal static class ToxicSeahorseAtlas
{
    internal const string Sheet = "X3.ToxicSeahorse";
    internal const string ShotPalette = Sheet + ".Liquid";

    private sealed record Art(string Game, int EventId, string RomSha1, int AssemblyId, int GraphicsId,
        int PaletteIndex, int[][] Palette, Frame[] Frames);
    private sealed record Frame(int Left, int Top, int Width, int Height, int OriginX, int OriginY);

    internal static void Precache(BaseEngine engine)
    {
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        Load("Body", "ToxicSeahorse", 0x92, 42);
        Load("Shot", "ToxicSeahorseProjectile", 0x93, 10);
        engine.PrecachePalette(ShotPalette, ToxicSeahorsePalette.LiquidColors());

        void Load(string sequenceName, string asset, int group, int count)
        {
            var assembly = typeof(ToxicSeahorseAtlas).Assembly;
            using var stream = assembly.GetManifestResourceStream($"{assembly.GetName().Name}.Assets.Enemies.{asset}.json")
                ?? throw new InvalidDataException($"Missing {asset} manifest.");
            var art = JsonSerializer.Deserialize<Art>(stream);
            if (art == null || art.Game != "x3" || art.EventId != ToxicSeahorseControl.EventId ||
                art.AssemblyId != group || art.GraphicsId != 0x99 || art.PaletteIndex != ToxicSeahorsePalette.Resource ||
                !string.Equals(art.RomSha1, "B226F7EC59283B05C1E276E2F433893F45027CAC", StringComparison.OrdinalIgnoreCase) ||
                art.Frames?.Length != count || art.Palette is not { Length: 16 } ||
                art.Palette.Any(c => c is not { Length: 4 } || c.Any(v => (uint)v > 255)))
                throw new InvalidDataException($"Invalid {asset} manifest.");

            // Both textures were exported against row 4. The shot uses row 5 only at draw time.
            if (group == 0x92)
            {
                var colors = art.Palette.Select(c => new Color(c[0], c[1], c[2], c[3])).ToArray();
                colors[0] = Color.Transparent;
                sheet.CurrentPalette = engine.PrecachePalette(Sheet, colors);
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
