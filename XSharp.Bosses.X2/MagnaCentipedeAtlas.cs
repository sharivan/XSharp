using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X2;

public static class MagnaCentipedeAtlas
{
    public const string Sheet = "X2.MagnaCentipede";

    public readonly record struct Cut(int X, int Y, int Width, int Height, int HotspotX, int HotspotY);
    public static Cut Body(int pose) => Cuts[pose];

    private static readonly Cut[] Cuts =
    [
        // $3F body
        new(8, 586, 53, 40, 26, 19),
        new(16, 659, 45, 37, 18, 16),
        new(69, 666, 48, 30, 21, 9),
        new(125, 639, 42, 58, 28, 37),
        new(175, 648, 46, 49, 28, 35),
        new(235, 634, 35, 67, 21, 44),
        new(278, 665, 56, 31, 28, 10),
        new(344, 662, 24, 33, 14, 24),
        new(376, 663, 29, 30, 20, 25),
        new(191, 590, 44, 36, 18, 15),
        new(243, 580, 53, 46, 27, 25),
        new(304, 581, 51, 45, 25, 24),
        new(130, 586, 53, 40, 26, 19),
        new(69, 586, 53, 40, 26, 19),
        // Unused selector 7, absent from this sheet
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        // Body with separately animated tail
        new(69, 108, 43, 53, 12, 32),
        new(362, 580, 50, 46, 24, 25),
        new(120, 107, 42, 54, 12, 33),
        new(179, 113, 44, 48, 13, 27),
        new(231, 113, 44, 48, 13, 27),
        new(19, 276, 42, 57, 12, 36),
        new(69, 285, 44, 48, 13, 27),
        new(123, 285, 44, 48, 13, 27),
        new(175, 288, 44, 45, 13, 24),
        new(450, 291, 49, 42, 18, 21),
        new(507, 291, 50, 42, 19, 21),
        new(279, 291, 49, 42, 18, 21),
        new(336, 291, 49, 42, 18, 21),
        new(565, 291, 46, 42, 18, 21),
        new(19, 445, 42, 46, 14, 25),
        new(69, 433, 47, 58, 12, 37),
        new(239, 433, 47, 58, 12, 37),
        new(124, 433, 47, 58, 12, 37),
        new(179, 435, 48, 56, 12, 35),
        new(68, 720, 40, 41, 21, 22),
        // Unused selectors 21 and 22, empty native assemblies
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        new(700, 700, 1, 1, 0, 0),
        // Shots
        new(157, 908, 8, 8, 4, 4),
        new(167, 909, 6, 6, 3, 3),
        new(175, 908, 8, 8, 4, 4),
        new(25, 833, 16, 10, 7, 5),
        new(48, 833, 20, 10, 10, 5),
        new(640, 300, 16, 10, 9, 5),
        new(640, 312, 11, 10, 6, 5),
        new(75, 833, 16, 10, 7, 5),
        new(640, 336, 16, 10, 9, 5),
        new(11, 833, 11, 10, 5, 5),
        new(98, 833, 20, 10, 10, 5),
        new(59, 850, 16, 10, 8, 5),
        // Detached tail assemblies
        new(640, 0, 19, 34, -7, 50),
        new(682, 0, 27, 25, 4, 41),
        new(724, 0, 20, 35, 9, 45),
        new(766, 0, 21, 34, 7, 41),
        new(808, 0, 35, 19, 8, 21),
        new(640, 42, 24, 40, 9, 27),
        new(682, 42, 37, 14, 9, 34),
        new(724, 42, 24, 35, 7, 58),
        new(766, 42, 27, 30, 10, 10),
        new(808, 42, 26, 27, 11, 26),
        new(640, 84, 25, 31, 12, 21),
        new(682, 84, 22, 33, 16, 41),
        new(724, 84, 18, 36, 9, 43),
        new(766, 84, 20, 35, 7, 42),
        new(808, 84, 19, 35, 10, 44),
        new(640, 126, 19, 37, 7, 48),
        new(682, 126, 25, 31, -4, 45),
        new(724, 126, 33, 22, -6, 27),
        new(766, 126, 24, 32, -7, 48),
        new(808, 126, 20, 33, 6, 40),
        new(640, 168, 33, 23, -6, 25),
        new(682, 168, 22, 37, -5, 22),
        new(724, 168, 23, 34, -6, 22),
        new(766, 168, 22, 34, -5, 50),
        new(808, 168, 23, 31, -5, 45),
        new(640, 210, 24, 29, -5, 43),
        new(682, 210, 24, 30, 3, 41),
        new(724, 210, 24, 29, 4, 40),
        new(766, 210, 24, 31, 4, 42),
        new(808, 210, 22, 31, 2, 42),
        new(640, 252, 24, 31, -7, 46),
        new(682, 252, 23, 31, -7, 45),
        new(724, 252, 24, 31, -3, 45),
        // Combined poses
        new(8, 18, 53, 64, 26, 43),
        new(69, 8, 42, 74, 12, 53),
        new(119, 14, 44, 68, 13, 47),
        new(171, 18, 44, 64, 13, 43),
        // $42 teleport, with and without tail
        new(8, 951, 36, 54, 6, 33),
        new(8, 1008, 32, 54, 6, 33),

    ];

