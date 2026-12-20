using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X2;

/// <summary>X2 Flame Stag. Assembly indices select poses, including the independently anchored fire.</summary>
public static class FlameStagAtlas
{
    internal const string Sheet = "X2.FlameStag";
    internal static string Palette(bool powered) => powered ? Sheet + ".Powered" : Sheet;

    public readonly record struct Cut(int X, int Y, int Width, int Height, int HotspotX, int HotspotY);
    public static Cut Body(int image) => BodyCuts[image];
    public static Cut Effect(int image) => EffectCuts[image];

    // Group $58, selectors 0..22 used by the stage encounter.
    private static readonly Cut[] BodyCuts =
    [
        new(  8,   9, 47, 50,  23,  23), // 0
        new(  7, 216, 48, 49,  24,  22), // 1
        new(793, 573, 28,  8,  14,   5), // 2
        new(832, 572, 32,  8,  16,   6), // 3
        new(874, 567, 28,  8,  15,  11), // 4
        new(915, 565, 28,  4,  15,  13), // 5
        new(119,   9, 47, 50,  23,  23), // 6
        new( 63, 367, 46, 49,  22,  22), // 7
        new(131, 365, 32, 47,  14,  24), // 8
        new(176, 361, 32, 50,  14,  28), // 9
        new(220, 358, 32, 50,  15,  31), // 10
        new(262, 357, 34, 48,  18,  32), // 11
        new( 16, 442, 59, 42,  27,  11), // 12
        new(811, 600, 16,  6,   8,   3), // 13
        new(852, 597, 16,  7,   3,   6), // 14
        new(894, 593, 12,  8,  -3,  10), // 15
        new(934, 592, 12,  5,  -7,  11), // 16
        new(421, 275, 37, 67,  27,  40), // 17
        new(116, 217, 44, 48,  21,  21), // 18
        new( 62, 216, 46, 49,  23,  22), // 19
        new(222, 217, 52, 48,  22,  21), // 20
        new(282, 216, 43, 49,  21,  22), // 21
        new(333, 225, 52, 40,  29,  13), // 22
        new(393, 227, 56, 38,  30,  11), // 23
        new(457, 228, 62, 37,  36,  10), // 24
        new( 10, 302, 56, 39,  32,  12), // 25
        new( 74, 296, 52, 45,  36,  18), // 26
        new(134, 297, 51, 44,  37,  17), // 27
        new(193, 296, 51, 45,  37,  18), // 28
        new(252, 291, 47, 51,  34,  24), // 29
        new(307, 291, 53, 51,  39,  24), // 30
        new(368, 285, 45, 57,  34,  30), // 31
        new( 88, 429, 59, 64,  24,  26), // 32
        new(138, 512, 60, 63,  30,  26), // 33
        new( 10,  92, 48, 41,  29,  17), // 34
        new( 66,  89, 60, 43,  29,  20), // 35
        new(134,  69, 34, 63,  13,  38), // 36
        new(176,  70, 35, 59,  12,  36), // 37
        new(219,  73, 48, 57,  20,  35), // 38
        new(275,  71, 51, 54,  22,  29), // 39
        new(334,  70, 52, 57,  28,  28), // 40
        new( 15, 514, 35, 63,  21,  38), // 41
        new( 58, 508, 28, 70,  13,  46), // 42
        new( 94, 505, 28, 73,  13,  49), // 43
        new( 62, 150, 34, 56,  13,  32), // 44
        new(104, 165, 46, 40,  24,  16), // 45
        new(158, 168, 44, 36,  24,  12), // 46
        new(560,  36, 28, 73,  17,  33), // 47
        new(626,  36, 60, 63,  30,  37), // 48
        new(692,  36, 45, 36,  21,  20), // 49
        new(758,  36, 35, 63,  16,  34), // 50
        new( 10, 587, 39, 56,  23,  29), // 51
        new( 57, 592, 43, 49,  18,  30), // 52
        new(  8,   9, 47, 50,  23,  23), // 53
        new(560, 128,  9, 13,   5,   7), // 54
        new(596, 128,  7, 11,   4,  10), // 55
        new(632, 128,  7, 11,   4,  15), // 56
        new(668, 128,  7,  4,   4,  18), // 57
    ];

    // Group $59. Multiple poses can use identical pixels with different pivots.
    private static readonly Cut[] EffectCuts =
    [
        new(538, 246,  6,  7,  -2,  12), // 0
        new(552, 242, 14, 14,   2,  15), // 1
        new(574, 242, 14, 13,   0,  15), // 2
        new(596, 241, 21, 14,  -2,  18), // 3
        new(596, 241, 21, 14,  -9,  19), // 4
        new(625, 242, 14, 13, -16,  20), // 5
        new(704, 128, 23, 12,   0,  18), // 6
        new(647, 241, 23, 12,  10,  15), // 7
        new(647, 241, 23, 12,  18,   9), // 8
        new(647, 241, 23, 12,  26,   2), // 9
        new(679, 241, 22, 14,   8,   7), // 10
        new(709, 240, 24, 15,   9,   8), // 11
        new(741, 240, 23, 15,   8,   8), // 12
        new(772, 241, 22, 12,  11,   7), // 13
        new(538, 246,  6,  7,  -2,  11), // 14
        new(552, 242, 14, 14,   3,  13), // 15
        new(574, 242, 14, 13,   2,  13), // 16
        new(597, 315, 21, 12,  10,  13), // 17
        new(625, 314, 15, 12,  35,   5), // 18
        new(803, 242, 29, 12,   9,   4), // 19
        new(840, 242, 30, 12,   7,   4), // 20
        new(878, 243, 21, 11,   6,   3), // 21
        new(907, 242, 26, 12,   7,   4), // 22
        new(773, 309, 11, 20,   8,   8), // 23
        new(792, 309, 11, 19,   7,   6), // 24
        new(811, 309, 11, 21,   7,   5), // 25
        new(830, 308, 12, 26,   8,   6), // 26
        new(740, 128, 16, 38,   8,  22), // 27
        new(211, 460, 16, 22,   8,   8), // 28
        new(187, 462, 16, 22,   8,   6), // 29
        new(259, 466, 16, 18,   8,   2), // 30
        new(235, 471, 16, 12,   8,  -3), // 31
        new(307, 475, 16,  9,   8,  -7), // 32
        new(283, 478, 16,  6,   8, -10), // 33
        new(345, 469, 12,  8,   6,  22), // 34
        new(366, 467, 12,  6,   6,  24), // 35
        new(388, 466, 10,  5,   5,  25), // 36
        new(345, 469, 12,  8,   6,  17), // 37
        new(366, 467, 12,  6,   6,  19), // 38
        new(388, 466, 10,  5,   5,  20), // 39
        new(345, 469, 12,  8,   6,  15), // 40
        new(366, 467, 12,  6,   6,  17), // 41
        new(388, 466, 10,  5,   5,  18), // 42
    ];

