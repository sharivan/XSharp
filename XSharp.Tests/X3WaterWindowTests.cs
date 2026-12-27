using XSharp.Engine;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X3WaterWindowTests
{
    private static WaterWindow[] Project(WaterWindow window, int left, int top, int width = 256, int height = 224)
    {
        Span<WaterWindow> bands = stackalloc WaterWindow[3];
        int count = BaseEngine.ProjectX3WaterWindow(bands, window, left, top, width, height);
        return bands[..count].ToArray();
    }

    [Theory]
    [InlineData(0, 2496, 960)]
    [InlineData(1, 1536, 2096)]
    [InlineData(2, 4352, 512)]
    public void FirstWetScanlineUsesTheClippedPairAndTheSecondTextureRow(int row, int x, int y)
    {
        var window = WaterWindow.X3Row(row);
        int left = x - 64;
        foreach (int count in new[] { 1, 112, 127, 128, 223 })
        {
            int top = y - count;
            var bands = Project(window, left, top);
            Assert.Equal(2, bands.Length);
            Assert.Equal(new WaterWindow(left, left + 1, top, y), bands[0]);
            Assert.Equal(new WaterWindow(x, left + 256, y, top + 224), bands[1]);
            int offset = BaseEngine.X3WaterVOffset(window, left, top, 256, 224, 0);
            Assert.Equal(-count, offset);
            Assert.Equal(1, (bands[1].Top - top + 1 + offset) & 255);
        }
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(6, 6)]
    [InlineData(7, 7)]
    [InlineData(15, 15)]
    [InlineData(16, -240)]
    public void AClippedSurfaceDoesNotLeaveADryLineAtScreenTop(int delta, int expectedOffset)
    {
        var window = WaterWindow.X3Row(0);
        int top = 960 + delta;
        Assert.Equal(new WaterWindow(2496, 2752, top, top + 224), Assert.Single(Project(window, 2496, top)));
        Assert.Equal(expectedOffset, BaseEngine.X3WaterVOffset(window, 2496, top, 256, 224, -112));
    }

    [Fact]
    public void HorizontalEndpointsAreInclusiveAndTheLowerCountIsExclusive()
    {
        var window = WaterWindow.X3Row(2);
        // Left enters at the last possible column. The first column belongs
        // to the default runs only, so it must be dry here.
        Assert.Equal(new WaterWindow(4352, 4353, 512, 736), Assert.Single(Project(window, 4097, 512)));
        var bands = Project(window, 4862, 544);
        Assert.Equal(2, bands.Length);
        Assert.Equal(new WaterWindow(4862, 4864, 544, 767), bands[0]);
        Assert.Equal(new WaterWindow(4862, 4863, 767, 768), bands[1]);
        Assert.Equal(768, window.Bottom);
    }

    [Fact]
    public void FinalDrainBuildHasOneInnerLineBetweenTwoDefaultRuns()
    {
        // $39:B863..B871 rebuilds through $05FE. With camera Y=$0580
        // the last table has counts 126, 1, 1, 0. WH holds after the zero.
        var window = WaterWindow.X3Row(0) with { Top = 0x5FE };
        var bands = Project(window, 0x1200, 0x580);
        Assert.Equal(3, bands.Length);
        Assert.Equal(new WaterWindow(0x1200, 0x1201, 0x580, 0x5FE), bands[0]);
        Assert.Equal(new WaterWindow(0x1200, 0x1300, 0x5FE, 0x5FF), bands[1]);
        Assert.Equal(new WaterWindow(0x1200, 0x1201, 0x5FF, 0x660), bands[2]);
    }

    [Theory]
    [InlineData(2240, 848)] // Camera X + 256 equals the left edge.
    [InlineData(4863, 848)] // Camera X equals the inclusive right word.
    [InlineData(4864, 848)]
    [InlineData(2496, 736)] // The top run would occupy all 224 lines.
    [InlineData(2496, 1535)] // Camera Y equals the lower word.
    [InlineData(2496, 1536)]
    public void FallbackKeepsTheFirstColumnAndThePreviousVerticalOffset(int left, int top)
    {
        var window = WaterWindow.X3Row(0);
        Assert.Equal(new WaterWindow(left, left + 1, top, top + 224), Assert.Single(Project(window, left, top)));
        Assert.Equal(0, BaseEngine.X3WaterVOffset(window, left, top, 256, 224, 0));
        Assert.Equal(-112, BaseEngine.X3WaterVOffset(window, left, top, 256, 224, -112));
    }

    [Fact]
    public void WidescreenExtendsTheClipAndKeepsTheDefaultColumnAtTheViewOrigin()
    {
        var window = WaterWindow.X3Row(0);
        var bands = Project(window, 2176, 720, 448, 256);
        Assert.Equal(2, bands.Length);
        Assert.Equal(new WaterWindow(2176, 2177, 720, 960), bands[0]);
        Assert.Equal(new WaterWindow(2496, 2624, 960, 976), bands[1]);
        Assert.Equal(-240, BaseEngine.X3WaterVOffset(window, 2176, 720, 448, 256, 0));
        Assert.Empty(Project(window, 2176, 720, 0, 256));
        Assert.Empty(Project(window, 2176, 720, 448, 0));
        Assert.Empty(Project(default, 2176, 720));
    }

    private sealed class X3SourceFactAttribute : FactAttribute
    {
        public X3SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the local X3 USA reference image.";
        }
    }

    [X3SourceFact]
    public void SourceUsesTheInvertedMainWindowAndPairedIndirectHdmaWrites()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x08, rom.Number(0x39B6F9)); // BG3SC, one 32 x 32 map.
        Assert.Equal(0x03, rom.Number(0x39B72D)); // W34SEL, W1 inverted.
        Assert.Equal(0x04, rom.Number(0x39B745)); // TMW selects BG3.
        Assert.Equal(0x41, rom.Number(0x39B767)); // Indirect, two registers.
        Assert.Equal(0x26, rom.Number(0x39B76C)); // WH0 and WH1.
        Assert.Equal(256, rom.Number(0x39B8CA, 2));
        Assert.Equal(224, rom.Number(0x39B8F5, 2));
        Assert.Equal(240, rom.Number(0x39B917, 2));
        Assert.Equal(0x09629C, rom.Number(0x39B887, 3)); // STZ $0962 on fallback.
        Assert.Equal(0x09629C, rom.Number(0x39B935, 3)); // Same default pair on success.
        Assert.Equal(0x0964, rom.Number(0x39B93E, 2));
        Assert.Equal(0x0965, rom.Number(0x39B944, 2));
        Assert.Equal(0x0952, rom.Number(0x08831E, 2)); // Staged list.
        Assert.Equal(0x0902, rom.Number(0x088321, 2)); // Active list.
    }
}
