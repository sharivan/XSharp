using System.Buffers.Binary;

using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X1;

internal static class MandrillAtlas
{
    internal const string Sheet = "X1.SparkMandrill";
    internal const string IcePalette = Sheet + ".Ice";

    internal const string ReleasePalette = Sheet + ".Release";
    internal const string SparkPalette = Sheet + ".Spark";

    internal const int Scripts = 0xAFDE6B;

    internal static int Read(int address, bool single)
    {
        var data = MandrillArt.Scripts[(address - Scripts)..];
        return single ? data[0] : BinaryPrimitives.ReadUInt16LittleEndian(data);
    }

    // The second row recolors the same indexed texture as the body.
    internal static Color[] Palette(int row)
    {
        var colors = new Color[16];
        colors[0] = Color.Transparent;
        for (int i = 1; i < colors.Length; i++)
        {
            int bgr = BinaryPrimitives.ReadUInt16LittleEndian(MandrillArt.Palettes[(32 * row + 2 * i)..]);
            colors[i] = new Color((bgr & 31) * 8, ((bgr >> 5) & 31) * 8, ((bgr >> 10) & 31) * 8, 255);
        }
        return colors;
    }

    internal static void Precache(BaseEngine engine)
    {
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, Palette(0));
        engine.PrecachePalette(IcePalette, Palette(1));
        engine.PrecachePalette(SparkPalette, Palette(2));
        // OBJ 7. The four-tick release recolors the body independently
        // of the two sparks (OBJ 6). Keep the unchanged white highlight.
        engine.PrecachePalette(ReleasePalette, new Color[]
        {
            Color.Transparent, new(248, 200, 248), new(232, 80, 160), new(208, 72, 128),
            new(240, 120, 208), new(248, 152, 232), new(200, 176, 248), new(144, 104, 224),
            new(120, 56, 136), new(232, 248, 96), new(208, 160, 240), new(152, 72, 232),
            new(240, 240, 240), new(240, 240, 200), new(176, 176, 104), new(96, 16, 184)
        });
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(MandrillAtlas).Assembly, "Mandrill.png");
        try
        {
            var body = sheet.AddFrameSquence("Body");
            foreach (var cut in MandrillArt.Frames)
                body.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
