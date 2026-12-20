using System.Buffers.Binary;

using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X1;

internal static class OctopusAtlas
{
    internal const string Sheet = "X1.LaunchOctopus";
    internal const string Vortex = Sheet + ".Vortex";
    internal const string Missile = Sheet + ".Missile";
    internal const string Drain1 = Sheet + ".Drain1";
    internal const string Drain2 = Sheet + ".Drain2";
    internal const int Scripts = 0xAFD4A2;

    internal const int VortexScripts = 0xAFD704;

    internal static int Read(int address, bool single)
    {
        var data = address >= VortexScripts ? OctopusVortexArt.Scripts[(address - VortexScripts)..] :
            OctopusArt.Scripts[(address - Scripts)..];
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
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, Palette(OctopusArt.Palettes));
        engine.PrecachePalette(Drain1, Palette(OctopusArt.Palettes[32..]));
        engine.PrecachePalette(Drain2, Palette(OctopusArt.Palettes[64..]));
        engine.PrecachePalette(Missile, Palette(OctopusArt.Palettes[96..]));
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(OctopusAtlas).Assembly, "Octopus.png");
        try
        {
            var poses = sheet.AddFrameSquence("Body");
            foreach (var cut in OctopusArt.Frames)
                poses.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }

        sheet.CurrentPalette = engine.PrecachePalette(Vortex, Palette(OctopusVortexArt.Palettes));
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(OctopusAtlas).Assembly, "OctopusVortex.png");
        try
        {
            var poses = sheet.AddFrameSquence("Vortex");
            foreach (var cut in OctopusVortexArt.Frames)
                poses.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