    internal static void Precache(BaseEngine engine)
    {
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, new Color[]
        {
            Color.Transparent,
            Color.FromBgra(0xFF681048u), Color.FromBgra(0xFF982870u), Color.FromBgra(0xFFD04898u),
            Color.FromBgra(0xFF282080u), Color.FromBgra(0xFF5038B0u), Color.FromBgra(0xFF8058E8u),
            Color.FromBgra(0xFFC07028u), Color.FromBgra(0xFFD8A840u), Color.FromBgra(0xFFF8E858u),
            Color.FromBgra(0xFF108828u), Color.FromBgra(0xFF30E068u), Color.FromBgra(0xFF6080E8u),
            Color.FromBgra(0xFF98B0F0u), Color.FromBgra(0xFFD8D0E0u), Color.FromBgra(0xFF281820u)
        });
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(MagnaCentipedeAtlas).Assembly, "MagnaCentipede.png");
        try
        {
            PrepareCrops(sheet.CurrentTexture);
            var body = sheet.AddFrameSquence("Body");
            foreach (var c in Cuts)
                body.AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1);
            AppendTeleportFrames(body, sheet.CurrentTexture);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    // $04:B740 issues CX4 page $0B for a 40x56 source. At entry and on
    // return the command walks the even samples backwards. Departure
    // visits 0..59. Existing pose numbers (including projectiles) stay put.
    private const int Width = 40, Height = 56, Samples = 61, Columns = 16;
    internal static int TeleportFrame(int pose, int scaleX) =>
        Cuts.Length + (pose - 99) * Samples + (scaleX - 256) / 30;

    private static void AppendTeleportFrames(XSharp.Engine.Graphics.SpriteSheet.FrameSequence body, ITexture texture)
    {
        // The original 101 frames have already been copied. Reuse the top
        // of the disposable atlas, away from both source cuts at the bottom.
        if (texture is { Width: >= 850, Height: >= 1070 })
        {
            var data = texture.LockRectangle();
            try
            {
                if (data.DataPointer != IntPtr.Zero)
                {
                    int background = Marshal.ReadInt32(data.DataPointer);
                    int[] source = new int[Width * Height], target = new int[Width * Height];
                    for (int variant = 0; variant < 2; variant++)
                    {
                        var cut = Cuts[99 + variant];
                        Array.Fill(source, background);
                        // Both PNG crops omit the two empty rows above the pose.
                        for (int y = 0; y < cut.Height; y++)
                            Marshal.Copy(data.DataPointer + (cut.Y + y) * data.Pitch + cut.X * 4,
                                source, (y + 2) * Width, cut.Width);
                        for (int i = 0; i < Samples; i++)
                        {
                            Scatter(source, target, background, variant == 0, i);
                            int frame = variant * Samples + i;
                            int left = frame % Columns * Width, top = frame / Columns * Height;
                            for (int y = 0; y < Height; y++)
                                Marshal.Copy(target, y * Width, data.DataPointer + (top + y) * data.Pitch + left * 4, Width);
                        }
                    }
                }
            }
            finally { texture.UnlockRectangle(); }
        }

        for (int frame = 0; frame < Samples * 2; frame++)
            body.AddFrame(7, 35, frame % Columns * Width, frame / Columns * Height, Width, Height, 1);
    }

    private static void Scatter(int[] source, int[] pixels, int empty, bool tail, int sample)
    {
        Array.Fill(pixels, empty);
        int scaleX = 256 + sample * 30, scaleY = 256 + sample * 42;
        for (int y = 0; y < Height; y++)
        {
            int v = 28 + (((y - 28) * scaleY) >> 8);
            if ((uint)v >= Height) continue;
            for (int x = 0; x < Width; x++)
            {
                int u = 20 + (((x - 20) * scaleX) >> 8);
                if ((uint)u >= Width) continue;
                // $0B:2D selects the destination tile, *not* the bit in
                // that tile. Each write shifts in one pixel at the right.
                // $0D:97BE only draws the two middle feet tiles on row 6
                // and only the tailed assembly includes column 4, rows 3..5.
                if (v >= 48 ? u is < 8 or >= 24 : u >= 32 && (!tail || v < 24)) continue;
                int start = v * Width + (u & ~7);
                Array.Copy(pixels, start + 1, pixels, start, 7);
                pixels[start + 7] = source[y * Width + x];
            }
        }
    }

    private readonly record struct Region(int X, int Y, int Width, int Height, int Left = 0, int Top = 0);

    // Split the authored composite frames on the temporary texture. Tail placement
    // follows the independent $3F assemblies, including their native draw order.
    private static void PrepareCrops(ITexture source)
    {
        if (source == null || source.Width < 850 || source.Height < 1070) return;
        var data = source.LockRectangle();
        try
        {
            if (data.DataPointer == IntPtr.Zero) return;
            IntPtr At(int x, int y) => data.DataPointer + y * data.Pitch + x * sizeof(int);
            int Read(int x, int y) => Marshal.ReadInt32(At(x, y));
            int empty = Read(0, 0);
            int green = Read(8, 847);
            void Clear(int pose, params Region[] regions)
            {
                var dest = Cuts[pose];
                foreach (var r in regions)
                    for (int y = 0; y < r.Height; y++)
                        for (int x = 0; x < r.Width; x++)
                            Marshal.WriteInt32(At(dest.X + r.X + x, dest.Y + r.Y + y), empty);
            }

            void Tail(int pose, params Region[] parts)
            {
                var dest = Cuts[pose];
                foreach (var part in parts)
                    for (int y = 0; y < part.Height; y++)
                        for (int x = 0; x < part.Width; x++)
                        {
                            // The tip is sampled from a complete tail. Exclude the next link.
                            if (part.Y == 18 && (y == 15 && (x == 3 || x >= 10) || y == 14 && x == 11)) continue;
                            int color = Read(part.X + x, part.Y + y);
                            if (color != empty && color != green)
                                Marshal.WriteInt32(At(dest.X + part.Left + x, dest.Y + part.Top + y), color);
                        }
            }

            void Mirror(int pose, int original)
            {
                var dest = Cuts[pose];
                var src = Cuts[original];
                for (int y = 0; y < dest.Height; y++)
                    for (int x = 0; x < dest.Width; x++)
                        Marshal.WriteInt32(At(dest.X + x, dest.Y + y), Read(src.X + src.Width - x - 1, src.Y + y));
            }

            Mirror(55, 53);
            Mirror(56, 59);
            Mirror(58, 57);

            Clear(16, new(25, 0, 12, 1), new(39, 0, 2, 1), new(23, 1, 13, 3),
                new(40, 1, 2, 1), new(26, 4, 10, 1), new(27, 5, 8, 1),
                new(28, 6, 6, 1), new(28, 7, 5, 1), new(27, 8, 5, 1),
                new(26, 9, 5, 2), new(26, 11, 4, 1), new(25, 12, 4, 1));
            Clear(18, new(25, 8, 11, 6), new(24, 10, 1, 4), new(26, 14, 11, 1),
                new(27, 15, 11, 1), new(28, 16, 14, 10), new(27, 19, 1, 1),
                new(35, 26, 7, 1), new(35, 27, 7, 1), new(35, 28, 7, 1),
                new(36, 29, 6, 1), new(37, 30, 5, 1));
            Clear(19, new(25, 5, 7, 5), new(24, 9, 1, 1), new(27, 10, 6, 1),
                new(28, 11, 6, 1), new(29, 12, 11, 22), new(28, 15, 1, 11),
                new(27, 16, 1, 9), new(26, 19, 1, 5), new(25, 21, 1, 1),
                new(26, 27, 2, 3), new(28, 28, 1, 1), new(28, 29, 1, 1),
                new(27, 30, 2, 2), new(27, 32, 2, 1), new(31, 34, 7, 1),
                new(32, 35, 6, 1), new(34, 36, 4, 1), new(34, 37, 4, 1),
                new(35, 38, 3, 1), new(36, 39, 2, 1), new(37, 40, 1, 1));
            Clear(20, new(25, 5, 9, 6), new(24, 9, 1, 2), new(26, 11, 9, 1),
                new(27, 12, 6, 1), new(28, 13, 14, 13), new(27, 16, 1, 9),
                new(26, 20, 1, 4), new(29, 26, 11, 8), new(31, 34, 9, 1),
                new(32, 35, 8, 1), new(33, 36, 7, 1), new(34, 37, 6, 1),
                new(36, 38, 3, 1));
            Clear(21, new(26, 0, 10, 1), new(27, 1, 12, 5), new(28, 6, 8, 12),
                new(21, 7, 1, 1), new(27, 12, 1, 6));
            Clear(22, new(25, 0, 16, 1), new(25, 1, 12, 1), new(26, 2, 12, 8),
                new(25, 5, 1, 5), new(27, 10, 3, 1), new(28, 11, 1, 1));
            Clear(23, new(26, 0, 15, 1), new(26, 1, 16, 1), new(26, 2, 12, 9),
                new(25, 5, 1, 6), new(24, 9, 1, 1), new(27, 11, 2, 1));
            Clear(24, new(18, 0, 16, 1), new(20, 1, 10, 1), new(21, 2, 9, 6),
                new(20, 5, 1, 3), new(20, 8, 1, 1), new(24, 8, 1, 1),
                new(25, 9, 1, 1));
            Clear(27, new(18, 0, 15, 1), new(20, 1, 12, 1), new(21, 2, 13, 5),
                new(20, 5, 1, 2), new(20, 7, 2, 1), new(25, 7, 3, 1));
            Clear(28, new(18, 0, 15, 1), new(20, 1, 12, 1), new(21, 2, 13, 5),
                new(20, 5, 1, 2), new(20, 7, 2, 1), new(25, 7, 3, 1));
            Clear(29, new(18, 0, 14, 1), new(20, 1, 13, 1), new(21, 2, 13, 5),
                new(20, 5, 1, 2), new(20, 7, 1, 1), new(24, 7, 2, 1));
            Clear(30, new(18, 0, 15, 1), new(18, 1, 16, 1), new(19, 2, 11, 1),
                new(18, 3, 11, 1), new(19, 4, 13, 8), new(18, 7, 1, 5),
                new(17, 11, 1, 1), new(19, 12, 1, 1));
            Clear(31, new(31, 0, 10, 1), new(27, 1, 16, 8), new(26, 9, 13, 1),
                new(27, 10, 11, 1), new(28, 11, 11, 8), new(27, 13, 1, 5),
                new(26, 14, 1, 4), new(25, 17, 1, 1), new(29, 19, 2, 1));
            Clear(32, new(22, 0, 11, 1), new(22, 1, 16, 8), new(26, 9, 9, 1),
                new(27, 10, 9, 1), new(28, 11, 9, 8), new(27, 13, 1, 5),
                new(26, 14, 1, 4), new(25, 17, 1, 1), new(29, 19, 1, 1));
            Clear(33, new(31, 0, 10, 1), new(27, 1, 16, 8), new(26, 9, 13, 1),
                new(27, 10, 11, 1), new(28, 11, 11, 8), new(27, 13, 1, 5),
                new(26, 14, 1, 4), new(25, 17, 1, 1), new(29, 19, 2, 1));
            Clear(34, new(29, 0, 10, 1), new(26, 1, 16, 8), new(26, 9, 11, 1),
                new(27, 10, 9, 1), new(28, 11, 11, 7), new(27, 13, 1, 5),
                new(26, 14, 1, 4), new(25, 17, 1, 1), new(25, 18, 1, 1),
                new(29, 18, 2, 1), new(24, 19, 1, 1));

            Tail(62, new(75, 833, 16, 10, 3, 12), new(75, 833, 16, 10, 2, 18), new(75, 833, 16, 10, 0, 24),
                new(23, 18, 12, 16, 1, 0));
            Tail(63, new(75, 833, 16, 10, 11, 15), new(75, 833, 16, 10, 11, 8), new(75, 833, 16, 10, 9, 2),
                new(8, 850, 16, 10, 0, 0));
            Tail(64, new(75, 833, 16, 10, 4, 19), new(75, 833, 16, 10, 3, 11), new(23, 18, 12, 16, 0, 0),
                new(75, 833, 16, 10, 3, 25));
            Tail(65, new(45, 847, 11, 16, 9, 0), new(75, 833, 16, 10, 5, 12), new(75, 833, 16, 10, 4, 19),
                new(75, 833, 16, 10, 0, 24));
            Tail(66, new(59, 850, 16, 10, 19, 0), new(75, 833, 16, 10, 11, 1), new(75, 833, 16, 10, 5, 5),
                new(75, 833, 16, 10, 0, 9));
            Tail(67, new(79, 847, 11, 16, 12, 24), new(25, 833, 16, 10, 8, 17), new(25, 833, 16, 10, 4, 9),
                new(25, 833, 16, 10, 0, 0));
            Tail(68, new(59, 850, 16, 10, 21, 2), new(75, 833, 16, 10, 13, 0), new(75, 833, 16, 10, 6, 1),
                new(75, 833, 16, 10, 0, 4));
            Tail(69, new(45, 847, 11, 16, 11, 0), new(75, 833, 16, 10, 8, 13), new(75, 833, 16, 10, 4, 20),
                new(75, 833, 16, 10, 0, 25));
            Tail(70, new(79, 847, 11, 16, 16, 14), new(25, 833, 16, 10, 11, 8), new(25, 833, 16, 10, 6, 3),
                new(75, 833, 16, 10, 0, 0));
            Tail(71, new(79, 847, 11, 16, 13, 11), new(25, 833, 16, 10, 10, 6), new(75, 833, 16, 10, 6, 1),
                new(75, 833, 16, 10, 0, 0));
            Tail(72, new(25, 833, 16, 10, 5, 13), new(94, 847, 12, 16, 0, 15), new(25, 833, 16, 10, 9, 6),
                new(25, 833, 16, 10, 9, 0));
            Tail(73, new(75, 833, 16, 10, 6, 17), new(75, 833, 16, 10, 4, 11), new(75, 833, 16, 10, 5, 23),
                new(23, 18, 12, 16, 0, 0));
            Tail(74, new(75, 833, 16, 10, 1, 20), new(75, 833, 16, 10, 2, 12), new(23, 18, 12, 16, 0, 0),
                new(75, 833, 16, 10, 0, 26));
            Tail(75, new(45, 847, 11, 16, 8, 0), new(75, 833, 16, 10, 4, 12), new(75, 833, 16, 10, 2, 18),
                new(75, 833, 16, 10, 0, 25));
            Tail(76, new(75, 833, 16, 10, 3, 19), new(75, 833, 16, 10, 2, 11), new(23, 18, 12, 16, 0, 0),
                new(75, 833, 16, 10, 2, 25));
            Tail(77, new(75, 833, 16, 10, 3, 19), new(75, 833, 16, 10, 3, 13), new(75, 833, 16, 10, 1, 27),
                new(23, 18, 12, 16, 0, 0));
            Tail(78, new(45, 847, 11, 16, 14, 0), new(75, 833, 16, 10, 9, 11), new(75, 833, 16, 10, 4, 16),
                new(75, 833, 16, 10, 0, 21));
            Tail(79, new(59, 850, 16, 10, 17, 12), new(25, 833, 16, 10, 10, 9), new(25, 833, 16, 10, 6, 4),
                new(75, 833, 16, 10, 0, 0));
            Tail(80, new(45, 847, 11, 16, 13, 0), new(75, 833, 16, 10, 7, 11), new(75, 833, 16, 10, 2, 16),
                new(75, 833, 16, 10, 0, 22));
            Tail(81, new(45, 847, 11, 16, 9, 0), new(75, 833, 16, 10, 4, 12), new(75, 833, 16, 10, 2, 18),
                new(75, 833, 16, 10, 0, 23));
            Tail(82, new(59, 850, 16, 10, 17, 13), new(25, 833, 16, 10, 11, 8), new(25, 833, 16, 10, 6, 3),
                new(75, 833, 16, 10, 0, 0));
            Tail(83, new(79, 847, 11, 16, 9, 21), new(25, 833, 16, 10, 6, 15), new(25, 833, 16, 10, 3, 7),
                new(25, 833, 16, 10, 0, 0));
            Tail(84, new(79, 847, 11, 16, 10, 18), new(25, 833, 16, 10, 7, 13), new(25, 833, 16, 10, 3, 6),
                new(25, 833, 16, 10, 0, 0));
            Tail(85, new(45, 847, 11, 16, 7, 0), new(75, 833, 16, 10, 6, 11), new(75, 833, 16, 10, 3, 17),
                new(75, 833, 16, 10, 0, 24));
            Tail(86, new(45, 847, 11, 16, 10, 0), new(75, 833, 16, 10, 7, 12), new(75, 833, 16, 10, 4, 18),
                new(75, 833, 16, 10, 0, 21));
            Tail(87, new(45, 847, 11, 16, 12, 0), new(75, 833, 16, 10, 8, 11), new(75, 833, 16, 10, 4, 17),
                new(75, 833, 16, 10, 0, 19));
            Tail(88, new(45, 847, 11, 16, 12, 0), new(75, 833, 16, 10, 8, 11), new(75, 833, 16, 10, 4, 17),
                new(75, 833, 16, 10, 0, 20));
            Tail(89, new(45, 847, 11, 16, 12, 0), new(75, 833, 16, 10, 8, 11), new(75, 833, 16, 10, 4, 17),
                new(75, 833, 16, 10, 0, 19));
            Tail(90, new(45, 847, 11, 16, 10, 0), new(75, 833, 16, 10, 8, 11), new(75, 833, 16, 10, 4, 17),
                new(75, 833, 16, 10, 0, 21));
            Tail(91, new(75, 833, 16, 10, 6, 12), new(75, 833, 16, 10, 4, 18), new(75, 833, 16, 10, 0, 21),
                new(23, 18, 12, 16, 4, 0));
            Tail(92, new(45, 847, 11, 16, 12, 0), new(75, 833, 16, 10, 8, 11), new(75, 833, 16, 10, 4, 17),
                new(75, 833, 16, 10, 0, 21));
            Tail(93, new(45, 847, 11, 16, 10, 0), new(75, 833, 16, 10, 7, 11), new(75, 833, 16, 10, 4, 17),
                new(75, 833, 16, 10, 0, 21));
            Tail(94, new(45, 847, 11, 16, 13, 0), new(75, 833, 16, 10, 8, 11), new(75, 833, 16, 10, 4, 17),
                new(75, 833, 16, 10, 0, 21));
        }
        finally { source.UnlockRectangle(); }
    }
}