    internal static void Precache(BaseEngine engine)
    {
        // Only fire actors select the powered palette. They share one yellow with the body.
        int[] rgb =
        [
            0xE0E0E0, 0xA8D8E0, 0x30A8C0, 0x585870, 0x384058, 0xF8D000, 0xF08000, 0xD04800,
            0xA03020, 0xA08048, 0x785828, 0xE050B8, 0x9860E8, 0x00F058, 0x303030,
            0xF0F0F0, 0xF09000, 0xD05808, 0xB83810
        ];
        var colors = new Color[rgb.Length + 1];
        colors[0] = Color.Transparent;
        for (int i = 0; i < rgb.Length; i++)
            colors[i + 1] = Color.FromBgra(0xFF000000u | (uint)rgb[i]);
        var powered = (Color[])colors.Clone();
        powered[6] = colors[2];
        powered[17] = colors[3];
        powered[18] = Color.FromBgra(0xFF3870C8u);
        powered[19] = Color.FromBgra(0xFF4840D8u);
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, colors);
        engine.PrecachePalette(Palette(true), powered);
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(FlameStagAtlas).Assembly, "FlameStag.png");
        try
        {
            PrepareCrops(sheet.CurrentTexture);
            Add("Body", BodyCuts);
            Add("Effect", EffectCuts);
        }
        finally { sheet.ReleaseCurrentTexture(); }

        void Add(string name, Cut[] cuts)
        {
            var sequence = sheet.AddFrameSquence(name);
            foreach (var c in cuts)
                sequence.AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1);
        }
    }

    // The supplied sheet omits the inverted grab and stores some particles separately.
    // Use empty space in the temporary source so a pose never modifies its upright alias.
    private static void PrepareCrops(ITexture source)
    {
        if (source == null || source.Width < 960 || source.Height < 915)
            return;

        var data = source.LockRectangle();
        try
        {
            if (data.DataPointer == IntPtr.Zero) return;
            void Copy(Cut target, int left, int top, bool inverted, params (int X, int Y, int Width, int Height, int SrcX, int SrcY)[] pieces)
            {
                int width = target.Width, height = target.Height;
                var pixels = new int[width * height];
                Read(0, 0, width, height, left, top);
                foreach (var p in pieces)
                    Read(p.X, p.Y, p.Width, p.Height, p.SrcX, p.SrcY);
                if (inverted) Array.Reverse(pixels);
                for (int row = 0; row < height; row++)
                    Marshal.Copy(pixels, row * width, At(target.X, target.Y + row), width);

                IntPtr At(int x, int y) => data.DataPointer + y * data.Pitch + x * sizeof(int);
                void Read(int x, int y, int w, int h, int sx, int sy)
                {
                    for (int row = 0; row < h; row++)
                        Marshal.Copy(At(sx, sy + row), pixels, (y + row) * width + x, w);
                }
            }

            // $0D:9C98 poses 49 and 50 reposition the boot and fist before turning over.
            Copy(Body(47), 94, 505, true);
            Copy(Body(48), 138, 512, true);
            Copy(Body(49), 158, 168, true,
                (23, 26, 22, 10, 600, 50),
                (26, 26, 15, 8, 130, 197),
                (33, 18, 8, 8, 137, 189),
                (32, 24, 1, 2, 136, 195),
                (31, 25, 1, 1, 135, 196),
                (41, 18, 1, 8, 145, 189),
                (41, 26, 4, 8, 146, 197));
            Copy(Body(50), 15, 514, true,
                (21, 18, 7, 9, 36, 531),
                (23, 22, 12, 7, 38, 535),
                (25, 29, 10, 1, 40, 542),
                (28, 18, 1, 4, 43, 531),
                (21, 28, 2, 1, 36, 541),
                (24, 17, 4, 1, 247, 89),
                (29, 19, 2, 1, 26, 13),
                (30, 20, 2, 1, 32, 17),
                (32, 21, 1, 1, 26, 13),
                (34, 22, 1, 1, 600, 50));
            Copy(Body(54), 222, 522, true);
            Copy(Body(55), 241, 527, true,
                (1, 8, 2, 3, 243, 535));
            Copy(Body(56), 259, 532, true,
                (1, 8, 3, 3, 258, 540));
            Copy(Body(57), 277, 542, true);
            Copy(Effect(6), 647, 241, false,
                (15, 0, 8, 7, 662, 240));
            Copy(Effect(27), 163, 446, false,
                (0, 0, 16, 8, 343, 469));
        }
        finally { source.UnlockRectangle(); }
    }
}
