using XSharp.Bosses.X2;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class X2AgileFlyerArtTests
{
    [Fact]
    public void TwoWideArmPosesRequireAnExplicitOptIn()
    {
        using var source = GetType().Assembly.GetManifestResourceStream("Objects/X2/AgileFlyer.bin");
        Assert.NotNull(source);
        using var reader = new BinaryReader(source);
        var colors = Enumerable.Range(0, 3).Select(_ => NativeObjectArt.ReadColors(reader)).ToArray();
        var tiles = reader.ReadBytes(3136);
        long directory = source.Position;
        Assert.Throws<InvalidDataException>(() =>
            NativeObjectArt.ReadGroup(reader, "Original", 22, tiles, colors[2]));
        foreach (var palette in colors)
        {
            source.Position = directory;
            var group = NativeObjectArt.ReadGroup(reader, "Original", 22, tiles, palette, maxWidth: 128);
            Assert.Equal(22, group.Frames.Length);
            for (int i = 0; i <= 7; i++)
            {
                var frame = group.Frames[i];
                Assert.Equal((i == 7 ? 6 : 8, 8, 16 * (i + 1), 16),
                    (frame.X, frame.Y, frame.Width, frame.Height));
                Assert.Contains(frame.Pixels, value => value != 0);
            }
            Assert.Equal((16, 32), (group.Frames[8].Width, group.Frames[8].Height));
            Assert.Equal((16, 15), (group.Frames[15].Width, group.Frames[15].Height));
        }
        var quadrant = reader.ReadBytes(AgileFlyerArt.SatelliteBytes);
        Assert.Equal(source.Length, source.Position);
        int previous = 0;
        for (int i = 0; i < 12; i++)
        {
            var image = AgileFlyerArt.SatellitePixels(quadrant, i);
            int count = image.Count(color => color != 0);
            Assert.True(count > previous);
            previous = count;
            for (int y = 0; y < 48; y++)
            for (int x = 0; x < 48; x++)
            {
                Assert.Equal(image[y * 96 + x], image[(95 - y) * 96 + x]);
                Assert.Equal(image[y * 96 + x], image[y * 96 + 95 - x]);
            }
        }
        Assert.Throws<InvalidDataException>(() => AgileFlyerArt.SatellitePixels(quadrant[..^1], 0));
    }
}
