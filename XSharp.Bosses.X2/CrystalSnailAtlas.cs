using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X2;

public static class CrystalSnailAtlas
{
    public const string Sheet = "X2.CrystalSnail";

    public readonly record struct Cut(int X, int Y, int Width, int Height, int HotspotX, int HotspotY);
    public static Cut Body(int pose) => Cuts[pose];
    public static Cut Shot(int pose) => Cuts[52 + pose];

    private static readonly Cut[] Cuts =
    [
        // $2E body and loose shell
        new(254, 12, 42, 44, 22, 22),
        new(58, 69, 42, 43, 22, 21),
        new(108, 70, 43, 42, 22, 20),
        new(417, 178, 44, 48, 24, 22),
        new(208, 174, 42, 52, 22, 26),
        new(257, 174, 43, 52, 23, 26),
        new(308, 174, 43, 52, 23, 25),
        new(359, 177, 50, 49, 30, 23),
        new(8, 236, 42, 44, 22, 22),
        new(58, 234, 43, 47, 18, 23),
        new(109, 234, 42, 47, 16, 24),
        new(8, 68, 42, 44, 22, 22),
        new(260, 68, 39, 44, 17, 22),
        new(307, 68, 38, 44, 21, 22),
        new(8, 122, 42, 42, 28, 20),
        new(518, 103, 51, 42, 39, 20),
        new(203, 15, 43, 41, 20, 19),
        new(153, 18, 42, 38, 20, 16),
        new(103, 17, 42, 39, 22, 17),
        new(54, 18, 41, 39, 21, 16),
        new(304, 11, 42, 45, 22, 23),
        new(8, 180, 41, 40, 21, 16),
        new(57, 178, 42, 44, 22, 17),
        new(107, 178, 42, 44, 20, 16),
        new(157, 178, 43, 46, 20, 19),
        new(353, 70, 42, 42, 28, 20),
        new(159, 66, 42, 46, 21, 24),
        new(209, 66, 43, 46, 22, 24),
        new(353, 70, 42, 42, 30, 20),
        new(520, 154, 44, 28, 18, 3),
        new(570, 154, 41, 27, 17, 13),
        new(618, 154, 33, 30, 8, 22),
        new(8, 316, 37, 40, 22, 18),
        new(662, 154, 37, 39, 22, 17),
        new(53, 320, 37, 36, 22, 14),
        new(98, 310, 42, 44, 24, 18),
        new(308, 316, 37, 40, 22, 18),
        new(353, 313, 35, 43, 18, 19),
        new(396, 315, 35, 41, 16, 18),
        new(160, 315, 32, 41, 17, 19),
        new(200, 313, 34, 43, 17, 21),
        new(242, 318, 46, 36, 33, 15),
        new(708, 154, 16, 16, 8, 8),
        new(181, 494, 18, 18, 9, 9),
        new(61, 479, 36, 34, 18, 16),
        new(98, 484, 35, 35, 16, 19),
        new(212, 493, 22, 20, 11, 10),
        new(244, 492, 24, 22, 12, 11),
        // $2F rotating shell
        new(8, 24, 38, 32, 23, 10),
        new(8, 24, 38, 32, 23, 12),
        new(8, 24, 38, 32, 23, 17),
        new(8, 24, 38, 32, 23, 17),
        // $30 crystals
        new(79, 143, 15, 12, 8, 6),
        new(98, 140, 16, 16, 8, 7),
        new(118, 140, 12, 16, 6, 7),
        new(134, 140, 16, 16, 8, 7),
        new(154, 143, 15, 12, 8, 6),
        new(193, 141, 13, 16, 6, 9),
        new(173, 140, 16, 16, 8, 9),
        new(236, 547, 16, 16, 8, 8),
        new(253, 548, 15, 15, 8, 8),
        new(270, 562, 30, 1, 15, 1),
        new(302, 523, 32, 40, 16, 20),
        new(335, 523, 32, 40, 16, 20),
        new(368, 555, 8, 8, 4, 4),
        new(250, 144, 5, 3, 4, 0),
        new(247, 144, 22, 12, 11, 8),
        new(221, 153, 18, 3, 9, -1),
        new(277, 153, 24, 3, 12, -1),
        new(314, 134, 3, 20, 4, 10),
        new(325, 133, 12, 22, 4, 11),
        new(345, 132, 3, 24, 4, 12),
    ];

