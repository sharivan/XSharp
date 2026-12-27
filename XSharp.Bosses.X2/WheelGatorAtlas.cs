using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Graphics;

namespace XSharp.Bosses.X2;

public static class WheelGatorAtlas
{
    public const string Sheet = "X2.WheelGator";
    internal const string GuardPalette = Sheet + ".Guard";
    internal const string FlashPalette = Sheet + ".Flash";

    public readonly record struct Cut(int X, int Y, int Width, int Height, int HotspotX, int HotspotY);
    public static Cut Body(int pose) => Cuts[pose];

    private static readonly Cut[] Cuts =
    [
        // $61 body
        new(2, 10, 71, 45, 31, 23),
        new(588, 77, 73, 43, 26, 21),
        new(871, 77, 73, 43, 34, 21),
        new(678, 77, 73, 43, 33, 21),
        new(95, 12, 73, 43, 35, 21),
        new(187, 16, 74, 39, 40, 17),
        new(279, 14, 77, 41, 45, 19),
        new(358, 13, 77, 42, 47, 20),
        new(444, 16, 76, 39, 42, 17),
        new(540, 16, 77, 39, 43, 17),
        new(10, 176, 71, 41, 39, 19),
        new(96, 179, 74, 38, 50, 16),
        new(383, 182, 78, 35, 54, 13),
        new(479, 182, 78, 35, 55, 13),
        new(567, 146, 63, 90, 32, 33),
        new(632, 145, 63, 91, 32, 34),
        new(697, 145, 63, 81, 32, 29),
        new(762, 146, 63, 90, 32, 33),
        new(827, 146, 63, 80, 32, 33),
        new(892, 146, 63, 80, 32, 33),
        new(2, 253, 71, 45, 31, 23),
        new(91, 257, 71, 41, 39, 19),
        new(164, 254, 66, 44, 47, 22),
        new(259, 252, 81, 31, 49, 24),
        new(15, 77, 73, 43, 34, 21),
        new(112, 77, 73, 43, 34, 21),
        new(209, 77, 73, 43, 34, 21),
        new(305, 77, 73, 43, 34, 21),
        new(402, 77, 73, 43, 34, 21),
        new(499, 77, 73, 43, 34, 21),
        new(774, 77, 73, 43, 34, 21),
        new(968, 77, 73, 43, 34, 21),
        new(2, 10, 71, 45, 31, 23),
        new(642, 12, 69, 43, 22, 21),
        new(725, 12, 69, 43, 20, 21),
        // $61 projectiles and debris
        new(10, 342, 8, 8, 4, 4),
        new(19, 342, 8, 8, 4, 4),
        new(1, 351, 7, 8, 4, 4),
        new(2, 343, 6, 6, 3, 3),
        new(10, 351, 8, 8, 4, 4),
        new(19, 351, 8, 8, 4, 4),
        // $62 drill
        new(349, 260, 78, 32, 40, 16),
        new(447, 255, 77, 46, 39, 21),
        new(543, 253, 77, 46, 40, 23),
        new(641, 251, 77, 46, 39, 25),
        // $62 wheel
        new(5, 313, 24, 24, 12, 12),
        new(38, 313, 24, 24, 12, 12),
        new(71, 313, 24, 24, 12, 12),
        // $62 splash
        new(44, 350, 46, 16, 23, 8),
        new(109, 324, 47, 55, 23, 34),
        new(173, 323, 48, 44, 24, 35),
        new(239, 334, 46, 28, 23, 56),
        new(239, 334, 46, 28, 23, 40),
        new(239, 334, 46, 28, 23, 24),
    ];

    internal static void Precache(BaseEngine engine)
    {
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        Color[] colors =
        [
            Color.Transparent,
            Color.FromBgra(0xFF302820u), Color.FromBgra(0xFFB0B0B0u), Color.FromBgra(0xFF807880u),
            Color.FromBgra(0xFF409838u), Color.FromBgra(0xFFF8F8F8u), Color.FromBgra(0xFF702010u),
            Color.FromBgra(0xFFC02818u), Color.FromBgra(0xFF306820u), Color.FromBgra(0xFF90E068u),
            Color.FromBgra(0xFFE06018u), Color.FromBgra(0xFF60B850u), Color.FromBgra(0xFFF89810u),
            Color.FromBgra(0xFFF8D820u), Color.FromBgra(0xFFF8F8A0u), Color.FromBgra(0xFFC0E0A8u),
            Color.FromBgra(0xFF50D078u), Color.FromBgra(0xFF90F0C0u), Color.FromBgra(0xFFE0F0F0u),
            Color.FromBgra(0xFF4848A8u), Color.FromBgra(0xFFA0A8E0u), Color.FromBgra(0xFF382838u),
            Color.FromBgra(0xFF907060u), Color.FromBgra(0xFF685050u), Color.FromBgra(0xFF503040u),
            Color.FromBgra(0xFFC02828u), Color.FromBgra(0xFF00E0E0u), Color.FromBgra(0xFF90E8E8u),
            Color.FromBgra(0xFF684858u), Color.FromBgra(0xFFE06060u), Color.FromBgra(0xFF785870u),
            Color.FromBgra(0xFF7078C0u), Color.FromBgra(0xFFC8D8F8u), Color.FromBgra(0xFF384018u),
        ];
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, colors);

        // Map OBJ entries 1..15 of rows 5 and 0 onto the indices used
        // for the corresponding colors of row 4 in this atlas.
        // The wheel crop omits two of the colors in $05:C002.
        ReadOnlySpan<byte> bodyIndices = [8, 4, 11, 9, 15, 6, 7, 10, 12, 13, 14, 5, 2, 3, 1];
        var dark = Color.FromBgra(0xFF202090u);
        var light = Color.FromBgra(0xFF98A8D8u);
        ReadOnlySpan<Color> wheel =
        [
            dark, colors[19], colors[31], light, colors[32],
            dark, colors[19], colors[31], light, colors[32],
            colors[5], colors[5], colors[2], colors[3], colors[33]
        ];
        var guard = (Color[])colors.Clone();
        var flash = (Color[])colors.Clone();
        for (int i = 0; i < bodyIndices.Length; i++)
        {
            guard[bodyIndices[i]] = wheel[i];
            flash[bodyIndices[i]] = Enemy.FLASHING_PALETTE[1 + i];
        }
        engine.PrecachePalette(GuardPalette, guard);
        engine.PrecachePalette(FlashPalette, flash);

        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(WheelGatorAtlas).Assembly, "WheelGator.png");
        try
        {
            var body = sheet.AddFrameSquence("Body");
            foreach (var c in Cuts)
                body.AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
