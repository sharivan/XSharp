using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

/// <summary>Unscaled rectangles in Blast Hornet.png, indexed by the native image number.</summary>
public static class BlastHornetAtlas
{
    internal const string Sheet = "X3.BlastHornet";

    // Stage palette $EC starts at $0C:E9A8. Keep the body row's original
    // OBJ slots for both RGB variants. Zero leaves effect-only colors alone.
    public static ReadOnlySpan<byte> FlashIndices =>
        [0, 15, 15, 0, 13, 13, 7, 14, 14, 6, 6, 0, 0, 0, 0, 4, 0, 5, 4, 0, 10, 3, 0, 0, 3, 0, 0, 9, 0, 0, 9, 2, 0, 8, 1, 11, 2, 8, 1];

    public readonly record struct Cut(int X, int Y, int Width, int Height,
        int HotspotX, int HotspotY, bool Right = false);

    private static readonly Cut Empty = new(0, 0, 1, 1, 0, 0);

    // Group $52. Frame 5 moves the same pose up one pixel. The final pose on
    // the sheet already includes the horizontal wings at the correct offset.
    public static Cut Body(int image) => image switch
    {
        4 or 6 => new(  6, 10, 50, 62, 25, 25),
        5      => new(  6, 10, 50, 62, 25, 26),
        7      => new(263,  6, 51, 62, 26, 27),
        8      => new(320,  6, 48, 67, 26, 29),
        9      => new(377,  5, 47, 72, 26, 30),
        10     => new(431,  4, 45, 72, 20, 30),
        11     => new(483,  6, 46, 72, 23, 30),
        12     => new( 61,  8, 43, 60, 21, 29),
        13     => new(116,  9, 38, 57, 19, 30),
        14     => new(166,  7, 39, 54, 19, 31),
        15     => new(215,  8, 39, 54, 19, 33),
        16     => new( 41, 92, 39, 54, 19, 31),
        17     => new( 87, 91, 39, 57, 19, 31),
        18     => new(132, 92, 39, 57, 19, 31),
        19     => new(178, 93, 39, 57, 19, 31),
        20     => new(272, 94, 40, 57, 20, 31),
        21 or 22 => new(222, 93, 43, 57, 23, 31),
        23     => new(315, 94, 43, 57, 23, 31),
        24     => new(364, 94, 44, 58, 24, 31),
        25 or 26 => new(414, 102, 96, 48, 48, 22),
        27     => new(215,  8, 39, 54, 17, 33),
        _ => Empty
    };

    // The origin is below each wing pair, in the body. Draw behind the body
    // without applying an additional offset. Wings[3] is baked into Body[25].
    public static Cut Wings(int image) => image switch
    {
        0 => new(426, 203, 79, 41, 38, 53),
        1 => new(444, 250, 47, 41, 22, 54),
        2 => new(417, 171, 96, 24, 48, 36),
        _ => Empty
    };

    // Group $53. Both projectile roles use the same wings, bob offsets and
    // detonation cells. Frames 15..17 use the alternate bee marking.
    public static Cut Volley(int image) => Bee(image);

    public static Cut Bee(int image) => image switch
    {
         6 => new( 17, 172, 19, 22, 10, 12),
         7 => new( 64, 174, 22, 20, 12, 10),
         8 => new( 41, 176, 19, 18, 10,  8),
         9 => new( 17, 172, 19, 22, 10, 13),
        10 => new( 64, 174, 22, 20, 12, 11),
        11 => new( 41, 176, 19, 18, 10,  9),
        12 => new( 17, 172, 19, 22, 10, 11),
        13 => new( 64, 174, 22, 20, 12,  9),
        14 => new( 41, 176, 19, 18, 10,  7),
        15 => new( 64, 200, 22, 20, 12, 10),
        16 => new( 64, 200, 22, 20, 12, 11),
        17 => new( 64, 200, 22, 20, 12,  9),
        18 => new(186, 185, 16, 16,  8,  8),
        19 => new(205, 183, 20, 20, 10, 10),
        20 => new(228, 181, 24, 24, 12, 12),
        21 => new(254, 180, 26, 26, 13, 13),
        22 => new(283, 178, 32, 30, 16, 15),
        23 => new(319, 177, 32, 32, 16, 16),
        24 => new(354, 176, 34, 34, 17, 17),
        _ => Empty
    };

    public static Cut Tracker(int image) => image switch
    {
        0      => new( 96, 186, 15, 15,  7,  7),
        1 or 2 => new(131, 182, 23, 23, 11, 11),
        3      => new(113, 186, 15, 15,  7,  7),
        4 or 5 => new(158, 182, 23, 23, 11, 11),
        _ => Empty
    };

    public static ReadOnlySpan<int> SheetRgb =>
    [
        0x0040E0, 0x101810, 0x181818, 0x202020, 0x203850, 0x203858, 0x205890, 0x206850,
        0x286850, 0x3080C0, 0x3080C8, 0x3898E0, 0x404040, 0x503000, 0x800000, 0x805000,
        0x808080, 0x80C0E0, 0x885000, 0x988040, 0xB07000, 0xC03040, 0xC0C0C0, 0xC82868,
        0xC83040, 0xE03000, 0xE07818, 0xE0A820, 0xE0D880, 0xE0E0E0, 0xE8A820, 0xF06080,
        0xF078B8, 0xF0C850, 0xF0E0A0, 0xF0F0F0, 0xF86088, 0xF8C850, 0xF8E0A8
    ];

    internal static void Precache(BaseEngine engine)
    {
        // The source is opaque RGB. Omit the teal key ($008080) so it maps to
        // transparent index zero. Retain the two sets of slightly different shades.
        var rgb = SheetRgb;
        var palette = new Color[rgb.Length + 1];
        palette[0] = Color.Transparent;
        for (int i = 0; i < rgb.Length; i++)
            palette[i + 1] = Color.FromBgra(0xFF000000u | (uint)rgb[i]);

        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        var frames = new Dictionary<Cut, SpriteSheet.Frame>();
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, palette);
        X3DynamicBossAtlas.PrecacheFlash(engine, Sheet, FlashIndices, palette);
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(
            typeof(BlastHornetAtlas).Assembly, "BlastHornet.png");
        try
        {
            Add("Body", 28, Body);
            Add("Wings", 4, Wings);
            Add("Volley", 25, Volley);
            Add("Bee", 25, Bee);
            Add("Tracker", 6, Tracker);
        }
        finally
        {
            sheet.ReleaseCurrentTexture();
        }

        void Add(string name, int count, Func<int, Cut> lookup)
        {
            var sequence = sheet.AddFrameSquence(name);
            for (int i = 0; i < count; i++)
            {
                var cut = lookup(i);
                if (frames.TryGetValue(cut, out var frame))
                    sequence.Add(frame);
                else
                    frames.Add(cut, sequence.AddFrame(cut.HotspotX, cut.HotspotY,
                        cut.X, cut.Y, cut.Width, cut.Height, 1));
            }
        }
    }
}
