using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

/// <summary>Native image numbers in the two RuntimeArtExporter sheets for event $59.</summary>
public static class GravityBeetleAtlas
{
    internal const string Sheet = "X3.GravityBeetle";
    internal const string ShotPalette = Sheet + ".Shot";
    private const string BodyAsset = "GravityBeetle";
    private const string ProjectileAsset = "GravityBeetleProjectile";
    private const string Revision = "B226F7EC59283B05C1E276E2F433893F45027CAC";
    private static readonly string Prefix = typeof(GravityBeetleAtlas).Assembly.GetName().Name + ".Assets.Enemies.";

    // Geometry is usable by headless tests even when the optional art is absent.
    public static bool Available { get; } = HasPair(BodyAsset) && HasPair(ProjectileAsset);

    public readonly record struct Cut(int X, int Y, int Width, int Height,
        int HotspotX, int HotspotY, bool Right = false);

    // $0D:9E7E, group $5B. Width, height and negative minima of the native part coordinates.
    private static readonly (int W, int H, int X, int Y)[] BodyBounds =
    [
        (50, 62, 24, 38), (51, 60, 24, 36), (52, 58, 24, 34), (48, 60, 24, 36),
        (48, 62, 24, 38), (48, 60, 24, 36), (49, 73, 24, 38), (49, 60, 24, 36),
        (53, 47, 25, 23), (51, 68, 22, 38), (56, 67, 26, 40), (49, 62, 22, 38),
        (48, 67, 26, 40), (48, 68, 22, 38), (59, 62, 37, 38), (56, 62, 41, 38),
        (48, 62, 24, 38), (48, 73, 24, 43), (48, 73, 24, 43), (53, 50, 25, 25),
        (50, 51, 26, 25), (50, 67, 24, 38), (50, 62, 24, 38), (49, 49, 25, 25),
        (76, 40, 48, 16), (86, 38, 48, 13), (46, 51, 20, 27), (53, 64, 25, 40),
        (53, 63, 25, 39), (53, 62, 25, 38), (53, 72, 25, 48), (53, 71, 25, 47),
        (53, 70, 25, 46), (53, 69, 25, 45), (53, 68, 25, 44), (53, 67, 25, 43),
        (53, 66, 25, 42), (42, 61, 14, 35), (50, 62, 24, 38), ( 8,  8,  4,  4),
        ( 8,  8,  4,  4), ( 8,  8,  4,  4), ( 8,  8,  4,  4)
    ];

    public static Cut Body(int image)
    {
        if ((uint)image >= BodyBounds.Length)
            return default;

        var (w, h, x, y) = BodyBounds[image];
        return new(image % 8 * 86, image / 8 * 73, w, h, x, y);
    }

    // $0D:9EFF, group $5C. The field sometimes uses the same cells as the orb.
    public static Cut Orb(int image) => (uint)image < 12 ? Field(image) : default;

    public static Cut Field(int image)
    {
        int x = image % 8 * 40;
        int y = image / 8 * 34;
        return image switch
        {
            >= 0 and < 4 => new(x, y, 8, 8, 4, 4),
            >= 4 and < 8 => new(x, y, 16, 16, 8, 8),
            >= 8 and < 12 => new(x, y, 24, 24, 12, 12),
            12 => new(x, y, 34, 32, 18, 16),
            13 => new(x, y, 40, 34, 21, 16),
            14 => new(x, y, 14, 14, 7, 9),
            15 => new(x, y, 16, 8, 8, 4),
            16 => new(x, y, 14, 8, 7, 3),
            _ => default
        };
    }

