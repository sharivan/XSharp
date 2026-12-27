using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Tools.Enemies;
using Xunit;
using Color = XSharp.Graphics.Color;

namespace XSharp.Tests;

public sealed class WaterColorSourceTests
{
    private sealed class WaterRomTheoryAttribute : TheoryAttribute
    {
        public WaterRomTheoryAttribute()
        {
            if (Enumerable.Range(1, 3).Any(i => !File.Exists(Environment.GetEnvironmentVariable($"XSHARP_TEST_ROM_X{i}"))))
                Skip = "Requires the local X1, X2 and X3 reference images.";
        }
    }

    [Theory]
    [InlineData(0x20A5, 0x3905)]
    [InlineData(0x7900, 0x6522)]
    [InlineData(0x2800, 0x3CA2)] // Opaque dot with the backdrop's RGB, never a transparency key.
    [InlineData(0x5985, 0x5565)] // Launch Octopus map $14A under the two-shell crossing.
    [InlineData(0x7FFF, 0x6AB2)]
    public void LaunchWaterHalfAddsOpaqueSubscreenSamples(int source, int expected)
    {
        // X1 USA $82:F0A7. Half-add applies only to a populated subscreen.
        static Color Channels(int word) => new((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3);
        Assert.Equal(Channels(0x5565), BaseEngine.LaunchWaterColor);
        var water = new XSharp.Graphics.Snes.SnesWaterColor(BaseEngine.LaunchWaterColor);
        var result = water.Apply(Channels(source));
        Assert.Equal(expected, (result.R >> 3) | ((result.G >> 3) << 5) | ((result.B >> 3) << 10));
    }

    [WaterRomTheory]
    [InlineData("X1", 0x82F09E, 0x82F0A3, 0x7F)]
    [InlineData("X2", 0x82E3AE, 0x82E3B3, 0x5F)]
    [InlineData("X3", 0x39B735, 0x39B73D, 0x7F)]
    public void WaterMathAndSurfaceDistributionsMatchNativeControllers(string game, int cgwsel, int cgadsub, int mask)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
        Assert.Equal(2, rom.Number(cgwsel));
        Assert.Equal(mask, rom.Number(cgadsub));
        if (game == "X1")
        {
            // $80:8B90 writes two eight-word runs per ordinal. With BG3
            // base zero and X=1, ordinal one's first run fills tile 2.
            Assert.Equal(0, rom.Number(0x808916));
            Assert.Equal(0, rom.Number(0x868130));
            Assert.Equal(2, rom.Number(0x808BA4));
            Assert.Equal(8, rom.Number(0x808BB6) + 1);
            Assert.Equal(0x2002, rom.Number(0x82F058, 2));
            Assert.Equal(0x0BC0, rom.Number(0x82F074, 2));
            int value = rom.Number(0x82F0AD) | (rom.Number(0x82F0A8) << 8);
            Assert.Equal(new Color((value & 31) * 8, (value >> 5 & 31) * 8, (value >> 10 & 31) * 8),
                BaseEngine.LaunchWaterColor);
            return;
        }

        byte[] Resource(int id, int address, int length)
        {
            int descriptor = rom.Profile.Graphics + id * 5;
            Assert.Equal(address, rom.Number(descriptor + 2, 3));
            Assert.Equal(length, rom.Number(descriptor + 5, 2));
            return GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(address), length, rom.Profile.Game).Bytes;
        }

        byte[] tiles, map;
        if (game == "X2")
        {
            // The negative branch skips LDA #8, so zero already hides the edge.
            Assert.Equal(0x0330, rom.Number(0x02E3ED, 2));
            Assert.Equal(8, rom.Number(0x02E3F0, 2));
            Assert.Equal(0xFF00, rom.Number(0x02E3F3, 2));
            Assert.Equal(0xFF00, rom.Number(0x02E3F8, 2));
            Assert.Equal(0x1E5D, rom.Number(0x02E3FE, 2));
            Assert.Equal(0x00BD, rom.Number(0x02E401, 2));
            tiles = Resource(0x1C, 0x1EA035, 96);
            map = Resource(0x22, 0x1EAF4D, 2048);
        }
        else
        {
            // The X3 path accepts [$FF10..$FFFF] and [$0000..$000F].
            Assert.Equal(0xFF10, rom.Number(0x39B9C2, 2));
            Assert.Equal(16, rom.Number(0x39B9C7, 2));
            Assert.Equal(0xFF10, rom.Number(0x39B9CC, 2));
            Assert.Equal(0x1E5D, rom.Number(0x39B8AA, 2));
            Assert.Equal(0x00BD, rom.Number(0x39B8AD, 2));
            Assert.Equal(0x3EFD80, rom.Number(0x86A160, 3));
            Assert.Equal(0x2BF800, rom.Number(0x86A16B, 3));
            tiles = rom.Read(0x3EFD80, 96);
            map = rom.Read(0x2BF800, 2048);
        }

        // The existing BG3 strip is useful in both games. Its first two
        // tiles and its RGB palette are deliberately NOT shared with X2.
        using var packed = typeof(WaterColorSourceTests).Assembly
            .GetManifestResourceStream("Objects/X3/PressFlood.bin");
        Assert.NotNull(packed);
        var strip = new byte[2176];
        packed.ReadExactly(strip);
        Assert.Equal(tiles[32..96], strip[64..128]);
        Assert.Equal(map, strip[128..]);

        int Tile(int index) => BinaryPrimitives.ReadUInt16LittleEndian(map.AsSpan(2 * index));
        int Index(int tile, int x, int y)
        {
            int offset = tile * 16 + y * 2;
            return ((tiles[offset] >> x) & 1) + 2 * ((tiles[offset + 1] >> x) & 1);
        }

        for (int cell = 4; cell < 32; cell++) Assert.Equal(Tile(cell % 4), Tile(cell));
        for (int cell = 32; cell < 1024; cell++) Assert.Equal(0x2C01, Tile(cell));
        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
                Assert.Equal(game == "X2" ? 13 : 14, 12 + Index(1, x, y));

            int[] counts = new int[4];
            for (int column = 0; column < 4; column++)
            {
                int word = Tile(column);
                Assert.InRange(word, 0x2802, 0x2805);
                for (int x = 0; x < 8; x++) counts[Index(word & 1023, x, y)]++;
            }
            var row = BaseEngine.SurfaceRow(y, Color.Red, Color.Green, Color.Blue);
            Assert.Equal(new[] { 0, row.FirstCount, row.SecondCount, row.ThirdCount }, counts);
        }
    }
}
