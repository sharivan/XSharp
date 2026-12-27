using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X1KuwangerAscentKeepsTheLastLedgePixelAtBothAirSpeeds(bool dash, bool left)
    {
        // Stage 7 regular and dash jumps translated by whole map cells.
        // Mirror the two measured right approaches for the left controls.
        engine.World.ForegroundLayout.AddMap((left ? 192 : 256, 256), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.ClearFloorContact();
        var speed = dash ? player.Physics.DashSpeed : player.Physics.WalkingSpeed;
        player.SetAirSpeed(speed);
        player.AscendingJump(dash ? 15 : 8);
        var side = left ? Direction.LEFT : Direction.RIGHT;
        var keys = (left ? Keys.LEFT : Keys.RIGHT) | Keys.JUMP;
        player.Direction = side;
        Vector Position(int x, int fraction, int y, int subY) => new(
            FixedSingle.FromPixelsAndSubPixels(left ? 463 - x : x, left ? 255 - fraction : fraction),
            FixedSingle.FromPixelsAndSubPixels(y, subY));
        player.Origin = dash ? Position(248, 223, 249, 188) : Position(247, 178, 252, 48);
        var vx = left ? -speed : speed;
        player.Velocity = (dash ? vx : -vx, FixedSingle.FromSubpixels(dash ? -467 : -915));
        player.PushKeys(keys);
        player.Tick(keys);
        Assert.Equal(dash ? Position(248, 84, 248, 41) : Position(248, 42, 248, 221), player.Origin);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(dash ? -403 : -851)), player.ControllerVelocity);
        Assert.Equal(side, player.ResolvedWallContact);
        Assert.False(player.Landed);

        player.Tick(keys);
        Assert.Equal(dash ? Position(251, 201, 246, 214) : Position(249, 162, 245, 202), player.Origin);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(dash ? -339 : -787)), player.ControllerVelocity);
        Assert.Equal(Direction.NONE, player.ResolvedWallContact);
    }

    [Theory]
    [InlineData(true, 256, 247, false)]
    [InlineData(true, 256, 248, true)]
    [InlineData(true, 224, 249, true)]
    [InlineData(true, 224, 250, false)]
    [InlineData(false, 256, 248, false)]
    public void X1KuwangerSideIntervalKeepsItsUpperLimitAndTheClassicPreset(bool strict, int tileY, int y, bool contact)
    {
        engine.World.ForegroundLayout.AddMap((192, tileY), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(strict ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.MegaManX);
        player.Origin = (215, y);
        Assert.Equal(contact, player.WorldCollider.BlockedLeft);
    }
}
