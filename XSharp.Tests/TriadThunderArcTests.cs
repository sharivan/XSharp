using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Input = XSharp.Engine.Players.X3TriadNode.Input;

namespace XSharp.Tests;

public class TriadThunderArcTests
{
    private static readonly Input Start = new((128.75, 112.25), false);

    [Theory]
    [InlineData(0, -16, -8, 10)]
    [InlineData(1, 0, 24, 16)]
    [InlineData(2, 16, -8, 10)]
    public void LinkFollowsPlayerAndEnablesContactAfterTheAnimationFlag(int index, int dx, int dy, int image)
    {
        var arc = new X3TriadArc();
        arc.Begin(index, false, false, Start, new(0, 128, 64));
        Assert.Equal((byte?)0x3D, arc.Sound);
        Assert.Equal(index == 0, arc.Mirror);
        Assert.Equal(image, arc.Image);
        Assert.False(arc.CanDamage);
        for (int i = 1; i <= 30; i++)
        {
            arc.Step(Start with { Player = (128.75 + i, 112.25) });
            Assert.Equal(new Vector(128.5 + i + dx, 112.25 + dy), arc.Origin);
            Assert.Equal(i >= 5, arc.CanDamage);
        }
        Assert.Equal(2, arc.Phase);
        for (int i = 0; i < 5; i++) arc.Step(Start);
        Assert.Equal(10, arc.Routine);
        Assert.False(arc.CanDamage);
        arc.Step(Start);
        Assert.False(arc.Visible);
    }

    [Theory]
    [InlineData(0, 0, -40, 0, -2048)]
    [InlineData(1, -32, 24, -1636, 1228)]
    [InlineData(2, 32, 24, 1636, 1228)]
    public void OutgoingArcDetachesAfterSeventeenUpdatesAndKeepsFlyingWithoutLinks(
        int index, int x, int y, int vx, int vy)
    {
        foreach (int sign in new[] { 1, -1 })
        {
            var arc = new X3TriadArc();
            arc.Begin(index, true, sign < 0, Start);
            Assert.Equal((byte?)0x3E, arc.Sound);
            Assert.Equal(index == 1, arc.Mirror);
            Assert.True(arc.CanDamage);
            Vector origin = (128 + x, 112 + sign * y);
            Vector speed = (vx / 256.0, sign * vy / 256.0);
            Assert.Equal(speed, arc.Velocity);
            for (int i = 1; i <= 17; i++)
            {
                arc.Step(Start);
                Assert.Equal(origin, arc.Origin);
                Assert.Equal(i == 17 ? 6 : 4, arc.Phase);
                if (index != 0 && i == 16) Assert.Equal(32, arc.Hitbox.Width.Floor());
                if (index != 0 && i == 17) Assert.Equal(10, arc.Hitbox.Width.Floor());
            }
            arc.Step(Start with { Linked = false, Player = (5, 5) });
            Assert.Equal(origin + speed, arc.Origin);
            Assert.False(arc.ScatterRequested);
            for (int i = 0; i < 65 && arc.Routine != 0; i++) arc.Step(Start);
            Assert.Equal(0, arc.Routine);
        }
    }

    [Fact]
    public void InterruptedConnectionRequestsScatterOnlyOnce()
    {
        var arc = new X3TriadArc();
        arc.Begin(0, false, true, Start);
        arc.Step(Start with { Linked = false });
        Assert.True(arc.ScatterRequested);
        Assert.False(arc.CanDamage);
        arc.Step(Start);
        Assert.False(arc.ScatterRequested);
    }
}
