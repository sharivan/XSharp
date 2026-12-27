using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Graphics.Snes;
using Xunit;
using Color = XSharp.Graphics.Color;
using Rectangle = System.Drawing.Rectangle;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void WaterColorPassSharesTheMovingBossLineWithoutASecondOverlay()
    {
        _ = WaterPlayer();
        var water = PrepareCrabWater();
        var source = Assert.IsAssignableFrom<IDynamicWaterSource>(engine.Boss);
        Assert.False(engine.Boss is ISceneOverlayEntity);
        Assert.Equal(115, engine.CurrentWaterSurface);
        Assert.Equal(engine.CurrentWaterSurface, source.GetSurfaceY(engine.Camera.LeftTop));
        water.Advance(0);
        Assert.Equal(114, engine.CurrentWaterSurface);
        Assert.False(source.IsSubmerged((40, 114)));
        Assert.True(source.IsSubmerged((40, 115)));
        Assert.Null(source.GetSurfaceY((256, 115)));
        water.Advance(0, defeated: true);
        Assert.Equal(114, engine.CurrentWaterSurface);
    }
}

public sealed class WaterColorMathTests
{
    [Theory]
    [InlineData(-257, -256, -240)]
    [InlineData(-256, -256, -240)]
    [InlineData(-241, -241, -240)]
    [InlineData(-240, -240, -240)]
    [InlineData(-239, -239, -239)]
    [InlineData(-1, -1, -1)]
    [InlineData(0, 8, 0)]
    [InlineData(1, 8, 1)]
    [InlineData(7, 8, 7)]
    [InlineData(8, 8, 8)]
    [InlineData(15, 8, 15)]
    [InlineData(16, 8, -240)]
    [InlineData(17, 8, -240)]
    public void VerticalScrollRedirectsAtTheNativeCameraThresholds(int delta, int x2, int x3)
    {
        Assert.Equal(x2, BaseEngine.WaterScrollY(OriginalGame.X2, 626 + delta, 626));
        Assert.Equal(x3, BaseEngine.WaterScrollY(OriginalGame.X3, 960 + delta, 960));
    }

    [Fact]
    public void HalfAdditionTruncatesBeforeExpansionAndPreservesAlpha()
    {
        for (int water = 0; water < 32; water++)
        for (int source = 0; source < 256; source++)
        {
            int value = (source / 8 + water) / 2;
            int expanded = value * 8 + value / 4;
            var pixel = new Color(source, source, source, 255 - source);
            var tint = new SnesWaterColor(new Color(water * 8, water * 8, water * 8));
            Assert.Equal(new Color(expanded, expanded, expanded, pixel.A), tint.Apply(pixel));
        }
    }

    [Fact]
    public void AnimatedSurfaceAveragesAfterMixingEachPaletteSlot()
    {
        var world = new Color(135, 65, 204, 77);
        var first = new Color(16, 48, 80);
        var second = new Color(0, 16, 48);
        var third = new Color(48, 184, 240);
        // Row two contains 11, 9 and 12 samples. The three red half-adds
        // expand to 74, 66 and 90, giving (11*74 + 9*66 + 12*90 + 16)/32.
        Assert.Equal(new Color(78, 77, 166, 77), BaseEngine.SurfaceRow(2, first, second, third).Apply(world));
        Assert.Equal(new Color(77, 75, 163, 77), BaseEngine.SurfaceRow(2, third, second, first).Apply(world));
    }

    [Theory]
    [InlineData(256, 224, 256, 224, 0, 0)]
    [InlineData(512, 448, 256, 224, 128, 60)]
    [InlineData(341, 325, 320, 280, -5, 1)]
    [InlineData(173, 99, 256, 224, 6, 76)]
    [InlineData(131, 73, 320, 280, 3, 166)]
    [InlineData(38, 45, 76, 90, 31, 72)]
    [InlineData(83, 35, 83, 35, 123, 36)]
    public void BandsCoverExactlyTheVisibleWindowAtPixelCenters(int width, int height, int viewWidth, int viewHeight,
        int left, int top)
    {
        var window = new WaterWindow(32, 189, 70, 168);
        var region = BaseEngine.WaterPixels(window, left, top, viewWidth, viewHeight, width, height);
        Color[] edge = [new(16, 48, 80), new(0, 16, 48), new(48, 184, 240)];
        var fill = new Color(0, 0, 40);
        var bands = new BaseEngine.WaterBand[9];
        int count = BaseEngine.MakeWaterBands(bands, region, window.Top, top, viewHeight, height, fill, edge);
        for (int i = 0; i < count; i++)
        {
            Assert.Equal(region.Left, bands[i].Region.Left);
            Assert.Equal(region.Right, bands[i].Region.Right);
            Assert.Equal(i == 0 ? region.Top : bands[i - 1].Region.Bottom, bands[i].Region.Top);
            Assert.True(bands[i].Region.Height > 0);
        }
        Assert.Equal(region.Bottom, count == 0 ? 0 : bands[count - 1].Region.Bottom);

        for (int y = 0; y < height; y++)
        {
            int worldY = top + (2 * y + 1) * viewHeight / (2 * height);
            int row = worldY - window.Top;
            for (int x = 0; x < width; x++)
            {
                int worldX = left + (2 * x + 1) * viewWidth / (2 * width);
                bool wet = worldX is >= 32 and < 189 && worldY is >= 70 and < 168;
                Assert.Equal(wet, region.Contains(x, y));
            }

            if (y < region.Top || y >= region.Bottom) continue;
            var band = Assert.Single(bands.Take(count), b => b.Region.Contains(region.Left, y));
            var expected = row >= 8 ? new SnesWaterColor(fill) : BaseEngine.SurfaceRow(row, edge[0], edge[1], edge[2]);
            Assert.Equal(expected, band.Color);
        }
    }

    [Fact]
    public void NoOverlapAndUnanimatedRowsNeedNoExtraPasses()
    {
        var window = new WaterWindow(2496, 4864, 960, 1536);
        Assert.Equal(Rectangle.Empty, BaseEngine.WaterPixels(window, 2240, 950, 256, 224, 768, 672));
        Assert.Equal(Rectangle.Empty, BaseEngine.WaterPixels(window, 4864, 950, 256, 224, 768, 672));
        Assert.Equal(Rectangle.Empty, BaseEngine.WaterPixels(window, 2500, 736, 256, 224, 768, 672));
        Assert.Equal(Rectangle.Empty, BaseEngine.WaterPixels(window, 2500, 1536, 256, 224, 768, 672));
        var region = BaseEngine.WaterPixels(window, 2241, 737, 256, 224, 768, 672);
        Assert.Equal(new Rectangle(765, 669, 3, 3), region);

        var water = new Color(0, 16, 48);
        var bands = new BaseEngine.WaterBand[9];
        region = new Rectangle(0, 0, 768, 672);
        Assert.Equal(1, BaseEngine.MakeWaterBands(bands, region, 960, 960, 224, 672, water, [water, water, water]));
        Assert.Equal(region, bands[0].Region);
        Assert.Equal(1, BaseEngine.MakeWaterBands(bands, region, 960, 969, 224, 672, water, [Color.Red, Color.Green, Color.Blue]));
        Assert.Equal(new SnesWaterColor(water), bands[0].Color);
    }
}
