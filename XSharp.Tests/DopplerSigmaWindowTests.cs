using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class DopplerSigmaWindowTests
{
    [Theory]
    [InlineData(9)]
    [InlineData(15)]
    public void TheBeamLatchesThePreviousPageAndClosesBeforeSignallingTheBody(int selector)
    {
        var control = new DopplerSigmaWindowControl();
        int clock = 0;
        Vector camera = (1792, 2560);
        (bool Drain, bool Done) Advance(int request = 1, int image = -1, bool closing = false) =>
            control.Advance(camera, (1900, 2700), clock++, request, image == -1 ? selector : image, false, closing);
        for (int i = 0; i < 2; i++) Advance();
        Assert.Equal((2, 0), (control.Action, control.Step));
        Advance(0);
        Assert.Equal(0, control.Step);
        Advance();
        Advance(image: 10);
        Assert.Equal(2, control.Step);
        Advance();
        Assert.Equal(4, control.Step);
        Assert.False(control.Published);
        Advance();
        Assert.True(control.Published);
        Assert.Equal(1, control.Radius);
        Advance();
        Assert.Equal(1, control.Radius);
        int calls = 0;
        while (control.Step == 4 && calls++ < 100) Advance();
        Assert.Equal((6, 48, 120), (control.Step, control.Radius, control.Timer));
        Assert.Contains(Enumerable.Range(0, 224), row => control.Edges(row).Left < control.Edges(row).Right);
        for (int i = 0; i < 120; i++) Assert.False(Advance().Done);
        Assert.Equal((8, 48, 0), (control.Step, control.Radius, control.Timer));
        for (int i = 0; i < 48; i++) Assert.False(Advance().Done);
        Assert.Equal(10, control.Step);
        Assert.True(Advance().Done);
        Assert.False(control.Published);
        Assert.False(control.Retired);
        Assert.Equal(((byte)255, (byte)0), control.Edges(120));
        Assert.False(Advance(closing: true).Done);
        Assert.True(Advance(closing: true).Done);
        Assert.True(control.Retired);
    }

    [Theory]
    [InlineData(false, 8)]
    [InlineData(true, 16)]
    public void DrainReadsTheOldEvenPageAtItsOwnDivisor(bool armor, int divisor)
    {
        var control = new DopplerSigmaWindowControl();
        Vector camera = (1792, 2560);
        int clock = 0, requests = 0;
        for (; clock <= 200; clock++)
        {
            int y = Enumerable.Range(0, 224).FirstOrDefault(i => control.Edges(i).Left + 1 < control.Edges(i).Right);
            (byte left, byte right) = control.Edges(y);
            Vector player = (1792 + (left + right + 1) / 2, 2560 + y);
            bool occupied = control.Contains(player);
            var result = control.Advance(camera, player, clock, 1, 15, armor, false);
            Assert.Equal(occupied && clock % divisor == 0, result.Drain);
            if (result.Drain) requests++;
        }
        Assert.True(requests > 0);
    }
}
