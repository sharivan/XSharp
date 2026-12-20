using System.Runtime.InteropServices;

using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X2;

public static class BubbleCrabAtlas
{
    public const string Sheet = "X2.BubbleCrab";
    public const string Shielded = Sheet + ".Shielded";
    public static string Sequence(int group) => group == 0x33 ? "Body" : throw new ArgumentOutOfRangeException(nameof(group));
    public static string Palette(int group) => group == 0x33 ? Sheet : throw new ArgumentOutOfRangeException(nameof(group));
    public static string BarrierPalette(bool rematch) => rematch ? Sheet + ".Rematch" : Sheet + ".Barrier";

    public readonly record struct Cut(int X, int Y, int Width, int Height, int HotspotX, int HotspotY);
    public static Cut Body(int pose) => Cuts[pose];
    public static readonly Cut Barrier = new(11, 110, 56, 56, 28, 28);

    // X2 group $33, raw pose numbers from $0D:9167.
    private static readonly Cut[] Cuts =
    [
        new( 899,   3, 44, 36,  22,  20), // 0
        new( 273,  55, 48, 36,  24,  20), // 1
        new( 329,  57, 47, 34,  21,  18), // 2
        new( 384,  54, 48, 37,  23,  21), // 3
        new( 217,  56, 48, 35,  23,  19), // 4
        new( 270,  14, 43, 30,  23,  14), // 5
        new( 321,  15, 43, 29,  23,  13), // 6
        new( 317, 253, 41, 35,  26,  19), // 7
        new( 215, 255, 39, 34,  20,  17), // 8
        new( 262, 252, 40, 36,  22,  20), // 9
        new( 215, 112, 48, 32,  26,  16), // 10
        new( 271, 166, 60, 53,  33,  37), // 11
        new( 339, 155, 49, 64,  27,  48), // 12
        new( 271, 101, 44, 43,  22,  25), // 13
        new( 323, 105, 48, 36,  27,  22), // 14
        new( 457, 164, 58, 65,  29,  47), // 15
        new( 523, 155, 51, 74,  26,  56), // 16
        new( 649, 165, 57, 60,  32,  46), // 17
        new( 714, 156, 49, 69,  27,  55), // 18
        new( 477, 253, 41, 35,  26,  19), // 19
        new( 526, 254, 41, 34,  26,  18), // 20
        new( 428, 254, 41, 34,  26,  18), // 21
        new( 582, 252, 41, 35,  26,  19), // 22
        new( 601,   7, 48, 37,  26,  21), // 23
        new( 657,   4, 47, 40,  26,  24), // 24
        new( 216, 310, 45, 39,  22,  23), // 25
        new( 329, 310, 37, 39,  17,  23), // 26
        new( 107, 188,  2,  2,   1,   1), // 27
        new( 105, 186,  6,  6,   3,   3), // 28
        new( 115, 186,  6,  6,   3,   3), // 29
        new( 125, 185,  8,  8,   4,   4), // 30
        new( 137, 185,  8,  8,   4,   4), // 31
        new(   4, 255, 24, 16,  12,   9), // 32
        new(  44, 255, 23, 20,  11,  13), // 33
        new(  84, 255, 23, 20,  11,  13), // 34
        new( 124, 255, 32, 32,  16,  16), // 35
        new(   4, 295, 32, 32,  16,  16), // 36
        new(  44, 295, 32, 32,  16,  16), // 37
        new(  84, 295, 32, 32,  16,  16), // 38
        new( 134, 101,  3,  3,  -2,   0), // 39
        new( 141,  99,  7,  7,   0,   2), // 40
        new( 152,  99,  7,  7,   0,   2), // 41
        new( 163,  99,  7,  7,   0,   2), // 42
        new( 159, 173,  7,  6,   4,   3), // 43
        new( 148, 171,  6,  8,   2,   8), // 44
        new( 137, 171,  7,  8,   3,  11), // 45
        new(  26, 173, 14,  6,   7,   4), // 46
        new(  62, 171, 14,  9,   7,   6), // 47
        new(  80, 170, 12, 10,   6,  13), // 48
        new(  44, 172, 14,  8,   7,  13), // 49
        new(  96, 172, 16,  8,   8,  14), // 50
        new( 116, 171, 16,  9,   8,  13), // 51
        new(  48, 188,  6,  3,   1,   1), // 52
        new( 720, 274, 14,  8,  16,   4), // 53
        new( 740, 267, 31, 16,  26,  11), // 54
        new( 960, 258, 32, 25,  16,  14), // 55
        new( 885, 260, 32, 22,  17,  11), // 56
        new( 924, 260, 30, 22,  16,  12), // 57
        new( 777, 263, 27, 20,  30,  16), // 58
        new( 810, 260, 24, 23,  30,  18), // 59
        new( 840, 260, 32, 23,  30,  18), // 60
        new( 390, 310, 45, 40,  22,  23), // 61
        new( 443, 310, 37, 44,  15,  23), // 62
    ];

