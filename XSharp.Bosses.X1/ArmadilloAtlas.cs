using System.Buffers.Binary;

using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X1;

internal static class ArmadilloAtlas
{
    internal const string Sheet = "X1.ArmoredArmadillo";
    internal const string Ball = Sheet + ".Ball";
    internal const string Rematch = Ball + ".Rematch";
    internal static string Flash(byte row) => row switch
    {
        1 => Sheet + ".1",
        2 => Sheet + ".2",
        3 => Sheet + ".3",
        _ => Sheet
    };

    internal const int Scripts = 0xAFCCB8;

    internal const int BallScripts = 0xAFCE13;

    internal static int Read(int address, bool single)
    {
        var data = address >= BallScripts ? ArmadilloBallArt.Scripts[(address - BallScripts)..] :
            ArmadilloArt.Scripts[(address - Scripts)..];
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
        for (byte i = 1; i < 4; i++)
            engine.PrecachePalette(Flash(i), Palette(ArmadilloArt.Palettes[(32 * i)..]));
        engine.PrecachePalette(Rematch, Palette(ArmadilloBallArt.Rematch));
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, Palette(ArmadilloArt.Palettes));
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(ArmadilloAtlas).Assembly, "Armadillo.png");
        try
        {
            var poses = sheet.AddFrameSquence("Body");
            foreach (var cut in ArmadilloArt.Frames)
                poses.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }

        sheet.CurrentPalette = engine.PrecachePalette(Ball, Palette(ArmadilloBallArt.Palettes));
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(ArmadilloAtlas).Assembly, "ArmadilloBall.png");
        try
        {
            var poses = sheet.AddFrameSquence("Ball");
            foreach (var cut in ArmadilloBallArt.Frames)
                poses.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
