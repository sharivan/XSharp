using System.Runtime.InteropServices;

using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Graphics;

namespace XSharp.Bosses.X2;

/// <summary>Group and pose numbers are shared with MorphMothAnimation.</summary>
public static class MorphMothAtlas
{
    public const string Sheet = "X2.MorphMoth";
    internal const string HitPalette = Sheet + ".Hit";
    public readonly record struct Cut(int X, int Y, int Width, int Height, int HotspotX, int HotspotY);

    public static string Sequence(int group) => group switch
    {
        0x4E => "Cocoon",
        0x4F => "Thread",
        0x50 => "Moth",
        0x69 => "Dust",
        _ => throw new ArgumentOutOfRangeException(nameof(group))
    };

    public static string Palette(int group) => group switch
    {
        0x4E or 0x4F or 0x50 or 0x69 => Sheet,
        _ => throw new ArgumentOutOfRangeException(nameof(group))
    };

    public static Cut Body(int group, int pose) => group switch
    {
        0x4E => Cocoon[pose],
        0x4F => Thread[pose],
        0x50 => Moth[pose],
        0x69 => Dust[pose],
        _ => throw new ArgumentOutOfRangeException(nameof(group))
    };

    // The Cx4 uses a 48x48 buffer. Preserve the pivot on the seam for the split.
    private static readonly Cut[] Cocoon =
    [
        new(3, 449, 28, 27, 14, 14), new(3, 481, 28, 27, 14, 14),
        new(106, 481, 28, 27, 14, 14), new(34, 479, 33, 29, 17, 14),
        new(70, 479, 33, 29, 17, 14), new(155, 446, 25, 28, 12, 14),
        new(129, 446, 23, 28, 11, 14), new(101, 446, 25, 28, 12, 14),
        new(75, 446, 23, 28, 11, 14), new(187, 448, 17, 28, 17, 14)
    ];

    private static readonly Cut[] Thread =
    [
        new(141, 504, 7, 8, 3, 4), new(151, 504, 3, 8, 2, 4),
        new(157, 504, 4, 8, 2, 4), new(164, 504, 6, 8, 3, 4),
        new(173, 504, 8, 8, 4, 4), new(184, 504, 9, 10, 4, 4),
        new(196, 504, 8, 8, 4, 4), new(207, 504, 8, 6, 4, 3),
        new(218, 504, 8, 4, 4, 2), new(229, 504, 6, 8, 4, 4),
        new(151, 504, 3, 8, 1, 4), new(150, 90, 8, 7, 4, 3),
        new(231, 470, 8, 8, 4, 4), new(242, 468, 11, 10, 6, 5),
        new(256, 463, 15, 15, 7, 8), new(274, 463, 15, 15, 8, 8)
    ];

    private static readonly Cut[] Moth =
    [
        new(45, 645, 50, 52, 25, 32), new(98, 645, 57, 53, 29, 31),
        new(3, 644, 39, 52, 19, 34), new(56, 515, 50, 59, 29, 24),
        new(3, 515, 50, 59, 29, 23), new(56, 515, 50, 59, 29, 25),
        new(113, 528, 38, 46, 30, 18), new(154, 530, 57, 44, 31, 25),
        new(154, 530, 57, 44, 34, 24), new(41, 580, 37, 52, 25, 24),
        new(3, 581, 35, 50, 24, 23), new(81, 580, 37, 59, 24, 24),
        new(81, 580, 37, 59, 26, 22), new(125, 577, 35, 62, 24, 29),
        new(125, 577, 35, 62, 23, 30), new(180, 70, 50, 59, 29, 24),
        // Combined body and wing previews for scripts 10 and 11.
        new(0, 0, 54, 64, 29, 32), new(60, 0, 57, 64, 29, 31),
        new(120, 0, 50, 65, 29, 34), new(180, 0, 50, 57, 25, 32),
        new(240, 0, 50, 56, 24, 32), new(0, 70, 50, 64, 25, 32),
        new(60, 70, 50, 64, 27, 30)
    ];

    private static readonly Cut[] Dust =
    [
        new(222, 559, 13, 15, 6, 7), new(239, 561, 14, 10, 8, 5),
        new(260, 561, 14, 12, 6, 5), new(280, 559, 10, 15, 5, 7),
        new(300, 566, 10, 8, 4, 1)
    ];

