using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X2;

/// <summary>
/// Pixel rectangles in Assets/Sprites/Enemies/Bosses/X2/Overdrive Ostrich.png.
/// Hotspots are relative to the top-left edge. Reflect a hotspot as Width - HotspotX
/// when facing differs from Right, or Height - HotspotY when vertically inverted.
/// </summary>
public static class OverdriveAtlas
{
    public readonly record struct Cut(int X, int Y, int Width, int Height,
        int HotspotX, int HotspotY, bool Right = false);

    // Group $49, indexed by OverdriveOstrichControl.Frame. Use the sheet's in-game
    // cells, excluding the separate "Fixed" alternatives, swatches and prototype.
    private static readonly Cut[] BodyCuts =
    [
        new(446,  98, 34, 60, 15, 25), //  0 idle
        new( 10, 189, 58, 42, 39,  7), //  1 run
        new( 76, 186, 54, 45, 39, 10), //  2
        new(138, 186, 64, 45, 39, 10), //  3
        new(210, 187, 54, 44, 39,  9), //  4
        new(272, 187, 60, 44, 39,  9), //  5
        new(340, 193, 69, 38, 39,  3), //  6
        new( 11, 344, 56, 44, 28,  9), //  7 single launch / landing
        new( 75, 336, 57, 52, 28, 17), //  8
        new(140, 320, 43, 67, 22, 32), //  9
        new(121, 241, 45, 68, 20, 35), // 10 first airborne stride
        new(176, 243, 48, 58, 17, 35), // 11
        new(232, 241, 58, 61, 27, 35), // 12
        new(298, 254, 51, 56, 29, 21), // 13 alternate takeoff
        new(357, 245, 43, 64, 24, 29), // 14 unused by the reviewed programs, alias 15
        new(357, 245, 43, 64, 24, 29), // 15
        new(408, 245, 42, 65, 20, 35), // 16 alternate airborne stride
        new(458, 246, 44, 55, 15, 35), // 17
        new(510, 244, 55, 61, 27, 35), // 18
        new( 10, 253, 49, 57, 29, 22), // 19 first takeoff
        new( 67, 244, 46, 66, 25, 31), // 20 unused by the reviewed programs, alias 21
        new( 67, 244, 46, 66, 25, 31), // 21
        new(488, 102, 48, 56, 23, 21), // 22 call
        new(544, 106, 67, 52, 31, 17), // 23
        new(544, 106, 67, 52, 31, 17), // 24 unused hold program, alias 23
        new(191, 321, 44, 65, 20, 31), // 25 single ascent
        new(243, 323, 48, 61, 22, 29), // 26
        new(299, 323, 60, 61, 32, 27), // 27 single release at (-26,-5)
        new(367, 335, 65, 45, 30, 17), // 28
        new(440, 335, 65, 45, 30, 17), // 29
        new(513, 322, 37, 67, 18, 32), // 30 descent
        new(687, 346, 56, 42, 29,  7), // 31 landing
        new(305,  98, 34, 60, 15, 25), // 32 turn / return to standing
        new(347,  99, 36, 59, 15, 24), // 33
        new(391,  93, 47, 65, 20, 30), // 34 front, before facing toggles
        new( 17, 424, 46, 50, 22, 15), // 35 volley preparation / landing
        new( 71, 425, 50, 49, 24, 14), // 36
        new(129, 415, 45, 59, 20, 24), // 37
        new(182, 402, 63, 71, 29, 36), // 38 ascent
        new(253, 407, 34, 65, 16, 30), // 39
        new(295, 398, 60, 74, 27, 39), // 40 volley release at (-3,-12)
        new(363, 405, 65, 66, 29, 31), // 41
        new(  9,  89, 63, 70, 29, 35), // 42 entry / descent
        new(191, 111, 52, 48, 26, 13), // 43 landing
        new(436, 169, 52, 62, 25, 27), // 44 braking
        new(496, 169, 51, 62, 24, 27), // 45
        new(555, 169, 45, 62, 19, 27), // 46 recovery
        new(612, 184, 47, 47, 27, 12), // 47
        new(251, 108, 46, 50, 22, 15), // 48 crouch, also seen at 35
        new( 17, 484, 57, 62, 25, 27), // 49 recoil / defeat
        new( 82, 484, 56, 61, 24, 26)  // 50
    ];

