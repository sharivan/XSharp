using XSharp.Engine;
using XSharp.Engine.Graphics;

namespace XSharp.Graphics.X1;

public enum ZeroPose { Idle, Charge, Aim, Dash, Crouch, Jump }

/// <summary>Shared X1 presentation, independent of NPC and player controllers.</summary>
public static class ZeroX1Art
{
    public const string Sheet = "ZeroX1";
    internal static readonly Color[] Colors =
    [
        Color.Transparent, Color.FromBgra(0xFF68B0F0), Color.FromBgra(0xFF382828),
        Color.FromBgra(0xFFE8E8F8), Color.FromBgra(0xFFA0A0A0), Color.FromBgra(0xFFA83008),
        Color.FromBgra(0xFF1858B0), Color.FromBgra(0xFFF05008), Color.FromBgra(0xFFB86048),
        Color.FromBgra(0xFFC09020), Color.FromBgra(0xFFF8B080), Color.FromBgra(0xFF683010),
        Color.FromBgra(0xFF804020), Color.FromBgra(0xFFF0C048), Color.FromBgra(0xFF787878),
        Color.FromBgra(0xFF50A8F8), Color.FromBgra(0xFFC0F0F8), Color.FromBgra(0xFFF8F8F8),
        Color.FromBgra(0xFF88F0F8), Color.FromBgra(0xFF3878D0)
    ];

    public static void Precache(BaseEngine engine)
    {
        if (engine.GetSpriteSheetByName(Sheet) != null)
            return;
        var palette = engine.PrecachePalette(Sheet, Colors);
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(
            typeof(ZeroX1Art).Assembly, "Sprites.NPC.zero.png");
        AddFrames(sheet);
        sheet.ReleaseCurrentTexture();
    }

    internal static void AddFrames(SpriteSheet sheet)
    {
        var poses = sheet.AddFrameSquence("Zero");
        poses.AddFrame(14, 20, 189, 16, 28, 44, 1, false);
        poses.AddFrame(14, 20, 291, 17, 28, 43, 1, false);
        poses.AddFrame(14, 20, 331, 16, 37, 44, 1, false);
        poses.AddFrame(35, 14, 220, 80, 57, 38, 1, false);
        poses.AddFrame(17, 16, 159, 144, 34, 40, 1, false);
        poses.AddFrame(12, 27, 199, 129, 25, 54, 1, false);
        sheet.AddFrameSquence("Blast").AddFrame(19, 6, 239, 286, 38, 12, 1, false);
    }
}
