using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ElectricDischargeTests
{
    [X1RomFact]
    public void MandrillEmitterMotionContactAndAnimationMatchTheReviewedRevision()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        string Hash(int start, int end) => Convert.ToHexString(SHA256.HashData(
            rom.AsSpan(((start >> 16) & 127) * 32768 + (start & 32767), end - start)));
        Assert.Equal("2F7EC9AD817AFEF77A98315482B04CD18E031DDE8C4EC38B8A02916BE0F188B4", Hash(0x87FCE7, 0x87FD4F));
        Assert.Equal("C46BD47039B0A999F86381FFB07128B202E3E2BA857D43693CB003E985B1573A", Hash(0x87BBBE, 0x87BC8B));
        Assert.Equal("FDEFFB968C6D5EADEDA569D05D31093EA05B15FCEFE16AC3FD73CAB30CA109C1", Hash(0xAFD899, 0xAFD8A9));
        Assert.Equal("2767B3682E89A79D259EB809473C21AF08910A633E5683D9C7E62C0DB3EA9AD7", Hash(0x87FDC7, 0x87FED5));
        Assert.Equal("DC3DAADDEAF1C8B80AC9611EBCBFDA997DD1EB7D4DA994CC9B6410FC432BF6E4", Hash(0x87F5FF, 0x87F796));
    }

    [Theory]
    [InlineData(32)]
    [InlineData(64)]
    public void FullPoolDoesNotImmediatelyRetryOrResetThePeriod(byte interval)
    {
        var control = new ElectricDischargeControl();
        control.Reset();
        int calls = 0;
        bool Emit() => ++calls != 1;
        Assert.False(control.Advance(interval, Emit));
        Assert.Equal(0, control.Remaining);
        for (int i = 1; i < 256; i++)
            Assert.False(control.Advance(interval, Emit));
        Assert.Equal(1, calls);
        Assert.True(control.Advance(interval, Emit));
        Assert.Equal(interval, control.Remaining);
        for (int i = 1; i < interval; i++)
            Assert.False(control.Advance(interval, Emit));
        Assert.True(control.Advance(interval, Emit));
        Assert.Equal(3, calls);
    }

    [Theory]
    [InlineData(Direction.LEFT, -3, 0)]
    [InlineData(Direction.RIGHT, 3, 0)]
    [InlineData(Direction.UP, 0, -3)]
    [InlineData(Direction.DOWN, 0, 3)]
    public void DelayedArcKeepsItsSlotFractionsAndCyclesThroughTheOriginalImages(Direction direction, int dx, int dy)
    {
        var arc = new ElectricArcControl();
        Vector start = new((FixedSingle)498.75, (FixedSingle)806.5);
        arc.Initialize(start, direction, 64);
        int[] images = [0, 0, 1, 2, 2, 1];
        for (int tick = 0; tick <= 171; tick++)
        {
            if (tick != 0)
                Assert.Equal(tick < 171, arc.Advance());
            Assert.Equal(images[tick % 6], arc.Image);
            Assert.Equal(new Vector(dx, dy), arc.Velocity);
            int steps = System.Math.Max(0, tick - 64);
            Assert.Equal(start + (steps * dx, steps * dy), arc.Origin);
            Assert.Equal(System.Math.Max(0, 64 - tick), arc.Delay);
        }
    }
}
