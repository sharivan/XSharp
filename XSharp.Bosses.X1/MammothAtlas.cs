using System.Buffers.Binary;

using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X1;

internal static class MammothAtlas
{
    internal const string Sheet = "X1.FlameMammoth";
    internal const string Flame = Sheet + ".Flame";
    internal const int Scripts = 0xAFA637;

    internal const int FlameScripts = 0xAFAA93;

    internal static int Read(int address, bool single)
    {
        var data = address >= FlameScripts ? MammothFlameArt.Scripts[(address - FlameScripts)..] :
            MammothArt.Scripts[(address - Scripts)..];
        return single ? data[0] : BinaryPrimitives.ReadUInt16LittleEndian(data);
    }

    internal static Color[] Palette(ReadOnlySpan<byte> source)
    {
        var colors = new Color[16];
        colors[0] = Color.Transparent;
        for (int i = 1; i < colors.Length; i++)
        {
            int bgr = BinaryPrimitives.ReadUInt16LittleEndian(source[(2 * i)..]);
            colors[i] = new Color((bgr & 31) * 8, ((bgr >> 5) & 31) * 8, ((bgr >> 10) & 31) * 8, 255);
        }
        return colors;
    }

    internal static void Precache(BaseEngine engine)
    {
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, Palette(MammothArt.Palettes));
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(MammothAtlas).Assembly, "Mammoth.png");
        try
        {
            var poses = sheet.AddFrameSquence("Body");
            foreach (var cut in MammothArt.Frames)
                poses.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }

        sheet.CurrentPalette = engine.PrecachePalette(Flame, Palette(MammothFlameArt.Palettes));
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(MammothAtlas).Assembly, "MammothFlame.png");
        try
        {
            var poses = sheet.AddFrameSquence("Flame");
            foreach (var cut in MammothFlameArt.Frames)
                poses.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
