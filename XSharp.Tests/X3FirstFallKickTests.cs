using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X3FirstFallKickAfterAnInterruptedArmKeepsTheFreshGunRowAndZeroSpeeds()
    {
        // Catfish climb 456..463. Losing the side contact at slide entry
        // still dispatches the first shot before requesting $08/00.
        var player = PrepareX3InterruptedArm(false, 2);
        var origin = player.Origin;
        player.Tick(Keys.LEFT);
        player.Tick(Keys.LEFT);
        Assert.True(player.Falling && player.Shooting);
        Assert.Equal(new Vector(-1, 2), player.Velocity);
        Assert.True(player.MovementRequestPresentation is { Image: 0x2C });

        const Keys input = Keys.LEFT | Keys.JUMP;
        player.Tick(input);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Null(player.MovementRequestPresentation);
        Assert.True(player.AirPresentation is { Image: 0x22, Ticks: 4 });
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(origin, player.Origin);
        for (int visit = 2; visit <= 6; visit++)
        {
            player.Tick(input);
            Assert.Equal(visit, player.WallJumpAge);
            Assert.Equal(Player.WallKickPose(visit, true), player.AirPresentation);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(visit < 6 ? Vector.NULL_VECTOR :
                new Vector(player.Physics.WalkingSpeed, -player.Physics.JumpSpeed), player.Velocity);
        }
    }

    [Theory]
    [InlineData("x3", true, false, 4)]
    [InlineData("x3", false, false, 4)]
    [InlineData("x3", true, true, 3)]
    [InlineData("x2", true, false, 3)]
    public void X3FirstFallKickDoesNotRestartAnActiveFallOrChangeTheX2Entry(
        string profile, bool left, bool moving, int ticks)
    {
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        for (int y = 208; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 192 : 256, y), CollisionData.SOLID);
        var side = left ? Direction.LEFT : Direction.RIGHT;
        var held = left ? Keys.LEFT : Keys.RIGHT;
        player.Origin = (left ? 219 : 244, 250);
        player.Walk(side);
        player.ClearFloorContact();
        player.PushKeys(held);
        player.Tick(held);
        Assert.True(player.Falling);
        if (moving)
            player.Tick(held);
        var origin = player.Origin;
        var speed = player.Velocity;
        Assert.NotEqual(FixedSingle.ZERO, speed.X);
        Assert.Equal(side, player.GetWallJumpDir());
        player.Tick(held | Keys.JUMP);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(origin, player.Origin);
        Assert.True(player.AirPresentation is { Image: 0x19 } cell && cell.Ticks == ticks);
        Assert.Equal(ticks == 4 ? Vector.NULL_VECTOR : speed, player.Velocity);
    }
}
