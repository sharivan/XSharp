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
        // Assembly $53 in image order. Pivots are relative to the actor,
        // including the four hair frames and the two beam silhouettes.
        var intro = sheet.AddFrameSquence("Intro");
        intro.AddFrame(35, 14, 220, 80, 57, 38, 1, false);
        intro.AddFrame(22, 14, 58, 80, 44, 38, 1, false);
        intro.AddFrame(23, 14, 108, 80, 45, 38, 1, false);
        intro.AddFrame(24, 14, 158, 80, 46, 38, 1, false);
        intro.AddFrame(16, 20, 189, 16, 28, 44, 1, false);
        intro.AddFrame(16, 20, 223, 16, 28, 44, 1, false);
        intro.AddFrame(16, 20, 257, 16, 28, 44, 1, false);
        intro.AddFrame(14, 20, 374, 16, 37, 44, 1, false);
        intro.AddFrame(14, 20, 374, 16, 37, 44, 1, false);
        intro.AddFrame(14, 20, 331, 16, 37, 44, 1, false);
        intro.AddFrame(14, 20, 417, 16, 37, 44, 1, false);
        intro.AddFrame(15, 20, 464, 16, 34, 44, 1, false);
        intro.AddFrame(16, 24, 153, 12, 28, 48, 1, false);
        intro.AddFrame(16, 26, 119, 10, 28, 50, 1, false);
        intro.AddFrame(16, 28, 85, 8, 28, 52, 1, false);
        intro.AddFrame(16, 30, 51, 6, 28, 54, 1, false);
        intro.AddFrame(11, 6, 22, 30, 22, 29, 1, false);
        intro.AddFrame(4, 17, 6, 19, 8, 40, 1, false);
        intro.AddFrame(16, 19, 291, 17, 28, 43, 1, false);
        // $53 images 8..10 keep the charge centered at (+28, -2).
        var orb = sheet.AddFrameSquence("ChargeOrb");
        orb.AddFrame(-20, 10, 25, 284, 16, 16, 1, false);
        orb.AddFrame(-21, 9, 7, 285, 14, 14, 1, false);
        orb.AddFrame(-22, 8, 45, 286, 12, 12, 1, false);

        // Assembly $0E is anchored near the tail. Impact reuses cells 0 and 1.
        var blast = sheet.AddFrameSquence("Blast");
        blast.AddFrame(4, 7, 66, 285, 16, 14, 1, false);
        blast.AddFrame(4, 12, 88, 280, 24, 24, 1, false);
        blast.AddFrame(4, 6, 118, 286, 28, 12, 1, false);
        blast.AddFrame(4, 4, 152, 288, 32, 8, 1, false);
        blast.AddFrame(4, 11, 193, 281, 40, 19, 1, false);
        blast.AddFrame(4, 6, 239, 286, 38, 12, 1, false);
        blast.AddFrame(3, 10, 283, 281, 36, 22, 1, false);
    }
}
