using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class NativePauseMenuLayoutTests
{
    private static uint[] Source()
    {
        return Enumerable.Range(0, 256 * 224).Select(value => 0xFF000000u | (uint) value).ToArray();
    }

    [Theory]
    [InlineData("X1")]
    [InlineData("X2")]
    [InlineData("X3")]
    public void ExpandedEmptyPaneAreasKeepTheNativeClearColor(string game)
    {
        using var stream = typeof(NativePauseMenuLayoutTests).Assembly.GetManifestResourceStream($"Menus/{game}/equipment.xmenu")!;
        var package = SnesMenuPackage.Load(stream);
        uint[] source = new uint[256 * 224], target = new uint[400 * 224];
        INativePauseMenuRaster raster = game switch
        {
            "X1" => new X1PauseMenuRaster(package),
            "X2" => new X2PauseMenuRaster(package),
            _ => new X3PauseMenuRaster(package)
        };
        NativePauseMenuView view = game switch
        {
            "X1" => new X1PauseMenuView(),
            "X2" => new X2PauseMenuView(),
            _ => new X3PauseMenuView()
        };
        raster.Render(source, view);
        NativePauseMenuLayout.Compose(game, source, target, 400, 224);
        uint background = source[80 * 256 + 120];
        int left = game == "X1" ? 144 : 20, right = game == "X1" ? 256 : 40;
        for (int y = 40; y < 110; y++)
            for (int x = left; x < right; x++)
                Assert.Equal(background, target[y * 400 + x]);
    }
    [Theory]
    [InlineData("X1")]
    [InlineData("X2")]
    [InlineData("X3")]
    public void ReferenceViewportPreservesEveryOriginalPixel(string game)
    {
        var source = Source();
        var target = new uint[source.Length];
        foreach (var mode in Enum.GetValues<NativePauseLayoutMode>())
        {
            NativePauseMenuLayout.Compose(game, source, target, 256, 224, mode);
            Assert.Equal(source, target);
        }
    }
    [Theory]
    [InlineData(1024, 768)]
    [InlineData(1280, 720)]
    [InlineData(1920, 1080)]
    [InlineData(3440, 1440)]
    [InlineData(600, 900)]
    [InlineData(375, 667)]
    [InlineData(320, 200)]
    public void ReflowSupportsWindowAspectAndPreservesWholeContentBlocks(int windowWidth, int windowHeight)
    {
        var (width, height) = NativePauseMenuLayout.Canvas(windowWidth, windowHeight);
        Assert.True(width >= 256 && height >= 224);
        Assert.InRange(System.Math.Abs(width / (double) height - windowWidth / (double) windowHeight), 0, 0.01);
        var source = Source();
        var target = new uint[width * height];
        foreach (var game in new[] { "X1", "X2", "X3" })
        {
            NativePauseMenuLayout.Compose(game, source, target, width, height);
            if (game == "X1")
            {
                AssertBlock(source, target, width, 24, 32, 104, 88, 24, 32);
                AssertBlock(source, target, width, 128, 32, 104, 88, width - 128, 32);
            }
            else if (game == "X2")
                AssertBlock(source, target, width, 18, 16, 102, 188, 8 + (width / 2 - 8 - 102) / 2, 16);
            else
                AssertBlock(source, target, width, 16, 16, 104, 188, 8 + (width / 2 - 8 - 104) / 2, 16);
            NativePauseMenuLayout.Compose(game, source, target, width, height, NativePauseLayoutMode.Original);
            AssertBlock(source, target, width, 0, 0, 256, 224, (width - 256) / 2, (height - 224) / 2);
        }
    }
    [Fact]
    public void ExtensionPageCanvasIsPreservedAndInvalidGeometryIsRejected()
    {
        var source = Source();
        var target = new uint[400 * 224];
        NativePauseMenuLayout.Compose("X3", source, target, 400, 224, hostPage: true);
        AssertBlock(source, target, 400, 9, 16, 115, 192, 8 + (200 - 8 - 115) / 2, 16);
        Assert.Throws<ArgumentException>(() => NativePauseMenuLayout.Compose("X3", source, target, 200, 224));
        Assert.Throws<ArgumentException>(() => NativePauseMenuLayout.Compose("X4", source, target, 400, 224));
        Assert.Throws<ArgumentException>(() => NativePauseMenuLayout.Compose("X3", source, source, 256, 224));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativePauseMenuLayout.Canvas(0, 720));
        Assert.Throws<ArgumentException>(() => (PauseMenuProfile.X3 with { NativeLayout = (NativePauseLayoutMode) 99 }).Validate());
    }
    private static void AssertBlock(uint[] source, uint[] target, int targetWidth, int sx, int sy, int width, int height, int dx, int dy)
    {
        for (int row = 0; row < height; row++)
            Assert.Equal(source.AsSpan((sy + row) * 256 + sx, width).ToArray(), target.AsSpan((dy + row) * targetWidth + dx, width).ToArray());
    }
}
