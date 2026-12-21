using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

/// <summary>Rectangles in Blizzard Buffalo.png. Hotspots are measured from the top-left edge.</summary>
public static class BlizzardBuffaloAtlas
{
    internal const string Sheet = "X3.BlizzardBuffalo";

    // Stage palette $FC starts at $0C:EAC8. Keep the body row's original
    // OBJ slots for both RGB variants. Zero leaves effect-only colors alone.
    public static ReadOnlySpan<byte> FlashIndices =>
        [10, 9, 15, 14, 14, 13, 0, 3, 3, 0, 6, 6, 2, 2, 0, 12, 12, 0, 0, 7, 5, 1, 1, 0, 7, 4, 0, 4, 8, 8, 11, 0, 0, 0, 0, 0, 0, 0, 0];

    public readonly record struct Cut(int X, int Y, int Width, int Height,
        int HotspotX, int HotspotY, bool Right = false);

    // Group $61. The support row is 32 pixels below the origin. The sheet
    // omits three variants of the frost or forearm overlay (8, 15 and 17).
    private static readonly Cut[] BodyCuts =
    [
        new( 12,  7, 72, 67, 37, 35), //  0 idle
        new( 88, 10, 78, 64, 43, 32), //  1
        new(173, 10, 72, 64, 37, 32), //  2 charge
        new(580, 10, 72, 64, 37, 32), //  3
        new( 14, 91, 72, 66, 37, 34), //  4
        new(497, 94, 72, 64, 37, 32), //  5
        new(270, 94, 66, 64, 30, 32), //  6 beam
        new(344, 88, 69, 70, 33, 38), //  7
        new(257, 10, 66, 64, 30, 32), //  8 base pose shared with 9
        new(257, 10, 66, 64, 30, 32), //  9 announcement
        new(330, 10, 78, 64, 43, 32), // 10 grab
        new(418, 10, 72, 64, 37, 32), // 11
        new(498, 10, 72, 64, 37, 32), // 12 carry
        new(178, 87, 78, 71, 43, 39), // 13 windup
        new( 92, 90, 78, 67, 43, 35), // 14 release
        new( 92, 90, 78, 67, 43, 35), // 15 shared with 14
        new(576, 92, 72, 67, 37, 35), // 16 stagger
        new(344, 88, 69, 70, 33, 38), // 17 shared with 7
        new(424, 93, 66, 65, 30, 33)  // 18
    ];

    // Transparent key for gaps between native image IDs in the effect sequences.
    private static readonly Cut Empty = new(0, 0, 1, 1, 0, 0);

    public static Cut Body(int image) => BodyCuts[image];

    // Group $62, selector 2. The sheet only has two exhaust cells.
    public static Cut Helper(int image) => image switch
    {
        8 => new(55, 191, 14, 16, 7, 8),
        9 or 10 => new(76, 189, 21, 23, 7, 8),
        _ => Empty
    };

    // Group $17, selector 0. The last six smoke pixels form one sparse cel.
    public static Cut Trail(int image) => image switch
    {
         3 => new(223, 196,  8,  8, 4, 4),
         4 => new(234, 195, 10, 11, 5, 5),
         5 => new(247, 194, 13, 13, 6, 6),
         6 => new(264, 193, 14, 14, 7, 7),
         7 => new(281, 193, 14, 14, 7, 7),
        31 => new(299, 196, 12,  6, 6, 5),
        _ => Empty
    };

    // The sheet provides one flight tile and one pair of right-pointing spikes.
    // Apply flight flips and the quarter turn for ground spikes in the visual adapter.
    public static Cut Shard(int image) => image switch
    {
        >= 4 and <= 7 => new(104, 192, 16, 15, 8, 8),
        15 or 17 => new(124, 187, 21, 27, 8, 13, true),
        16 or 18 => new(149, 185, 37, 32, 8, 16, true),
        _ => Empty
    };

    public static Cut Fragment(int image) => image switch
    {
        24 => new(204, 196, 5, 16, 2, 8),
        25 => new(192, 188, 6,  6, 3, 3),
        26 => new(191, 197, 6,  5, 3, 2),
        27 => new(191, 205, 8,  8, 4, 4),
        28 => new(203, 187, 6,  6, 4, 2),
        _ => Empty
    };

    public static Cut Beam(int image) => image switch
    {
         0 => new(318, 196,  7,  7,  3,  3),
        29 => new(326, 191, 16, 16,  8,  8),
        30 => new(347, 191, 16, 16,  8,  8),
        31 => new(369, 184, 22, 31, 15, 15),
        32 => new(402, 176, 24, 48, 16, 24),
        _ => Empty
    };

    public static Cut Freeze(int image) =>
        image == 13 ? new(552, 179, 32, 40, 16, 24) : Empty;

    // Left edge, repeatable interior column and right edge of the 48-line beam.
    public static Cut BeamStrip(int image) => image switch
    {
        0 => new(432, 176, 27, 48, 0, 24),
        1 => new(462, 176,  1, 48, 0, 24),
        2 => new(515, 176, 27, 48, 0, 24),
        _ => Empty
    };

    public static ReadOnlySpan<int> SheetRgb =>
    [
        0x0070B0, 0x00D0F0, 0x102030, 0x303850, 0x303858, 0x506080, 0x5068E0, 0x601070,
        0x601078, 0x7080E0, 0x801820, 0x801828, 0x8048A0, 0x8048A8, 0x8898E0, 0xA0A8C0,
        0xA0A8C8, 0xA8B0E0, 0xB8F8F8, 0xC01040, 0xC08800, 0xC088E0, 0xC088E8, 0xC0C8E0,
        0xC81040, 0xE0E040, 0xE0E0E0, 0xE8E040, 0xF050A0, 0xF050A8, 0xF0F0F0,
        0x704030, 0x883808, 0xC07010, 0xE0C038, 0xF0E8C8, 0x888888, 0xC0C0C0, 0xF8F8F8
    ];

    internal static void Precache(BaseEngine engine)
    {
        // Retain both color sets in the supplied sheet. The opaque teal key
        // ($008080) is absent and maps to transparent index zero.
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
            typeof(BlizzardBuffaloAtlas).Assembly, "BlizzardBuffalo.png");
        try
        {
            Add("Body", BodyCuts.Length, Body);
            Add("Helper", 11, Helper);
            Add("Trail", 32, Trail);
            Add("Shard", 19, Shard);
            Add("Fragment", 29, Fragment);
            Add("Beam", 33, Beam);
            Add("Freeze", 14, Freeze);
            Add("BeamStrip", 3, BeamStrip);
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
