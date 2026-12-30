using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class SnesSubscreenColorTests
{
    private const int Width = 256;
    private const int Height = 224;
    private const int Pixel = unchecked((int)0xFF082110);
    private const int Secondary = unchecked((int)0xFF103142);
    private const int Added = unchecked((int)0xFF185252);

    private static SnesWindowColorFrame Frame(byte select = 2, byte mode = 0x13)
    {
        var f = new SnesWindowColorFrame();
        f.Configure(0x13, 0, 0, 0, 0, 0, 0, select, mode, 31, 31, 31, new byte[448], new byte[448]);
        return f;
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(4, false)]
    [InlineData(5, true)]
    [InlineData(6, false)]
    public void SubscreenMathReplacesTheFixedColorOnlyAtOpaqueEligiblePixels(int plane, bool math)
    {
        int[] sub = new int[Width * Height];
        sub[0] = sub[2] = Secondary;
        sub[1] = 0x00FFFFFF;
        sub[3] = unchecked((int)0xFF000000);
        var frame = Frame();
        frame.SetSubscreen(sub);
        int[] main = Enumerable.Repeat(Pixel, sub.Length).ToArray();
        frame.Apply(main, Width, Height, (SnesColorLayer)plane);
        Assert.Equal(math ? Added : Pixel, main[0]);
        Assert.Equal(math ? -1 : Pixel, main[1]);
        Assert.Equal(math ? Added : Pixel, main[2]);
        Assert.Equal(Pixel, main[3]);
    }

    [Theory]
    [InlineData(0x53, 0x082929)]
    [InlineData(0x93, 0)]
    [InlineData(0xD3, 0)]
    public void SubscreenHalfMathAppliesToTheSecondOperandOnlyWhenPresent(int mode, int expected)
    {
        int[] sub = new int[Width * Height];
        sub[0] = Secondary;
        var frame = Frame(mode: (byte)mode);
        frame.SetSubscreen(sub);
        int[] main = Enumerable.Repeat(Pixel, sub.Length).ToArray();
        frame.Apply(main, Width, Height, SnesColorLayer.Bg1);
        Assert.Equal(expected, main[0] & 0xFFFFFF);
        Assert.Equal((mode & 0x80) != 0 ? 0 : 0xFFFFFF, main[1] & 0xFFFFFF);
    }

    [Fact]
    public void SubscreenMathUsesNativeCoordinatesInThePreparedRowCache()
    {
        int[] sub = new int[Width * Height];
        sub[1] = sub[Width] = sub[^1] = Secondary;
        var frame = Frame();
        frame.SetSubscreen(sub);
        frame.Prepare(Width * 2);
        int[] main = Enumerable.Repeat(Pixel, sub.Length * 4).ToArray();
        frame.Apply(main, 512, 448, SnesColorLayer.ObjectHigh, viewWidth: Width, viewHeight: Height);
        Assert.Equal(-1, main[1]);
        Assert.Equal(Added, main[2]);
        Assert.Equal(Added, main[515]);
        Assert.Equal(Added, main[1024]);
        Assert.Equal(-1, main[1026]);
        Assert.Equal(Added, main[^1]);
    }

    [Fact]
    public void SubscreenMathKeepsTheExtraViewportOutsideTheNativeImage()
    {
        var frame = Frame();
        int[] sub = Enumerable.Repeat(Secondary, Width * Height).ToArray();
        frame.SetSubscreen(sub);
        frame.Prepare(272);
        int[] main = Enumerable.Repeat(Pixel, 272 * 240).ToArray();
        frame.Apply(main, 272, 240, SnesColorLayer.Bg1);
        Assert.Equal(-1, main[7 * 272 + 8]);
        Assert.Equal(-1, main[8 * 272 + 7]);
        Assert.Equal(Added, main[8 * 272 + 8]);
        Assert.Equal(Added, main[231 * 272 + 263]);
        Assert.Equal(-1, main[231 * 272 + 264]);
        Assert.Equal(-1, main[232 * 272 + 263]);
    }

    [Fact]
    public void SubscreenMathClearsTheImageOnReconfigurationIncludingTheSameRegisterValues()
    {
        var frame = Frame();
        int[] sub = Enumerable.Repeat(Secondary, Width * Height).ToArray();
        frame.SetSubscreen(sub);
        int[] main = Enumerable.Repeat(Pixel, sub.Length).ToArray();
        frame.Apply(main, Width, Height, SnesColorLayer.Bg1);
        Assert.Equal(Added, main[0]);
        frame.Configure(0x13, 0, 0, 0, 0, 0, 0, 2, 0x13, 31, 31, 31, new byte[448], new byte[448]);
        frame.Apply(main, Width, Height, SnesColorLayer.Bg1);
        Assert.Equal(-1, main[0]);
    }

    [Fact]
    public void SubscreenMathStillUsesTheFixedColorWhenBitOneIsClear()
    {
        var frame = Frame(select: 0);
        int[] sub = Enumerable.Repeat(Secondary, Width * Height).ToArray();
        frame.SetSubscreen(sub);
        int[] main = Enumerable.Repeat(Pixel, sub.Length).ToArray();
        frame.Apply(main, Width, Height, SnesColorLayer.Bg1);
        Assert.Equal(-1, main[0]);
        Assert.Throws<ArgumentException>(() => frame.SetSubscreen(new int[sub.Length - 1]));
    }
}
