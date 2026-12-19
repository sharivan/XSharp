using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.X1;

namespace XSharp.Enemies.X1;

/// <summary>X1 Intro portrait assembly $7A. The existing atlases already
/// contain the composed images in their final on-screen orientation.</summary>
internal static class IntroPortraitArt
{
    internal const string Key = "X1IntroPortrait";

    // The gameplay grays would drop the portrait's $808080 pixels to
    // transparent. Keep the face independent of armor and weapon swaps.
    private static readonly Color[] PlayerColors =
    [
        Color.Transparent, Color.FromBgra(0xFFE0E0E0), Color.FromBgra(0xFFF04010),
        Color.FromBgra(0xFF78D8F0), Color.FromBgra(0xFF50A0F0), Color.FromBgra(0xFF1858B0),
        Color.FromBgra(0xFF0040F0), Color.FromBgra(0xFF203080), Color.FromBgra(0xFFF8B080),
        Color.FromBgra(0xFFB86048), Color.FromBgra(0xFF804020), Color.FromBgra(0xFF808080),
        Color.FromBgra(0xFF181818)
    ];

    internal static string PaletteFor(int image) => image switch
    {
        >= 0 and <= 3 => Key + "X",
        4 => Key + "Vile",
        >= 5 and <= 8 => Key + "Zero",
        _ => throw new ArgumentOutOfRangeException(nameof(image))
    };

    internal static Color[] ColorsFor(int image) => image switch
    {
        >= 0 and <= 3 => PlayerColors,
        4 => RoadAttackerPassenger.Colors,
        >= 5 and <= 8 => ZeroX1Art.Colors,
        _ => throw new ArgumentOutOfRangeException(nameof(image))
    };

    internal static void Precache(BaseEngine engine)
    {
        if (engine.GetSpriteSheetByName(Key) != null)
            return;

        var sheet = engine.CreateSpriteSheet(Key, true, true);
        try
        {
            AddFrames(sheet, image =>
            {
                sheet.ReleaseCurrentTexture();
                sheet.CurrentPalette = engine.PrecachePalette(PaletteFor(image), ColorsFor(image));
                sheet.CurrentTexture = image == 0
                    ? engine.CreateImageTextureFromAsset("Sprites.X.ArmorAtlas.png")
                    : engine.CreateImageTextureFromEmbeddedResource(typeof(IntroPortraitArt).Assembly,
                        image == 4 ? "Sprites.Enemies.Bosses.X1.Vile.png" : "Sprites.NPC.zero.png");
            });
        }
        finally
        {
            sheet.ReleaseCurrentTexture();
        }
    }

    internal static void AddFrames(SpriteSheet sheet, Action<int> selectAtlas = null)
    {
        var frames = sheet.AddFrameSquence("Original");
        selectAtlas?.Invoke(0);
        for (int i = 0; i < 4; i++)
            frames.AddFrame(798 + 34 * i, 2992, 32, 32);

        selectAtlas?.Invoke(4);
        frames.AddFrame(179, 80, 32, 32);

        // Zero's mouth is the second atlas cell, after both blink images
        // in assembly order ($90:F08E, F09F, F0B8, F0D1).
        selectAtlas?.Invoke(5);
        frames.AddFrame(6, 236, 32, 32);
        frames.AddFrame(74, 236, 32, 32);
        frames.AddFrame(108, 236, 32, 32);
        frames.AddFrame(40, 236, 32, 32);
    }
}
