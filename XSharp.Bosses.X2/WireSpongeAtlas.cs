using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X2;

/// <summary>Wire Sponge, X2 group $3E. All actors use the original assembly pose numbers.</summary>
public static class WireSpongeAtlas
{
    internal const string Sheet = "X2.WireSponge";
    public const string ChargePalette = Sheet + ".Charge";
    internal const string Dark = Sheet + ".Dark";
    internal static string Palette(bool powered) => powered ? Sheet + ".Powered" : Sheet;

    public readonly record struct Cut(int X, int Y, int Width, int Height, int HotspotX, int HotspotY);
    public static Cut Body(int image) => Cuts[image];

    // $04:A9B0, HDMA to $2131. The timer is sampled before the counter ticks.
    public static int ChargeFrame(int pose, int screenY, int timer)
    {
        if (pose is not (34 or 35))
            throw new ArgumentOutOfRangeException(nameof(pose));

        var cut = Cuts[pose];
        int top = screenY - cut.HotspotY;
        int normalRows = timer <= 12 ? 0 : System.Math.Clamp(126 + timer - top, 0, cut.Height);
        return (pose == 34 ? 0 : Cuts[34].Height + 1) + cut.Height - normalRows;
    }

    // Origin is relative to the trimmed image, sometimes outside it (hooks, bolts and sparks).
    private static readonly Cut[] Cuts =
    [
        new( 189,  19, 52,  56,  27,   31), // 0
        new(  74,  96, 52,  51,  28,   26), // 1
        new( 194,  85, 50,  62,  26,   28), // 2
        new( 252,  87, 57,  53,  29,   31), // 3
        new( 317,  86, 57,  57,  29,   32), // 4
        new(  15, 170, 48,  56,  26,   31), // 5
        new(  71, 169, 48,  57,  26,   32), // 6
        new( 183, 171, 48,  55,  26,   30), // 7
        new(  73, 241, 57,  62,  16,   37), // 8
        new( 201, 248, 43,  55,  21,   30), // 9
        new( 252, 248, 45,  55,  27,   30), // 10
        new( 305, 250, 44,  53,  28,   28), // 11
        new(  18, 314, 42,  54,  28,   29), // 12
        new(  68, 314, 33,  54,  28,   29), // 13
        new( 109, 314, 33,  48,  28,   29), // 14
        new( 150, 314, 27,  47,  22,   29), // 15
        new( 184, 313, 24,  48,  19,   30), // 16
        new( 489, 241, 57,  65,  16,   37), // 17
        new( 618, 243, 30,  64,  16,   30), // 18
        new( 656, 242, 45,  64,  27,   30), // 19
        new( 709, 243, 47,  63,  28,   28), // 20
        new(  17, 393, 57,  56,  24,   31), // 21
        new(  82, 392, 49,  57,  27,   32), // 22
        new(  61,  15, 56,  60,  35,   35), // 23
        new( 125,  18, 56,  57,  35,   32), // 24
        new( 138, 239, 55,  64,  14,   39), // 25
        new( 554, 239, 56,  67,  14,   38), // 26
        new(   8,   8, 46,  67,  33,   41), // 27
        new( 880,  24, 50,  54,  30,   43), // 28
        new( 257, 379, 46,  67,  33,   41), // 29
        new( 311, 379, 46,  67,  33,   41), // 30
        new( 365, 379, 46,  67,  33,   41), // 31
        new( 419, 378, 56,  56,  35,   39), // 32
        new( 483, 378, 44,  72,  33,   44), // 33
        new( 755,  21, 52,  54,  27,   29), // 34
        new(  13, 472, 54,  50,  28,   25), // 35
        new( 815,  27, 54,  48,  28,   23), // 36
        new( 197, 472, 52,  50,  27,   25), // 37
        new( 257, 470, 52,  52,  27,   27), // 38
        new( 317, 460, 52,  62,  27,   37), // 39
        new(  15, 629, 50,  64,  26,   32), // 40
        new(  73, 633, 50,  55,  23,   34), // 41
        new( 935,  24, 52,  56,  27,   31), // 42
        new( 449, 669, 14,  12,  20,    7), // 43
        new( 475, 668, 14,  12,  -6,    8), // 44
        new( 205, 766, 13,  16,   7,    7), // 45
        new( 229, 768, 16,  13,   8,    6), // 46
        new( 140, 631, 52,  56,  27,   31), // 47
        new( 200, 631, 52,  56,  27,   31), // 48
        new( 260, 631, 52,  56,  27,   31), // 49
        new( 346, 663, 42,  24,  20,   -1), // 50
        new( 339, 625, 53,  32,  27,   31), // 51
        new( 456, 624, 50,  33,  26,   32), // 52
        new( 510, 628, 50,  29,  23,   34), // 53
        new( 394, 666, 43,  20,  21,   -4), // 54
        new( 995,  24, 14,   7,   8,    3), // 55
        new(1015,  24,  9,  11,   4,    4), // 56
        new( 210, 554, 54,  45,  28,   20), // 57
        new( 272, 547, 52,  52,  27,   27), // 58
        new( 332, 539, 52,  60,  27,   35), // 59
        new( 392, 542, 52,  57,  27,   32), // 60
        new( 452, 543, 52,  56,  27,   31), // 61
        new( 317, 776, 15,   4,   7,    2), // 62
        new( 537, 747,  4,  15,   2,    7), // 63
        new(  73, 541, 69,  58,  34,   33), // 64
        new( 410, 162, 16,  31,  26,   39), // 65
        new( 248, 162, 21,  32,  32,   39), // 66
        new( 274, 165, 15,  29,  38,   36), // 67
        new( 297, 175, 16,  32,  40,   26), // 68
        new( 449,  40, 16,  31,  39,   10), // 69
        new( 345, 191, 21,  32,  38,   10), // 70
        new( 371, 192, 15,  29,  27,    9), // 71
        new( 390, 181, 16,  32,  26,   20), // 72
        new( 377, 463, 48,  59,  28,   34), // 73
        new( 493, 463, 48,  59,  20,   34), // 74
        new(  17, 533, 48,  66,  28,   41), // 75
        new( 875, 100, 15,  32,   8,  128), // 76
        new( 900, 100, 15,  64,   7,  128), // 77
        new( 925, 100, 15, 112,   8,  128), // 78
        new( 950, 100, 15, 160,   7,  128), // 79
        new( 975, 100, 26, 192,  13,  128), // 80
        new(1001, 100, 26, 128,  13,   64), // 81
        new(1027, 100, 26,  96,  13,   32), // 82
        new(1053, 100, 26,  64,  13,    0), // 83
        new(1079, 100, 26,  32,  13,  -32), // 84
        new(  92, 890, 32,  15,  16,  -40), // 85
        new(   8, 882,  8,   6,   4,   26), // 86
        new(  19, 874, 12,  12,   6,   33), // 87
        new(  34, 868,  8,  18,   4,   42), // 88
        new(  43, 864, 16,  24,   8,   50), // 89
        new(  65, 872, 22,  11,  11,   52), // 90
        new(  96, 873, 26,  13,  13,   53), // 91
        new( 128, 872, 28,  16,  14,   54), // 92
        new( 160, 872, 30,  15,  15,   53), // 93
        new( 705, 418,  8,   8,   4,    4), // 94: seed uses the body page ($03:DA3B)
        new(  51, 935,  5,   6,   3,    3), // 95
        new( 880, 320, 14,  35,   9,   22), // 96
        new( 905, 320, 20,  28,  11,   23), // 97
        new( 930, 320, 16,  23,   8,   20), // 98
        new( 955, 320, 16,  33,  10,   21), // 99
        new( 980, 320,  8,   4,  -4,    3), // 100
        new(1005, 320,  8,   5,   4,    3), // 101
        new(1030, 320,  8,   4,  12,    1), // 102
        new( 810, 405,  5,   8,   3,    4), // 103
        new( 727, 422,  7,   8,   4,    4), // 104
        new( 737, 422,  8,   8,   4,    4), // 105
        new( 748, 422,  8,   7,   4,    4), // 106
        new( 837, 417,  8,   5,   4,    3), // 107
        new( 810, 397,  5,   8,   3,    4), // 108
        new( 728, 411,  6,   7,   3,    3), // 109
        new( 738, 411,  7,   7,   3,    4), // 110
        new( 748, 412,  7,   6,   4,    2), // 111
        new( 759, 412,  8,   5,   4,    2), // 112
    ];

