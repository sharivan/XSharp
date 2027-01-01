using System.Buffers.Binary;

using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X1;

internal static class MandrillAtlas
{
    internal const string Sheet = "X1.SparkMandrill";
    internal const string IcePalette = Sheet + ".Ice";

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