    internal static void Precache(BaseEngine engine)
    {
        // Base palette $05:B8E0 followed by the fire colors from $05:B920.
        int[] rgb =
        [
            0x9088E0, 0x7048B8, 0x4028A0, 0xF0D878, 0xD09848,
            0xB05820, 0xE098D0, 0xD048C0, 0xA02078, 0x70D0F8,
            0x5070E0, 0xF0F0F0, 0xA8A8C8, 0x606080, 0x302820,
            0xF0E890, 0xE8B068, 0xE88048, 0xE05028, 0xE02008,
            0xA81808, 0x383028, 0xE0A8E0
        ];
        var colors = new Color[rgb.Length + 1];
        colors[0] = Color.Transparent;
        for (int i = 0; i < rgb.Length; ++i)
            colors[i + 1] = Color.FromBgra(0xFF000000u | (uint)rgb[i]);

        // The atlas combines two 4bpp rows. OBJ flashing uses the original
        // color number within each row, even for indices above 15 here.
        var flash = Enemy.FLASHING_PALETTE;
        engine.PrecachePalette(HitPalette, [.. flash, flash[1], flash[2], flash[3],
            flash[4], flash[5], flash[6], flash[15], flash[10]]);
        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, colors);
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(typeof(MorphMothAtlas).Assembly, "MorphMoth.png");
        try
        {
            PrepareCrops(sheet.CurrentTexture);
            Add(0x4E, Cocoon);
            Add(0x4F, Thread);
            Add(0x50, Moth);
            Add(0x69, Dust);
        }
        finally { sheet.ReleaseCurrentTexture(); }

        void Add(int group, Cut[] poses)
        {
            var sequence = sheet.AddFrameSquence(Sequence(group));
            foreach (var c in poses)
                sequence.AddFrame(c.HotspotX, c.HotspotY, c.X, c.Y, c.Width, c.Height, 1);
        }
    }

    // The unused rotation examples provide scratch space on the temporary texture.
    private static void PrepareCrops(ITexture source)
    {
        if (source == null || source.Width < 315 || source.Height < 701)
            return;
        var data = source.LockRectangle();
        try
        {
            if (data.DataPointer == IntPtr.Zero)
                return;
            IntPtr At(int x, int y) => data.DataPointer + y * data.Pitch + x * sizeof(int);
            int background = Marshal.ReadInt32(At(0, 0));
            // Scrap 11 is a sparse tile embedded in the split shell example.
            ReadOnlySpan<byte> mask = [0x10, 0x1C, 0x1C, 0x0C, 0x80, 0x03, 0x43];
            var scrap = Thread[11];
            for (int y = 0; y < scrap.Height; y++)
                for (int x = 0; x < scrap.Width; x++)
                    Marshal.WriteInt32(At(scrap.X + x, scrap.Y + y), (mask[y] & (1 << x)) != 0
                        ? Marshal.ReadInt32(At(209 + x, 455 + y)) : background);

            // Alternate eye tiles occupy the two tiny samples above the dust strip.
            Copy(Moth[3].X, Moth[3].Y, Moth[15], 0, 0, 50, 59);
            Copy(294, 550, Moth[15], 16, 15, 6, 3);
            Copy(304, 547, Moth[9], 11, 12, 8, 5);
            Copy(304, 547, Moth[10], 11, 12, 8, 5);

            // The combined preview assemblies offset the body from the wing origin.
            int[] bodies = [3, 4, 5, 9, 10, 11, 12];
            int[] wings = [0, 1, 2, 0, 0, 0, 0];
            for (int i = 0; i < bodies.Length; i++)
            {
                var target = Moth[i + 16];
                var wing = Moth[wings[i]];
                var body = Moth[bodies[i]];
                int wingX = i == 4 ? 1 : i == 6 ? -2 : 0;
                int wingY = i == 6 ? 2 : 0;
                for (int y = 0; y < target.Height; y++)
                    for (int x = 0; x < target.Width; x++)
                    {
                        int dx = x - target.HotspotX, dy = y - target.HotspotY;
                        int pixel = Sample(body, dx, dy + 3);
                        if (pixel == background)
                            pixel = Sample(wing, dx - wingX, dy - wingY);
                        Marshal.WriteInt32(At(target.X + x, target.Y + y), pixel);
                    }
            }

            void Copy(int sx, int sy, Cut target, int dx, int dy, int width, int height)
            {
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        Marshal.WriteInt32(At(target.X + x + dx, target.Y + y + dy), Marshal.ReadInt32(At(sx + x, sy + y)));
            }

            int Sample(Cut c, int x, int y)
            {
                x += c.HotspotX;
                y += c.HotspotY;
                return x < 0 || y < 0 || x >= c.Width || y >= c.Height
                    ? background : Marshal.ReadInt32(At(c.X + x, c.Y + y));
            }
        }
        finally { source.UnlockRectangle(); }
    }
}