    internal static void Precache(BaseEngine engine)
    {
        // $05:B7A0, B7C0 and B7E0. The sheet uses only indices 5..14 from the lightning row.
        int[] rgb =
        [
            0x305818, 0x609038, 0x98D058, 0xA02010, 0xC85020, 0xD88830, 0xF0C040, 0x1850A8,
            0x58A8E0, 0x602088, 0x9860C8, 0x584848, 0xA09088, 0xE0D0C0, 0x302820,
            0x085890, 0x0868A0, 0x0880B0, 0x0890C0, 0x10A8C8, 0x10B8D8, 0x10D0E8, 0x18E8F8, 0x98D0E8, 0xD8E8F8
        ];
        var colors = new Color[rgb.Length + 1];
        colors[0] = Color.Transparent;
        for (int i = 0; i < rgb.Length; ++i)
            colors[i + 1] = Color.FromBgra(0xFF000000u | (uint)rgb[i]);
        var charged = (Color[])colors.Clone();
        for (int i = 0; i < 15; ++i)
        {
            int red = System.Math.Min(0xF8, (rgb[i] >> 16) + 0x60);
            charged[i + 1] = Color.FromBgra(0xFF000000u | (uint)(red << 16 | (rgb[i] & 0xFFFF)));
        }
        var dark = (Color[])colors.Clone();
        Array.Fill(dark, Color.FromBgra(0xFF101010u), 16, 10);

        var combined = new Color[31];
        Array.Copy(colors, combined, 16);
        Array.Copy(charged, 1, combined, 16, 15);

        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, colors);
        engine.PrecachePalette(Palette(true), charged);
        engine.PrecachePalette(Dark, dark);
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(WireSpongeAtlas).Assembly, "WireSponge.png");
        try
        {
            PrepareCrops(sheet.CurrentTexture);
            var sequence = sheet.AddFrameSquence("Body");
            foreach (var c in Cuts)
                sequence.AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1);

            sheet.CurrentPalette = engine.PrecachePalette(ChargePalette, combined);
            var charge = sheet.AddFrameSquence("Charge");
            BuildCharge(sheet.CurrentTexture, c =>
                charge.AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1));
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    // The body frames have already been copied. Reuse the temporary texture for
    // one more red row per frame, leaving the two key colors untouched.
    private static void BuildCharge(ITexture source, Action<Cut> add)
    {
        var red = new Dictionary<int, int>();
        bool hasSheet = source != null && source.Width >= 1105 && source.Height >= 950;
        for (int pose = 34; pose <= 35; ++pose)
        {
            var cut = Cuts[pose];
            add(cut);
            for (int y = cut.Height - 1; y >= 0; --y)
            {
                if (hasSheet)
                    ColorRow(cut, y);
                add(cut);
            }
        }

        void ColorRow(Cut cut, int y)
        {
            var data = source.LockRectangle();
            try
            {
                if (data.DataPointer == IntPtr.Zero)
                    return;
                IntPtr At(int x, int row) => data.DataPointer + row * data.Pitch + x * sizeof(int);
                if (red.Count == 0)
                {
                    // Read the normal and powered swatches in the texture's own byte order.
                    for (int i = 1; i <= 15; i++)
                    {
                        int x = 987 + 7 * i;
                        red.TryAdd(Marshal.ReadInt32(At(x, 741)), Marshal.ReadInt32(At(x, 800)));
                    }
                }

                for (int x = 0; x < cut.Width; ++x)
                {
                    var pixel = At(cut.X + x, cut.Y + y);
                    if (red.TryGetValue(Marshal.ReadInt32(pixel), out int color))
                        Marshal.WriteInt32(pixel, color);
                }
            }
            finally { source.UnlockRectangle(); }
        }
    }

    private readonly record struct Piece(int X, int Y, int Width, int Height, int SourceX, int SourceY,
        bool Mirror = false, bool Flip = false);

    // The sheet's assembled examples overlap other sprites. Reassemble these poses
    // from isolated parts in the free upper-right area of the temporary texture.
    private static void PrepareCrops(ITexture source)
    {
        if (source == null || source.Width < 1105 || source.Height < 950)
            return;

        var data = source.LockRectangle();
        try
        {
            if (data.DataPointer == IntPtr.Zero) return;
            IntPtr At(int x, int y) => data.DataPointer + y * data.Pitch + x * sizeof(int);
            int background = Marshal.ReadInt32(At(0, 0));
            int tileKey = Marshal.ReadInt32(At(8, 890));

            void Compose(int pose, params Piece[] pieces)
            {
                var cut = Cuts[pose];
                foreach (var part in pieces)
                    for (int y = 0; y < part.Height; ++y)
                        for (int x = 0; x < part.Width; ++x)
                        {
                            int sx = part.SourceX + (part.Mirror ? part.Width - 1 - x : x);
                            int sy = part.SourceY + (part.Flip ? part.Height - 1 - y : y);
                            int color = Marshal.ReadInt32(At(sx, sy));
                            if (color != background && color != tileKey)
                                Marshal.WriteInt32(At(cut.X + part.X + x, cut.Y + part.Y + y), color);
                        }
            }

            // Ascending to the ceiling, in reverse OAM order.
            Compose(28, new Piece(25, 9, 7, 2, 340, 474),
                new Piece(17, 17, 7, 7, 8, 758),
                new Piece(23, 20, 12, 13, 9, 740),
                new Piece(21, 29, 16, 16, 8, 801),
                new Piece(13, 21, 8, 6, 53, 759, true),
                new Piece(12, 29, 8, 5, 80, 793),
                new Piece(5, 26, 7, 8, 54, 792),
                new Piece(19, 23, 7, 8, 63, 792, true),
                new Piece(20, 10, 16, 16, 59, 723),
                new Piece(20, 12, 8, 8, 110, 725),
                new Piece(28, 12, 8, 8, 118, 725),
                new Piece(19, 0, 16, 16, 17, 706),
                new Piece(34, 39, 8, 6, 35, 820, true),
                new Piece(16, 40, 8, 6, 35, 820),
                new Piece(37, 40, 13, 14, 394, 672, true),
                new Piece(8, 40, 13, 14, 394, 672),
                new Piece(33, 14, 8, 8, 17, 757),
                new Piece(34, 2, 8, 6, 43, 8),
                new Piece(34, 8, 8, 8, 195, 766),
                new Piece(35, 16, 7, 7, 196, 774),
                new Piece(1, 5, 6, 8, 229, 23),
                new Piece(0, 13, 7, 8, 189, 32),
                new Piece(6, 5, 6, 8, 229, 23, true),
                new Piece(6, 13, 7, 8, 189, 32, true),
                new Piece(4, 19, 7, 4, 9, 770),
                new Piece(4, 23, 7, 5, 193, 42),
                new Piece(11, 20, 5, 8, 200, 39));
            // Remove the split seam from the intact stance.
            Compose(42, new Piece(0, 0, 52, 56, 140, 631));
            for (int x = 11; x <= 17; x++)
                Marshal.WriteInt32(At(Cuts[42].X + x, Cuts[42].Y + 31), background);
            // Small split parts share sheet pixels with the head and body.
            Compose(55, new Piece(0, 1, 8, 6, 830, 33),
                new Piece(10, 0, 3, 1, 45, 8),
                new Piece(8, 1, 3, 1, 31, 404),
                new Piece(11, 1, 2, 1, 36, 19),
                new Piece(13, 1, 1, 1, 45, 8),
                new Piece(8, 2, 3, 1, 834, 35),
                new Piece(11, 2, 3, 1, 36, 20),
                new Piece(8, 3, 3, 1, 1039, 738),
                new Piece(11, 3, 2, 1, 37, 20),
                new Piece(8, 4, 4, 1, 837, 36),
                new Piece(8, 5, 3, 1, 37, 20),
                new Piece(8, 6, 1, 1, 45, 8));
            Compose(56, new Piece(0, 4, 8, 7, 142, 715),
                new Piece(4, 0, 3, 1, 45, 8),
                new Piece(3, 1, 5, 1, 40, 17),
                new Piece(2, 2, 7, 1, 32, 20),
                new Piece(1, 3, 8, 1, 671, 250));
            // $50 shaft, $52 point, $54 short arc and $56 impact halves.
            Compose(76, new Piece(1, 0, 13, 16, 582, 742),
                new Piece(0, 16, 15, 16, 42, 890));
            Compose(77, new Piece(0, 16, 13, 16, 582, 742),
                new Piece(1, 0, 13, 16, 582, 742, true),
                new Piece(0, 32, 13, 16, 582, 742),
                new Piece(0, 48, 15, 16, 42, 890, true));
            Compose(78, new Piece(2, 16, 13, 16, 582, 742, true),
                new Piece(1, 0, 13, 16, 582, 742),
                new Piece(2, 32, 13, 16, 582, 742, true),
                new Piece(1, 48, 13, 16, 582, 742),
                new Piece(2, 64, 13, 16, 582, 742, true),
                new Piece(0, 96, 15, 16, 42, 890),
                new Piece(1, 80, 13, 16, 582, 742));
            Compose(79, new Piece(0, 16, 13, 16, 582, 742),
                new Piece(1, 0, 13, 16, 582, 742, true),
                new Piece(0, 32, 13, 16, 582, 742),
                new Piece(1, 48, 13, 16, 582, 742, true),
                new Piece(0, 64, 13, 16, 582, 742),
                new Piece(1, 80, 13, 16, 582, 742, true),
                new Piece(0, 96, 13, 16, 582, 742),
                new Piece(1, 112, 13, 16, 582, 742, true),
                new Piece(0, 144, 15, 16, 42, 890, true),
                new Piece(0, 128, 13, 16, 582, 742));
            Compose(80, new Piece(7, 16, 13, 16, 582, 742, true),
                new Piece(6, 0, 13, 16, 582, 742),
                new Piece(7, 32, 13, 16, 582, 742, true),
                new Piece(6, 48, 13, 16, 582, 742),
                new Piece(7, 64, 13, 16, 582, 742, true),
                new Piece(6, 80, 13, 16, 582, 742),
                new Piece(7, 96, 13, 16, 582, 742, true),
                new Piece(6, 112, 13, 16, 582, 742),
                new Piece(7, 128, 13, 16, 582, 742, true),
                new Piece(0, 176, 13, 16, 576, 870),
                new Piece(13, 176, 13, 16, 576, 870, true),
                new Piece(6, 144, 13, 16, 582, 742),
                new Piece(7, 160, 13, 16, 582, 742, true));
            Compose(81, new Piece(7, 16, 13, 16, 582, 742, true),
                new Piece(7, 48, 13, 16, 582, 742, true),
                new Piece(9, 64, 9, 16, 29, 890),
                new Piece(9, 32, 9, 16, 29, 890),
                new Piece(9, 0, 9, 16, 29, 890),
                new Piece(13, 112, 13, 16, 576, 870, true),
                new Piece(0, 112, 13, 16, 576, 870),
                new Piece(7, 80, 13, 16, 582, 742, true),
                new Piece(9, 96, 9, 16, 29, 890));
            Compose(82, new Piece(6, 16, 13, 16, 582, 742),
                new Piece(8, 32, 9, 16, 29, 890, true),
                new Piece(8, 0, 9, 16, 29, 890, true),
                new Piece(0, 80, 13, 16, 576, 870),
                new Piece(13, 80, 13, 16, 576, 870, true),
                new Piece(6, 48, 13, 16, 582, 742),
                new Piece(8, 64, 9, 16, 29, 890, true));
            Compose(83, new Piece(9, 0, 9, 16, 29, 890),
                new Piece(13, 48, 13, 16, 576, 870, true),
                new Piece(0, 48, 13, 16, 576, 870),
                new Piece(7, 16, 13, 16, 582, 742, true),
                new Piece(9, 32, 9, 16, 29, 890));
            Compose(84, new Piece(0, 16, 13, 16, 576, 870),
                new Piece(13, 16, 13, 16, 576, 870, true),
                new Piece(8, 0, 9, 16, 29, 890, true));
            // Electric aura and short sparks.
            Compose(96, new Piece(2, 0, 4, 8, 8, 924),
                new Piece(10, 27, 4, 8, 8, 924, true, true),
                new Piece(0, 22, 8, 4, 17, 926, true));
            Compose(97, new Piece(0, 10, 6, 8, 27, 924),
                new Piece(12, 18, 6, 8, 27, 924),
                new Piece(8, 24, 8, 4, 44, 926),
                new Piece(12, 0, 8, 4, 17, 926, true));
            Compose(98, new Piece(0, 15, 6, 8, 27, 924, false, true),
                new Piece(10, 7, 6, 8, 27, 924, true),
                new Piece(3, 0, 8, 4, 44, 926));
            Compose(99, new Piece(4, 25, 4, 8, 8, 924, false, true),
                new Piece(12, 0, 4, 8, 35, 924, true),
                new Piece(0, 2, 8, 5, 53, 925, true));
            Compose(100, new Piece(0, 0, 8, 4, 44, 926, true));
            Compose(101, new Piece(0, 0, 8, 5, 53, 925, true));
            Compose(102, new Piece(0, 0, 8, 4, 44, 926, true));
        }
        finally { source.UnlockRectangle(); }
    }
}
