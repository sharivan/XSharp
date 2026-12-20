using System.Buffers.Binary;
using XSharp.Engine;

namespace XSharp.Bosses.X1;

internal static class EagleAtlas
{
    internal const string Sheet = "X1.StormEagle";
    internal const int Scripts = 0xAFDB1B, DiveScripts = 0xAFDBCA;

    internal static int Read(int address, bool single)
    {
        var data = address >= DiveScripts ? EagleDiveArt.Scripts[(address - DiveScripts)..] :
            EagleArt.Scripts[(address - Scripts)..];
        return single ? data[0] : BinaryPrimitives.ReadUInt16LittleEndian(data);
    }

    internal static void Precache(BaseEngine engine)
    {
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, OctopusAtlas.Palette(EagleArt.Palettes));
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(EagleAtlas).Assembly, "Eagle.png");
        try
        {
            var poses = sheet.AddFrameSquence("Body");
            foreach (var cut in EagleArt.Frames)
                poses.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(EagleAtlas).Assembly, "EagleDive.png");
        try
        {
            var poses = sheet.AddFrameSquence("Dive");
            foreach (var cut in EagleDiveArt.Frames)
                poses.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