    internal static void Precache(BaseEngine engine)
    {
        if (!Available)
            return;

        var palette = ReadPalette(BodyAsset, 0x5B, BodyBounds.Length, Body);
        if (!palette.SequenceEqual(ReadPalette(ProjectileAsset, 0x5C, 17, Field)))
            throw new InvalidDataException("Gravity Beetle source sheets use different index mappings.");

        var sheet = engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, palette);
        // Both PNGs encode indices using row 4, but $22 objects carry
        // $2B at +$11. CGRAM row 5 ($0C:EAA8) stays fixed during the dash.
        var shots = new Color[16];
        ReadOnlySpan<ushort> words = [
            0x4A0D, 0x2042, 0x5D63, 0x65E5, 0x6F64, 0x7FE4, 0x0DDD, 0x12DE,
            0x1BDF, 0x1C9C, 0x40CC, 0x3D69, 0x522F, 0x66D5, 0x7BDE, 0x18A5 ];
        for (int i = 1; i < shots.Length; i++)
        {
            int word = words[i];
            shots[i] = new Color((word & 31) << 3, ((word >> 5) & 31) << 3, ((word >> 10) & 31) << 3);
        }
        engine.PrecachePalette(ShotPalette, shots);
        Load("Body", BodyAsset, BodyBounds.Length, Body);
        var field = Load("Field", ProjectileAsset, 17, Field);
        var orb = sheet.AddFrameSquence("Orb");
        for (int i = 0; i < 12; i++)
            orb.Add(field[i]);

        SpriteSheet.FrameSequence Load(string name, string asset, int count, Func<int, Cut> lookup)
        {
            var sequence = sheet.AddFrameSquence(name);
            sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(
                typeof(GravityBeetleAtlas).Assembly, $"Enemies.{asset}.png");
            try
            {
                for (int i = 0; i < count; i++)
                {
                    var cut = lookup(i);
                    sequence.AddFrame(cut.HotspotX, cut.HotspotY, cut.X, cut.Y, cut.Width, cut.Height, 1);
                }
                return sequence;
            }
            finally
            {
                sheet.ReleaseCurrentTexture();
            }
        }
    }

    private static bool HasPair(string asset)
    {
        var assembly = typeof(GravityBeetleAtlas).Assembly;
        return assembly.GetManifestResourceInfo(Prefix + asset + ".json") != null &&
            assembly.GetManifestResourceInfo(Prefix + asset + ".png") != null;
    }

    // Read the RuntimeArtExporter fields used by this boss without loading an enemy module.
    private sealed record Art(string Game, int EventId, string RomSha1, int AssemblyId, int GraphicsId,
        int PaletteIndex, int[][] Palette, Frame[] Frames);
    private sealed record Frame(int Left, int Top, int Width, int Height, int OriginX, int OriginY);

    private static Color[] ReadPalette(string asset, int group, int count, Func<int, Cut> lookup)
    {
        using var stream = typeof(GravityBeetleAtlas).Assembly.GetManifestResourceStream(Prefix + asset + ".json")
            ?? throw new InvalidDataException($"Missing {asset} manifest.");
        var art = JsonSerializer.Deserialize<Art>(stream);
        if (art is null || art.Game != "x3" || art.EventId != 0x59 || art.AssemblyId != group ||
            art.GraphicsId != 0x59 || art.PaletteIndex != 0xFA || art.Frames?.Length != count ||
            !string.Equals(Revision, art.RomSha1, StringComparison.OrdinalIgnoreCase) ||
            art.Palette is not { Length: 16 } || art.Palette.Any(c => c is not { Length: 4 } || c.Any(v => (uint)v > 255)))
            throw new InvalidDataException($"Unexpected {asset} art metadata.");

        for (int i = 0; i < count; i++)
        {
            var f = art.Frames[i];
            if (f is null || new Cut(f.Left, f.Top, f.Width, f.Height, f.OriginX, f.OriginY) != lookup(i))
                throw new InvalidDataException($"Unexpected {asset} geometry at image {i}.");
        }

        var colors = art.Palette.Select(c => new Color(c[0], c[1], c[2], c[3])).ToArray();
        colors[0] = Color.Transparent;
        return colors;
    }
}
