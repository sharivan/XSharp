using System.Buffers.Binary;

using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X1;

internal static class ChameleonAtlas
{
    internal const string Sheet = "X1.StingChameleon";
    internal const int Scripts = 0xAFB44B;
    private static readonly string[] shades = Enumerable.Range(0, 32)
        .Select(i => i == 31 ? Sheet : Sheet + ".Fade" + i).ToArray();

    internal static int Read(int address, bool single)
    {
        var data = ChameleonArt.Scripts[(address - Scripts)..];
        return single ? data[0] : BinaryPrimitives.ReadUInt16LittleEndian(data);
    }

    private static readonly string[] darkening = shades.Select(name => name + ".Out").ToArray();

    internal static string Shade(int level, bool fadingOut = false) =>
        fadingOut && level < 31 ? darkening[level] : shades[level];

    // $88:8DAB and $88:8E0F change each nonzero channel independently.
    // Fading out starts at each channel's own maximum.
    internal static Color[] Palette(int level, bool fadingOut)
    {
        var colors = new Color[16];
        colors[0] = Color.Transparent;
        int Channel(int value)
        {
            value &= 31;
            return 8 * (fadingOut ? System.Math.Max(0, value + level - 31) : System.Math.Min(value, level));
        }
        for (int i = 1; i < colors.Length; i++)
        {
            int bgr = BinaryPrimitives.ReadUInt16LittleEndian(ChameleonArt.Palettes[(2 * i)..]);
            colors[i] = new Color(Channel(bgr), Channel(bgr >> 5), Channel(bgr >> 10), 255);
        }
        return colors;
    }

    internal static void Precache(BaseEngine engine)
    {
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        for (int level = 0; level < 31; level++)
        {
            engine.PrecachePalette(Shade(level), Palette(level, false));
            engine.PrecachePalette(Shade(level, true), Palette(level, true));
        }
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, Palette(31, false));
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(ChameleonAtlas).Assembly, "Chameleon.png");
        try
        {
            var poses = sheet.AddFrameSquence("Body");
            foreach (var cut in ChameleonArt.Frames)
                poses.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
