using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class TiledGraphicsTests
{
    private const uint Red = 0xFFFF0000, Green = 0xFF00FF00, Blue = 0xFF0000FF, Yellow = 0xFFFFFF00;
    private const uint H = 0x80000000, V = 0x40000000, D = 0x20000000;

    private static TilemapPreview Preview(TiledGraphics graphics)
    {
        var import = graphics.Build("Synthetic");
        return new(import.Assets, import.Tilemap);
    }

    [Fact]
    public void AllEightTransformsRespectDiagonalFirstAndIgnoreTheHexRotationBit()
    {
        uint[] colors = [Red, Green, Blue, Yellow];
        byte[] png = TiledTestPng.Bytes(16, 16, (x, y) => colors[(y / 8) * 2 + x / 8]);
        var graphics = new TiledGraphics(16, 16, [new(1, "Corners", png, 16, 16)]);
        uint[] flags = [0, H, V, H | V, D, D | H, D | V, D | H | V, 0x10000000];
        var ids = graphics.Convert(flags.Select(f => f | 1u).ToArray(), flags.Length, 1, 0, 0, flags.Length, 1);
        var preview = Preview(graphics);

        Assert.Equal(9, preview.Count);
        Assert.All(preview.Pixels(0), p => Assert.Equal(0u, p));
        Assert.Equal(ids[0], ids[^1]);
        string[] corners = ["0123", "1032", "2301", "3210", "0213", "2031", "1302", "3120"];
        for (int i = 0; i < corners.Length; i++)
        {
            var pixels = preview.Pixels(ids[i]);
            Assert.Equal(corners[i].Select(c => colors[c - '0']), new[] { pixels[0], pixels[15], pixels[240], pixels[255] });
        }
    }

    [Fact]
    public void MixesAtlasMarginsSpacingColorKeyAndAlphaAcrossOneNativeCell()
    {
        byte[] spaced = TiledTestPng.Bytes(20, 20, (x, y) =>
            x is >= 11 and < 19 && y is >= 11 and < 19 ? x == 11 ? Green : Red : Yellow);
        byte[] alpha = TiledTestPng.Bytes(8, 8, (x, y) => y == 7 ? 0x7F0000FFu : 0x800000FFu);
        var graphics = new TiledGraphics(8, 8, [
            new(30, "Alpha", alpha, 8, 8),
            new(1, "Spaced", spaced, 8, 8, Columns: 2, TileCount: 4, Margin: 1, Spacing: 2, TransparentRgb: 0x00FF00)
        ]);
        int[] ids = graphics.Convert([4, 30, 0, 4u | H], 2, 2, 0, 0, 2, 1);
        var preview = Preview(graphics);

        Assert.True(graphics.HasPartialAlpha);
        Assert.Equal(-1, ids[1]);
        var pixels = preview.Pixels(ids[0]);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                uint expected = y < 8
                    ? x < 8 ? x == 0 ? 0 : Red : y == 7 ? 0 : Blue
                    : x < 8 || x == 15 ? 0 : Red;
                Assert.Equal(expected, pixels[y * 16 + x]);
            }
    }

    [Fact]
    public void OffsetsAndFlipsLargeTilesBeforeSplittingThemIntoProjectCells()
    {
        var atlas = new TiledAtlas(1, "Wide", TiledTestPng.Bytes(32, 16, (x, _) => x < 16 ? Red : Blue), 32, 16);
        var graphics = new TiledGraphics(32, 16, [atlas]);
        var ids = graphics.Convert([1u | H], 1, 1, 3, 7, 3, 2);
        var preview = Preview(graphics);
        var pixels = ids.Select(id => preview.Pixels(id)).ToArray();
        for (int y = 0; y < 32; y++)
            for (int x = 0; x < 48; x++)
            {
                uint expected = x < 3 || x >= 35 || y < 7 || y >= 23 ? 0 : x < 19 ? Blue : Red;
                Assert.Equal(expected, pixels[y / 16 * 3 + x / 16][y % 16 * 16 + x % 16]);
            }
        Assert.Throws<InvalidDataException>(() => graphics.Convert([1u | D], 1, 1, 0, 0, 2, 1));
    }

    [Fact]
    public void KeepsAuthoredCollisionSeparateFromPixelsAndRejectsPartialCoverage()
    {
        var atlas = new TiledAtlas(1, "Solid", TiledTestPng.Bytes(16, 8, (_, _) => Blue), 8, 8,
            Collisions: new Dictionary<int, int> { [0] = 0x3B });
        var graphics = new TiledGraphics(8, 8, [atlas]);
        int solid = graphics.Convert([1u | H, 1, 1, 1], 2, 2, 0, 0, 1, 1)[0];
        int decor = graphics.Convert([2, 2, 2, 2], 2, 2, 0, 0, 1, 1)[0];
        var preview = Preview(graphics);

        Assert.True(graphics.HasFlippedCollision);
        Assert.Equal(preview.Pixels(solid), preview.Pixels(decor));
        Assert.Equal(0x3B, preview.Collision(solid));
        Assert.Equal(0, preview.Collision(decor));
        Assert.Throws<InvalidDataException>(() => graphics.Convert([1, 1, 1, 2], 2, 2, 0, 0, 1, 1));
        Assert.Throws<InvalidDataException>(() => graphics.Convert([1, 1, 1, 0], 2, 2, 0, 0, 1, 1));
    }

    [Fact]
    public void NonDivisorTilesComposeWithoutSeamsAcrossNativeMapBoundaries()
    {
        const int size = 13;
        uint[] colors = [Red, Green, Blue, Yellow];
        uint Pixel(int x, int y) => colors[(x * 3 + y + (x * y / 7)) % colors.Length];
        var graphics = new TiledGraphics(size, size, [
            new(1, "Mixed", TiledTestPng.Bytes(size * 2, size, Pixel), size, size)
        ]);
        uint[] gids = [1, H | 2u, D | 1u, V | 2u, 0, D | H | 2u, D | V | 1u, D | H | V | 2u, 1];
        var ids = graphics.Convert(gids, 3, 3, 5, 14, 3, 4);
        var preview = Preview(graphics);

        // Reference paint walks each source pixel forward into its final position.
        var expected = ids.Select(_ => new uint[256]).ToArray();
        for (int i = 0; i < gids.Length; i++)
        {
            uint gid = gids[i];
            if (gid == 0)
                continue;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    var (u, v) = (gid & D) == 0 ? (x, y) : (y, x);
                    if ((gid & H) != 0) u = size - 1 - u;
                    if ((gid & V) != 0) v = size - 1 - v;
                    u += 5 + i % 3 * size;
                    v += 14 + i / 3 * size;
                    expected[v / 16 * 3 + u / 16][v % 16 * 16 + u % 16] = Pixel((int)((gid & 3u) - 1) * size + x, y);
                }
        }
        for (int i = 0; i < ids.Length; i++)
            Assert.Equal(expected[i], preview.Pixels(ids[i]));
    }

    [Fact]
    public void EnforcesNativeMapAndPaletteLimitsWithoutTruncatingArtwork()
    {
        var grid = TiledTestPng.Bytes(512, 512, (x, y) => 0xFF000000u | (uint)(y / 16 * 32 + x / 16));
        var many = new TiledGraphics(16, 16, [new(1, "Large", grid, 16, 16)]);
        uint[] gids = Enumerable.Range(1, 1024).Select(i => (uint)i).ToArray();
        var error = Assert.Throws<InvalidDataException>(() => many.Convert(gids, 32, 32, 0, 0, 32, 32));
        Assert.Contains("1023", error.Message);

        var detailed = TiledTestPng.Bytes(16, 16, (x, y) => 0xFF000000u | (uint)(y * 16 + x));
        var colorful = new TiledGraphics(16, 16, [new(1, "Colors", detailed, 16, 16)]);
        colorful.Convert([1], 1, 1, 0, 0, 1, 1);
        Assert.Throws<InvalidDataException>(() => colorful.Build("Colors"));
    }

    [Fact]
    public void EmptyLayersAreEditableAndUnknownGidsOrInvalidGeometryFailClearly()
    {
        var empty = new TiledGraphics(16, 16, []);
        Assert.Equal(new[] { -1, -1 }, empty.Convert([0, 0], 2, 1, 0, 0, 2, 1));
        Assert.Equal(1, Preview(empty).Count);
        Assert.Throws<InvalidDataException>(() => empty.Convert([1], 1, 1, 0, 0, 1, 1));

        var atlas = new TiledAtlas(1, "Atlas", TiledTestPng.Bytes(32, 16, (_, _) => Red), 16, 16, TileCount: 1);
        var graphics = new TiledGraphics(16, 16, [atlas, atlas with { FirstGid = 7 }]);
        Assert.Throws<InvalidDataException>(() => graphics.Convert([2], 1, 1, 0, 0, 1, 1));
        Assert.Throws<InvalidDataException>(() => graphics.Convert([1], 1, 1, 1, 0, 1, 1));
        Assert.Throws<InvalidDataException>(() => graphics.Convert([1], 1, 1, -1, 0, 1, 1));
        Assert.Throws<InvalidDataException>(() => graphics.Convert([1], 1, 1, 0, 0, int.MaxValue, 1));
        var error = Assert.Throws<InvalidDataException>(() => new TiledGraphics(16, 16, [atlas with { Png = [0] }]));
        Assert.Contains("Atlas", error.Message);
        Assert.Throws<InvalidDataException>(() => new TiledGraphics(16, 16, [atlas, atlas]));
        Assert.Throws<InvalidDataException>(() => new TiledGraphics(16, 16, [atlas with { TileCount = 3 }]));
        Assert.Throws<InvalidDataException>(() => new TiledGraphics(16, 16, [atlas with { Spacing = int.MaxValue }]));
        Assert.Throws<InvalidDataException>(() => new TiledGraphics(16, 16, [atlas with { ImageWidth = 16 }]));
    }
}