    internal static void Precache(BaseEngine engine)
    {
        // Body $05:B680 followed by the nine effect colors at $05:B6A0.
        var normal = Colors(
            0xD8D8E0, 0xA8C8E8, 0x6090D0, 0x3068D8, 0x4020A8,
            0x00A858, 0x00F838, 0xE8C838, 0xD89028, 0xA06818,
            0x803008, 0xB03008, 0xD84010, 0x006818, 0x282018,
            0xD8E0D8, 0xE0E088, 0xC89850, 0xB07040, 0xC0E890,
            0x98B848, 0x709008, 0x507008, 0x486808);
        var shielded = (Color[])normal.Clone();
        Array.Copy(Colors(
            0xC8D0F0, 0x90B8F8, 0x4080E8, 0x3870D0, 0x285090,
            0x0088A0, 0x00B0A0, 0xD0C8A0, 0xC09078, 0x906850,
            0x603048, 0x983860, 0xD04098, 0x005050, 0x000000), shielded, 16);
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, normal);
        engine.PrecachePalette(Shielded, shielded);
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(BubbleCrabAtlas).Assembly, "BubbleCrab.png");
        try
        {
            PrepareCrops(sheet.CurrentTexture);
            var body = sheet.AddFrameSquence(Sequence(0x33));
            foreach (var c in Cuts)
                body.AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1);

            // The barrier is a separately scrolled layer, outside the OBJ pose table.
            sheet.CurrentPalette = engine.PrecachePalette(BarrierPalette(false), Colors(
                0xD8D8E0, 0xB0D0D8, 0x70D8D0, 0x40C8B8, 0x28B8A8, 0x189088, 0x187068, 0x185858, 0x204048));
            engine.PrecachePalette(BarrierPalette(true), Colors(
                0xF8F8F8, 0xC0E0A0, 0x98C888, 0x70B078, 0x50A068, 0x308068, 0x186870, 0x005078, 0x004068));
            var b = Barrier;
            sheet.AddFrameSquence("Barrier").AddFrame(b.HotspotX, b.HotspotY, b.X, b.Y, b.Width, b.Height, 1);
            var rows = sheet.AddFrameSquence("BarrierRows");
            for (int y = 0; y < b.Height; ++y)
                rows.AddFrame(b.HotspotX, 0, b.X, b.Y + y, b.Width, 1, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    private static Color[] Colors(params int[] rgb)
    {
        var colors = new Color[rgb.Length + 1];
        colors[0] = Color.Transparent;
        for (int i = 0; i < rgb.Length; i++)
            colors[i + 1] = Color.FromBgra(0xFF000000u | (uint)rgb[i]);
        return colors;
    }

    private readonly record struct Piece(int X, int Y, int Width, int Height, int OffsetX, int OffsetY,
        bool Mirror = false, bool Flip = false);

    private static void PrepareCrops(ITexture source)
    {
        if (source == null || source.Width < 1065 || source.Height < 360)
            return;
        var data = source.LockRectangle();
        try
        {
            if (data.DataPointer == IntPtr.Zero)
                return;
            IntPtr At(int x, int y) => data.DataPointer + y * data.Pitch + x * sizeof(int);
            int background = Marshal.ReadInt32(At(0, 0));

            // $7C's mirrored upper edge is missing two pixels in the sheet.
            int edge = Marshal.ReadInt32(At(98, 173));
            Marshal.WriteInt32(At(103, 172), edge);
            Marshal.WriteInt32(At(104, 172), edge);

            // Rebuild the small crabs and bubbles from the component cuts in OAM order.
            Compose(32, new Piece(78, 96, 16, 16, 8, 0, true),
                new Piece(78, 96, 16, 16, 0, 0));
            Compose(33, new Piece(105, 96, 16, 16, 0, 4),
                new Piece(121, 96, 7, 8, 16, 5),
                new Piece(121, 91, 7, 5, 16, 0),
                new Piece(113, 94, 7, 2, 8, 2),
                new Piece(121, 104, 6, 6, 16, 13));
            Compose(34, new Piece(105, 96, 16, 16, 7, 4, true),
                new Piece(121, 96, 7, 8, 0, 5, true),
                new Piece(121, 91, 7, 5, 0, 0, true),
                new Piece(113, 94, 7, 2, 8, 2, true),
                new Piece(121, 104, 6, 6, 1, 13, true));
            Compose(35, new Piece(97, 157, 8, 8, 8, 5),
                new Piece(123, 159, 8, 5, 18, 20),
                new Piece(73, 119, 6, 6, 2, 2),
                new Piece(79, 117, 8, 5, 8, 0),
                new Piece(71, 125, 5, 8, 0, 8),
                new Piece(73, 119, 6, 6, 24, 2, true),
                new Piece(79, 117, 8, 5, 16, 0, true),
                new Piece(71, 125, 5, 8, 27, 8, true),
                new Piece(73, 119, 6, 6, 2, 24, false, true),
                new Piece(79, 117, 8, 5, 8, 27, false, true),
                new Piece(71, 125, 5, 8, 0, 16, false, true),
                new Piece(79, 117, 8, 5, 16, 27, true, true),
                new Piece(73, 119, 6, 6, 24, 24, true, true),
                new Piece(71, 125, 5, 8, 27, 16, true, true));
            Compose(36, new Piece(135, 158, 8, 6, 17, 21),
                new Piece(145, 119, 6, 6, 2, 2),
                new Piece(143, 125, 5, 8, 0, 8),
                new Piece(145, 119, 6, 6, 24, 2, true),
                new Piece(143, 125, 5, 8, 27, 8, true),
                new Piece(143, 125, 5, 8, 27, 16, true, true),
                new Piece(145, 119, 6, 6, 24, 24, true, true),
                new Piece(143, 125, 5, 8, 0, 16, false, true),
                new Piece(145, 119, 6, 6, 2, 24, false, true),
                new Piece(109, 156, 8, 8, 5, 6),
                new Piece(109, 156, 8, 8, 7, 8, true, true),
                new Piece(115, 117, 8, 4, 8, 0),
                new Piece(115, 117, 8, 4, 16, 0, true),
                new Piece(115, 117, 8, 4, 8, 28, false, true),
                new Piece(115, 117, 8, 4, 16, 28, true, true));
            Compose(37, new Piece(97, 157, 8, 8, 7, 7),
                new Piece(123, 159, 8, 5, 19, 20),
                new Piece(123, 117, 8, 4, 16, 28, false, true),
                new Piece(131, 119, 6, 6, 24, 24, false, true),
                new Piece(134, 125, 5, 8, 27, 16, false, true),
                new Piece(131, 119, 6, 6, 2, 2, true),
                new Piece(134, 125, 5, 8, 0, 8, true),
                new Piece(123, 117, 8, 4, 8, 0, true),
                new Piece(107, 117, 16, 16, 0, 16, false, true),
                new Piece(107, 117, 16, 16, 16, 0, true));
            Compose(38, new Piece(135, 158, 8, 6, 18, 20),
                new Piece(123, 117, 8, 4, 16, 0),
                new Piece(131, 119, 6, 6, 24, 2),
                new Piece(134, 125, 5, 8, 27, 8),
                new Piece(123, 117, 8, 4, 8, 28, true, true),
                new Piece(134, 125, 5, 8, 0, 16, true, true),
                new Piece(131, 119, 6, 6, 2, 24, true, true),
                new Piece(109, 156, 8, 8, 9, 8, true, true),
                new Piece(109, 156, 8, 8, 7, 6),
                new Piece(107, 117, 16, 16, 0, 0),
                new Piece(107, 117, 16, 16, 16, 16, true, true));

            void Compose(int pose, params Piece[] parts)
            {
                var target = Cuts[pose];
                foreach (var part in parts)
                    for (int y = 0; y < part.Height; y++)
                        for (int x = 0; x < part.Width; x++)
                        {
                            int sx = part.X + (part.Mirror ? part.Width - 1 - x : x);
                            int sy = part.Y + (part.Flip ? part.Height - 1 - y : y);
                            int color = Marshal.ReadInt32(At(sx, sy));
                            if (color != background)
                                Marshal.WriteInt32(At(target.X + part.OffsetX + x, target.Y + part.OffsetY + y), color);
                        }
            }
        }
        finally { source.UnlockRectangle(); }
    }
}
