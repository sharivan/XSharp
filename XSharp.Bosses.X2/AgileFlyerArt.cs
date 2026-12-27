using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>BG2 carries the hull. $81 supplies its two arms and $2A
/// attacks. The transformed $5D satellite has a separate $99 assembly.</summary>
public static class AgileFlyerArt
{
    public const string Arms = "X2.AgileFlyer.Arms";
    public const string Split = "X2.AgileFlyer.Split";
    public const string Volley = "X2.AgileFlyer.Volley";
    public const string Satellite = "X2.AgileFlyer.Satellite";
    public const int SatelliteBytes = 32 + 0x480;
    public static readonly Vector Pivot = (0x668, 0x538);

    internal static void Precache(BaseEngine engine)
    {
        const string resource = "Objects/X2/AgileFlyer.bin";
        if (!engine.AssetExistsForPrecache(resource)) return;
        var source = engine.PrecacheObjectBank(resource, [Volley, Split, Arms], 98, 22, SatelliteBytes,
            dynamicTileCount: 0, maxHeight: 64, indexedSheetCount: 0, maxWidth: 128);
        if (engine.GetSpriteSheetByName(Satellite) != null) return;
        var sheet = engine.CreateSpriteSheet(Satellite, true, true);
        var texture = engine.CreateAtlasSource(4 * 96, 3 * 96);
        sheet.CurrentTexture = texture;
        try
        {
            var rectangle = texture.LockRectangle();
            try
            {
                for (int frame = 0; frame < 12; frame++)
                {
                    var pixels = SatellitePixels(source, frame);
                    for (int y = 0; y < 96; y++)
                        Marshal.Copy(pixels, 96 * y, IntPtr.Add(rectangle.DataPointer,
                            (frame / 4 * 96 + y) * rectangle.Pitch + frame % 4 * 96 * sizeof(int)), 96);
                }
            }
            finally { texture.UnlockRectangle(); }

            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < 12; i++)
                sequence.AddFrame(48, 48, i % 4 * 96, i / 4 * 96, 96, 96, 1);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    // $29:B766. The angle word is the ones' complement of zero, masked to
    // nine bits. Sample the packed 48x48 quadrant about (47,47) in 12.12
    // coordinates, then apply the four flip combinations in $11:DD70.
    public static int[] SatellitePixels(ReadOnlySpan<byte> source, int frame)
    {
        if (source.Length != SatelliteBytes) throw new InvalidDataException("Invalid $5D quadrant.");
        if ((uint)frame >= 12) throw new ArgumentOutOfRangeException(nameof(frame));
        int scale = frame <= 8 ? 0x5000 - frame * 0x800 : 0x1000 - (frame - 8) * 0x200;
        // Q15 cosine and sine for angle $1FF.
        int a = 32765 * scale >> 15, b = 402 * scale >> 15, c = -402 * scale >> 15;
        int[] pixels = new int[96 * 96];
        for (int y = 0; y < 48; y++)
        for (int x = 0; x < 48; x++)
        {
            int u = 47 + ((x - 47) * a + (y - 47) * b >> 12);
            int v = 47 + ((x - 47) * c + (y - 47) * a >> 12);
            if ((uint)u >= 48 || (uint)v >= 48) continue;
            int index = source[32 + v * 24 + u / 2] >> (4 * (u & 1)) & 15;
            if (index == 0) continue;
            int rgb = source[index * 2] | source[index * 2 + 1] << 8;
            int color = unchecked((int)0xFF000000) | (rgb & 31) << 19 | (rgb >> 5 & 31) << 11 | (rgb >> 10 & 31) << 3;
            pixels[y * 96 + x] = pixels[y * 96 + 95 - x] =
                pixels[(95 - y) * 96 + x] = pixels[(95 - y) * 96 + 95 - x] = color;
        }
        return pixels;
    }

    // Stage $0B, $04:EDC3..EE1C. The eight short commands build the
    // platforms. Commands 8 and 9 replace all fourteen interior cells.
    internal static void Patch(BaseEngine engine, int selector, int x, int y)
    {
        int count = selector < 8 ? selector + 1 : 14;
        int map = selector switch
        {
            >= 0 and < 8 => 143, 8 => 189, 9 => 185,
            _ => throw new ArgumentOutOfRangeException(nameof(selector))
        };
        var tile = engine.ResolveLevelMap("ForegroundTilemap", map);
        if (tile == null) return;
        for (int i = 0; i < count; i++)
            engine.World.ForegroundLayout.SetMapLocal((x + 16 * i, y), tile);
    }
}
