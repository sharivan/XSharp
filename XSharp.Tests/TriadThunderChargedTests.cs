using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Input = XSharp.Engine.Players.X3TriadGround.Input;

namespace XSharp.Tests;

public class TriadThunderChargedTests
{
    private static readonly Input Start = new((128.75, 96.5), true, true);

    [Fact]
    public void MarkerDelaysFieldDamageOneTickAndShakeRepeatsEveryEight()
    {
        var field = new X3TriadField();
        field.Begin();
        Assert.Equal((byte?)0x48, field.Sound);
        field.Step(true, false, default);
        Assert.False(field.Released);
        field.Step(true, true, default);
        Assert.True(field.Released);
        Assert.False(field.CanDamage);
        Assert.Equal(254, field.Hitbox.Width.Floor());
        Assert.Equal(190, field.Hitbox.Height.Floor());
        for (int i = 0; i < 25; i++)
        {
            field.Step(true, false, (128.5 + i, 112.75));
            Assert.True(field.CanDamage);
            Assert.Equal(new Vector(128 + i, 112), field.Origin);
            Assert.Equal(i % 8 == 0, field.ShakeRequested);
        }
        field.Step(false, false, default);
        Assert.Equal(10, field.Routine);
        Assert.False(field.CanDamage);
        Assert.False(field.ShakeRequested);
        field.Step(false, false, default);
        Assert.Equal((byte?)0x4A, field.Sound);
        Assert.Equal(0, field.Routine);
    }

    private static X3TriadGround Release(bool right)
    {
        var arc = new X3TriadGround();
        arc.Begin(right);
        arc.Step(Start, null!, null!);
        Assert.Equal(2, arc.Phase);
        arc.Step(Start with { Marker = false }, null!, null!);
        Assert.False(arc.CanDamage);
        arc.Step(Start, (p, box) =>
        {
            Assert.Equal(4, box.Width.Floor());
            Assert.Equal(4, box.Height.Floor());
            return new(p, 4);
        }, null!);
        Assert.Equal(4, arc.Phase);
        Assert.Equal(new Vector(128, 112), arc.Origin);
        Assert.Equal(44, arc.Image);
        Assert.Equal(26, arc.Hitbox.Width.Floor());
        Assert.Equal(30, arc.Hitbox.Height.Floor());
        Assert.True(arc.CanDamage);
        return arc;
    }

    [Theory]
    [InlineData(1, 131)]
    [InlineData(-1, 125)]
    public void GroundDischargeTurnsDownAtEdgeAndTestsBothWallSamples(int sign, int x)
    {
        var arc = Release(sign > 0);
        arc.Step(Start, (p, _) => new(p, 4), null!);
        Assert.Equal(new Vector(128 + sign * 4, 112), arc.Origin);
        arc.Step(Start, (p, _) => new(p, 0), null!);
        Assert.Equal(new Vector(x, 112), arc.Origin);
        Assert.Equal(46, arc.Image);
        Assert.Equal(6, arc.Phase);
        var probes = new List<Vector>();
        arc.Step(Start, (p, _) => new(p, 0), p =>
        {
            probes.Add(p);
            return probes.Count == 1 ? (byte)0x32 : (byte)0x33;
        });
        Assert.Equal(new Vector(x, 116), arc.Origin);
        Assert.Equal(new[] { new Vector(x - sign * 8, 118), new Vector(x - sign * 8, 114) }, probes);
        arc.Step(Start, (p, _) => new(p, 0), _ => 0);
        Assert.False(arc.CanDamage);
        Assert.Equal(10, arc.Routine);
        arc.Step(Start, null!, null!);
        Assert.Equal(0, arc.Routine);
    }

    [Theory]
    [InlineData(1, 5)]
    [InlineData(-1, 6)]
    public void GroundDischargeClimbsInsideCornerAndRestoresHorizontalSpeed(int sign, byte flags)
    {
        var arc = Release(sign > 0);
        arc.Step(Start, (p, _) => new(p, flags), null!);
        Assert.Equal(new Vector(128 + 3 * sign, 112), arc.Origin);
        Assert.Equal(new Vector(-4 * sign, -4), arc.Velocity);
        arc.Step(Start, (p, _) => new(p, 0), _ => 0);
        Assert.Equal(4, arc.Phase);
        Assert.Equal(new Vector(128 + 3 * sign, 110), arc.Origin);
        Assert.Equal(new Vector(4 * sign, 4), arc.Velocity);
        arc.Step(Start, (p, _) => new(p, 8), null!);
        Assert.Equal(10, arc.Routine);
    }
}
