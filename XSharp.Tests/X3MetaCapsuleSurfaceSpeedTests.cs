using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void MetaCapsuleSlowsBothAxesAndIntegratesOnlyTheActiveTangent(int sign)
    {
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(0);
        EnableX3ProjectileSlots();
        player.Origin = body.Origin + (100, -8);
        AdvanceMetaCapsule(body, 36);
        var shot = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        shot.KillOnOffscreen = false;
        CompleteSpawns();
        AdvanceMetaCapsule(shot, 1 + 30 + 91);
        Assert.Equal(28, shot.Remaining);
        shot.Origin = (100.75, 181.75);
        shot.Velocity = (sign * 1.5, 1.25);
        AdvanceMetaCapsule(shot);
        var speed = FixedSingle.FromSubpixels(170);
        var floor = new Vector(100.75 + sign * 1.5, 184);
        Assert.Equal(floor, shot.Origin);
        Assert.Equal(new Vector(sign * speed, -speed), shot.Velocity);
        Assert.Equal(27, shot.Remaining);
        var copy = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>(), actor => actor != shot);
        CompleteSpawns();
        Assert.Equal(new Vector(-sign * 2, 0), copy.Velocity);
        Assert.Equal(28, copy.Remaining);

        // Equal integer Y with an upward speed selects the upper probe.
        // The missing support changes the active axis on the next visit.
        AdvanceMetaCapsule(shot);
        Assert.Equal(floor + (sign * speed, 0), shot.Origin);
        Assert.Equal(new Vector(sign * speed, speed), shot.Velocity);
        AdvanceMetaCapsule(shot);
        Assert.Equal(floor + (sign * speed, speed), shot.Origin);
        Assert.Equal(new Vector(sign * speed, speed), shot.Velocity);
        AdvanceMetaCapsule(shot);
        Assert.Equal(floor + (2 * sign * speed, speed), shot.Origin);
        Assert.Equal(24, shot.Remaining);
    }
}