    internal static void Precache(BaseEngine engine)
    {
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        var colors = Colors(
            0x80C0F0, 0x5880E0, 0x3860A0, 0xC04820, 0xF880F8, 0x804028,
            0x28F860, 0x18A048, 0xF0D050, 0xF08038, 0xF0F0F0, 0xB0B0B0,
            0x686868, 0x302820, 0xB0A8F0, 0x8090D8, 0x8068C8, 0x6858B8,
            0x5048A8, 0x383898, 0x203088, 0x98C8E8, 0xD04018, 0xF07048);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, colors);
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(CrystalSnailAtlas).Assembly, "CrystalSnail.png");
        var body = sheet.AddFrameSquence("Body");
        var shot = sheet.AddFrameSquence("Shot");
        using var pages = typeof(CrystalSnailAtlas).Assembly.GetManifestResourceStream("Objects/X2/CrystalSnailShell.bin");
        try
        {
            PrepareCrops(sheet.CurrentTexture);
            for (int i = 0; i < Cuts.Length; i++)
            {
                if (i is >= 48 and < 52 && pages != null) continue;
                var c = Cuts[i];
                (i < 52 ? body : shot).AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1);
            }

            PrepareRetainedTile(engine, sheet, body, colors);
            if (pages == null) return;
            var packed = new byte[2 * 0x480];
            pages.ReadExactly(packed);
            // The original cuts have already been copied to their individual
            // textures. A backend without a second atlas can reuse this one.
            if (engine.CreateAtlasSource(48, 96) is { } staging)
            {
                sheet.ReleaseCurrentTexture();
                sheet.CurrentTexture = staging;
            }
            else if (!sheet.Precache || sheet.CurrentTexture is not { Width: >= 48, Height: >= 96 })
            {
                for (int i = 48; i < 52; i++)
                {
                    var c = Cuts[i];
                    body.AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1);
                }
                return;
            }

            var texture = sheet.CurrentTexture;
            var rect = texture.LockRectangle();
            try
            {
                for (int y = 0; rect.DataPointer != IntPtr.Zero && y < 96; y++)
                for (int x = 0; x < 48; x++)
                {
                    int color = CrystalSnailShellPixels.PaletteIndex(packed, y * 48 + x);
                    Marshal.WriteInt32(rect.DataPointer, y * rect.Pitch + x * sizeof(int), colors[color].ToBgra());
                }
            }
            finally { texture.UnlockRectangle(); }

            // $0E:D85D..D8CC. The two direct poses sit seven and five
            // pixels below the origin. Both rotating pages pivot at 24,24.
            body.AddFrame(24, 17, 0, 0, 48, 48, 1);
            body.AddFrame(24, 19, 0, 0, 48, 48, 1);
            body.AddFrame(24, 24, 0, 0, 48, 48, 1);
            body.AddFrame(24, 24, 0, 48, 48, 48, 1);
            CrystalSnailShellPixels.Attach(sheet, body, packed);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    internal const string Retained = "BodyWithFlyby";
    private const int FlybyOffset = 0x400;

    internal static bool HasRetainedTile(BaseEngine engine, SpriteSheet sheet, int pose) =>
        pose == 19 && sheet?.ContainsFrameSequence(Retained) == true &&
        engine.X2ObjectGraphicsTask?.ResidentTile(engine.CurrentStage, 0x1F6) is (0x21, FlybyOffset);

    private static void PrepareRetainedTile(BaseEngine engine, SpriteSheet sheet, SpriteSheet.FrameSequence body, Color[] colors)
    {
        // The last entry of pose 19 uses tile $F6 on OBJ page one.
        // Keep the plain cut available when the previous writer is unknown.
        const string path = "Objects/X2/IntroFlyby.bin";
        if (!sheet.Precache || sheet.CurrentTexture is not { Width: >= 910, Height: >= 570 } texture ||
            !engine.AssetExistsForPrecache(path)) return;
        using var stream = engine.OpenAssetForPrecache(path);
        byte[] tile = ReadBacking(stream);
        if (tile.Length == 0)
        {
            engine.LogWarning($"Incomplete {path}. Using the foreground alone.", Sheet);
            return;
        }
        var c = Cuts[19];
        var data = texture.LockRectangle();
        try
        {
            if (data.DataPointer == IntPtr.Zero) return;
            int empty = Marshal.ReadInt32(data.DataPointer);
            for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
            {
                var address = data.DataPointer + (c.Y + c.HotspotY + y) * data.Pitch +
                    (c.X + c.HotspotX - 20 + x) * sizeof(int);
                if (Marshal.ReadInt32(address) != empty) continue;
                int row = 2 * y, bit = 7 - x;
                int ink = (tile[row] >> bit & 1) | (tile[row + 1] >> bit & 1) << 1 |
                    (tile[row + 16] >> bit & 1) << 2 | (tile[row + 17] >> bit & 1) << 3;
                if (ink != 0) Marshal.WriteInt32(address, colors[ink].ToBgra());
            }
        }
        finally { texture.UnlockRectangle(); }

        // Share the preceding frames so the animation keeps its original pose index.
        var retained = sheet.AddFrameSquence(Retained);
        for (int i = 0; i < 19; i++) retained.Add(body[i]);
        retained.AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1);
    }

    private static byte[] ReadBacking(Stream stream)
    {
        // The 32-byte palette precedes the decoded bytes of resource $21.
        Span<byte> data = stackalloc byte[32 + FlybyOffset + 32];
        return stream.ReadAtLeast(data, data.Length, throwOnEndOfStream: false) == data.Length
            ? data[^32..].ToArray() : [];
    }

    private static Color[] Colors(params int[] rgb)
    {
        var colors = new Color[rgb.Length + 1];
        colors[0] = Color.Transparent;
        for (int i = 0; i < rgb.Length; i++)
            colors[i + 1] = Color.FromBgra(0xFF000000u | (uint)rgb[i]);
        return colors;
    }

    // Rebuild the few assemblies that the supplied sheet shows only in pieces.
    private static void PrepareCrops(ITexture source)
    {
        if (source == null || source.Width < 910 || source.Height < 570) return;
        var data = source.LockRectangle();
        try
        {
            if (data.DataPointer == IntPtr.Zero) return;
            IntPtr At(int x, int y) => data.DataPointer + y * data.Pitch + x * sizeof(int);
            int Read(int x, int y) => Marshal.ReadInt32(At(x, y));
            void Put(Cut c, int x, int y, int value) => Marshal.WriteInt32(At(c.X + x, c.Y + y), value);
            int empty = Read(0, 0);
            int white = Read(329, 13);
            int blue = Read(323, 12);
            int orange = Read(188, 494);
            int yellow = Read(321, 14);

            // $2E pose 19. The front tile ($08) starts two pixels above
            // and left of $F6. Recover their intersection from pose 18,
            // where the same tile is visible without that backing.
            var opening = Cuts[19];
            var front = Cuts[18];
            for (int y = 2; y < 8; y++)
            for (int x = 2; x < 8; x++)
                Put(opening, opening.HotspotX - 22 + x, opening.HotspotY - 2 + y,
                    Read(front.X + front.HotspotX - 24 + x, front.Y + front.HotspotY - 8 + y));

            var spit = Cuts[15];
            for (int y = 0; y < spit.Height; y++)
                for (int x = 0; x < spit.Width; x++)
                    Put(spit, x, y, x < 9 ? empty : Read(x - 1, 122 + y));
            Put(spit, 1, 17, white);
            Put(spit, 0, 19, white);
            Put(spit, 1, 19, white);
            Put(spit, 5, 19, white);
            Put(spit, 3, 21, white);

            // Shell-less crouch combines the torso of pose 32 with pose 1's boots.
            var crouch = Cuts[33];
            for (int y = 0; y < crouch.Height; y++)
                for (int x = 0; x < crouch.Width; x++)
                    Put(crouch, x, y, y < 29 ? Read(8 + x, 316 + y) : Read(58 + x, 73 + y));
            Put(crouch, 30, 29, empty);
            Put(crouch, 13, 30, Read(333, 13));
            Put(crouch, 21, 31, empty);

            // $0E:D3E1..D440, four spark parts in native draw order.
            for (int pose = 29; pose <= 31; pose++)
            {
                var c = Cuts[pose];
                for (int y = 0; y < c.Height; y++)
                    for (int x = 0; x < c.Width; x++)
                        Put(c, x, y, empty);
            }
            Spark(29, 5, 17, 0x2E, 0x00);
            Spark(29, 3, -3, 0x4F, 0xC0);
            Spark(29, 19, -4, 0x2E, 0x00);
            Spark(29, -19, 17, 0x2E, 0x40);
            Spark(29, 11, -2, 0x2E, 0x00);
            Spark(29, -5, -5, 0x2E, 0x00);
            Spark(29, -13, -2, 0x2E, 0x00);
            Spark(29, -3, 17, 0x4F, 0x00);
            Spark(30, 7, 9, 0x4F, 0xC0);
            Spark(30, -9, 6, 0x4D, 0xC0);
            Spark(30, -17, 8, 0x2E, 0x00);
            Spark(30, -3, -15, 0x2E, 0x00);
            Spark(30, 13, -15, 0x4F, 0x00);
            Spark(30, 21, -15, 0x5B, 0x00);
            Spark(30, -11, -13, 0x4D, 0x00);
            Spark(30, -1, 6, 0x2E, 0x00);
            Spark(30, 15, 6, 0x2E, 0x00);
            Spark(31, 18, -23, 0x2E, 0x00);
            Spark(31, 2, -22, 0x4D, 0x00);
            Spark(31, 10, -25, 0x4F, 0x00);
            Spark(31, -6, -24, 0x2E, 0x40);
            Spark(31, 0, 0, 0x4F, 0x00);
            Spark(31, -8, 1, 0x2E, 0x00);

            void Spark(int pose, int left, int top, int tile, int flags)
            {
                var c = Cuts[pose];
                string mask = tile switch
                {
                    0x2E => "..................b.......w......wbw..w.wb..w...................",
                    0x4F => ".........................b...b..bw...w..w.wbw.w.w..w...w...b....",
                    0x4D => ".......b.......wb.....bw.w....wb..wwwbw.....bwb......w..........",
                    0x5B => "..................b.......w......ww.....w.w.......w.......b.....",
                    _ => throw new ArgumentOutOfRangeException(nameof(tile))
                };
                for (int i = 0; i < mask.Length; i++)
                {
                    if (mask[i] == '.') continue;
                    int x = (flags & 0x40) == 0 ? i % 8 : 7 - i % 8;
                    int y = (flags & 0x80) == 0 ? i / 8 : 7 - i / 8;
                    Put(c, c.HotspotX + left + x, c.HotspotY + top + y, mask[i] == 'w' ? white : blue);
                }
            }

            // The first shell trail is the four reflected quadrants of tile $73.
            const string trail = ".....oyy" +
                                 "...oywww" +
                                 "..ywwwww" +
                                 ".owwwwww" +
                                 ".ywwwwww" +
                                 "owwwwwww" +
                                 "ywwwwwww" +
                                 "ywwwwwww";
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                {
                    int i = System.Math.Min(x, 15 - x);
                    int j = System.Math.Min(y, 15 - y);
                    Put(Cuts[42], x, y, trail[j * 8 + i] switch
                    {
                        'w' => white,
                        'y' => yellow,
                        'o' => orange,
                        _ => empty
                    });
                }
        }
        finally { source.UnlockRectangle(); }
    }
}