    // Group $4B, scripts 0..3. The three flashes precede horizontal flight on
    // the sheet, but their image IDs follow the six rotating blade images.
    private static readonly Cut[] BladeCuts =
    [
        new(890, 367, 16,  9,  8,  4), //  0 horizontal
        new(910, 368, 19,  5,  9,  3),
        new(933, 367, 16,  9,  8,  4),
        new(953, 367, 15, 11,  7,  4),
        new(972, 368, 19,  5,  9,  3),
        new(995, 367, 15, 11,  7,  4),
        new(829, 367,  8,  8,  4,  4), //  6 spin-up
        new(841, 360, 21, 21, 10, 11),
        new(866, 362, 16, 16,  8,  9),
        new(447, 444,  3, 16,  1,  8), //  9 vertical, upward before FlipY
        new(454, 444, 10, 16,  5,  8),
        new(468, 444, 14, 16,  7,  8),
        new(486, 444, 16, 16,  8,  8),
        new(506, 444, 14, 16,  7,  8),
        new(524, 444, 10, 16,  5,  8),
        new(556, 443,  6, 15,  3,  9), // 15 impact
        new(567, 442, 16, 18,  8, 10),
        new(588, 446, 19,  7,  9,  6),
        new(612, 443,  6, 15,  3,  9),
        new(623, 442, 16, 18,  8, 10),
        new(644, 446, 19,  7,  9,  6)
    ];

    private static readonly Cut[] Silhouettes =
    [
        new(  8, 35, 22, 13, 11, 5), // $4B images 21..26
        new( 34, 35, 19, 13, 10, 5),
        new( 57, 33, 21, 15, 11, 7),
        new( 82, 35, 21, 13, 11, 5),
        new(107, 35, 18, 13, 10, 5),
        new(129, 33, 20, 15, 11, 7)
    ];

    private static readonly Cut[] Approach =
    [
        new(157, 31, 13, 17,  6,  9), // $4A images 0..2
        new(178, 31, 15, 20,  7, 10),
        new(201, 31, 13, 24,  6, 12),
        new(222, 30, 12, 28,  6, 14), // image 3 at seven supplied sizes
        new(242, 29, 14, 31,  7, 15),
        new(264, 27, 16, 36,  8, 18),
        new(288, 24, 18, 42,  9, 21),
        new(314, 20, 22, 51, 11, 25),
        new(344, 15, 26, 63, 13, 31),
        new(378,  8, 31, 71, 15, 35)
    ];

    internal const string Sheet = "X2.OverdriveOstrich";

    internal static void Precache(BaseEngine engine)
    {
        // The linked sheet is opaque. Unlisted colors, including the blue key,
        // map to index zero in both indexed texture backends.
        int[] rgb =
        [
            0xE0E0E0, 0x403850, 0xF8C000, 0xF88000, 0xD85800, 0xE8C858, 0xA87828, 0x785000,
            0x5040B0, 0x5868E8, 0xA0A0A0, 0x00F840, 0x00C828, 0x009018, 0x302820, 0x303030,
            0xD03860, 0xD04870, 0xD85880, 0xD86890, 0xE088B0, 0xE8A0C0, 0xF0C0D8, 0xF8F8F8
        ];
        var palette = new Color[rgb.Length + 1];
        palette[0] = Color.Transparent;
        for (int i = 0; i < rgb.Length; i++)
            palette[i + 1] = Color.FromBgra(0xFF000000u | (uint)rgb[i]);
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, palette);
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(OverdriveAtlas).Assembly, "OverdriveOstrich.png");
        try
        {
            Add("Body", BodyCuts);
            Add("Runner", [.. Silhouettes, .. Approach]);
            Add("Blade", BladeCuts);
        }
        finally { sheet.ReleaseCurrentTexture(); }

        void Add(string name, Cut[] cuts)
        {
            var sequence = sheet.AddFrameSquence(name);
            foreach (var cut in cuts)
                sequence.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
        }
    }

    public static Cut Body(int image) => BodyCuts[image];
    public static Cut Blade(int image) => BladeCuts[image];

    public static Cut Runner(int group, int image) => Runner(group, image, 0x2A00);

    // Nearest supplied image height to 71 * 0x1000 / scale. No image resampling.
    public static Cut Runner(int group, int image, int scale)
    {
        int index = RunnerIndex(group, image, scale);
        return index < 6 ? Silhouettes[index] : Approach[index - 6];
    }

    internal static int RunnerIndex(int group, int image, int scale) => group switch
    {
        0x4B when image is >= 21 and <= 26 => image - 21,
        0x4A when image is >= 0 and <= 2 => image + 6,
        0x4A when image == 3 => 6 + (scale switch
        {
            >= 0x2683 => 3,
            >= 0x21EA => 4,
            >= 0x1D21 => 5,
            >= 0x186F => 6,
            >= 0x13EF => 7,
            >= 0x10F5 => 8,
            _ => 9
        }),
        0x4A or 0x4B => throw new ArgumentOutOfRangeException(nameof(image)),
        _ => throw new ArgumentOutOfRangeException(nameof(group))
    };
}
