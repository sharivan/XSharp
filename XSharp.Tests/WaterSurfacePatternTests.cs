using System.Drawing;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class WaterSurfacePatternTests
{
    [Theory]
    [InlineData(256, 16, 256, 16)]
    [InlineData(768, 48, 256, 16)]
    [InlineData(859, 37, 371, 13)]
    [InlineData(251, 11, 320, 15)]
    public void EveryPhaseKeepsPixelCentersAndLeavesOutsideSamplesUntouched(
        int width, int height, int viewWidth, int viewHeight)
    {
        using var stream = typeof(WaterSurfacePatternTests).Assembly
            .GetManifestResourceStream("Objects/X3/PressFlood.bin");
        Assert.NotNull(stream);
        byte[] strip = new byte[2176];
        stream.ReadExactly(strip);
        var pattern = BaseEngine.WaterSurfacePattern.Read(new MemoryStream(strip));
        var actual = new byte[width * height];
        foreach (int phase in Enumerable.Range(0, 32))
        {
            int left = phase - 7;
            int top = phase % 12 - 8;
            var clip = Rectangle.FromLTRB(phase, 0, width - 20, height - 1);
            pattern.Project(clip, 0, left, top, viewWidth, viewHeight, width, height);
            for (int pass = 0; pass < 2; pass++)
            {
                Array.Clear(actual);
                for (int slot = 0; slot < 3; slot++)
                foreach (var region in pattern.Regions(slot))
                {
                    Assert.True(clip.Contains(region) && region.Width > 0 && region.Height > 0);
                    for (int y = region.Top; y < region.Bottom; y++)
                    for (int x = region.Left; x < region.Right; x++)
                    {
                        ref byte sample = ref actual[y * width + x];
                        if (sample != 0) Assert.Fail($"Overlap at ({x},{y}) phase {phase}.");
                        sample = (byte)(slot + 1);
                    }
                }
                for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    int row = top + (2 * y + 1) * viewHeight / (2 * height);
                    int u = left + (2 * x + 1) * viewWidth / (2 * width);
                    int expected = 0;
                    if (clip.Contains(x, y) && row is >= 0 and < 8)
                    {
                        int at = 64 + (u >> 3 & 3) * 16 + row * 2;
                        int bit = 7 - (u & 7);
                        expected = (strip[at] >> bit & 1) + (strip[at + 1] >> bit & 1) * 2;
                    }
                    if (actual[y * width + x] != expected)
                        Assert.Fail($"({x},{y}) phase {phase} expected {expected}, got {actual[y * width + x]}.");
                }
                // Repeating a frame must reuse precisely the same geometry.
                pattern.Project(clip, 0, left, top, viewWidth, viewHeight, width, height);
            }
        }
    }
}
