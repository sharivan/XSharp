using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 0)]
    [InlineData(true, 4)]
    [InlineData(false, 4)]
    public void X2IdleJumpSkipsTheTurnAndWalkResumeCounterUntilTheFirstMovingVisit(bool faceRight, int resume)
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        var incoming = faceRight ? Direction.RIGHT : Direction.LEFT;
        player.Direction = incoming;
        player.WalkingResumeUpdates = resume;
        var origin = player.Origin;
        var buttons = Keys.JUMP | (faceRight ? Keys.LEFT : Keys.RIGHT);
        player.Tick(buttons, true);
        Assert.True(player.NormalJumping);
        Assert.Equal(resume, player.WalkingResumeUpdates);
        Assert.Equal(incoming, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.X);
        Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
        player.Tick(buttons, true);
        Assert.Equal(incoming.Oposite(), player.Direction);
        var speed = faceRight ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed;
        Assert.Equal(speed, player.Velocity.X);
        Assert.Equal(origin.X + speed, player.Origin.X);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2IdleDashJumpDefersTheOppositeTurnUntilTheFirstAscent(bool faceRight, bool fire)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var poses = new List<(Direction Facing, byte? Gun)>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add((p.X2ShotDirection, p.CaptureX2GunPose())));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        var incoming = faceRight ? Direction.RIGHT : Direction.LEFT;
        player.Direction = incoming;
        var turn = faceRight ? Keys.LEFT : Keys.RIGHT;
        var origin = player.Origin;
        var input = turn | Keys.JUMP | Keys.DASH | (fire ? Keys.SHOT : Keys.NONE);
        player.Tick(input, true);

        Assert.True(player.NormalJumping);
        Assert.Equal(incoming, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(0), player.Velocity.X);
        Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
        Assert.Equal((byte)(fire ? 57 : 54), player.HorizontalDashPresentation?.Image);
        Assert.Equal((byte)2, player.HorizontalDashPresentation?.Ticks);
        Assert.Null(player.X2GroundRequestPresentation);
        if (fire)
        {
            var shot = Assert.Single(poses);
            Assert.Equal(incoming, shot.Facing);
            Assert.Equal((byte)38, shot.Gun);
        }
        else
            Assert.Empty(poses);

        player.Tick(input, true);
        Assert.Equal(incoming.Oposite(), player.Direction);
        var speed = faceRight ? -player.Physics.DashSpeed : player.Physics.DashSpeed;
        Assert.Equal(speed, player.Velocity.X);
        Assert.Equal(origin.X + speed, player.Origin.X);
        Assert.Null(player.HorizontalDashPresentation);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2IdleDashJumpBypassesTheWalkResumeDecrement(bool jump)
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        player.WalkingResumeUpdates = 4;
        var origin = player.Origin;
        player.Tick(jump ? Keys.DASH | Keys.JUMP : Keys.LEFT, true);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(jump, player.NormalJumping);
        Assert.Equal(jump ? 4 : 3, player.WalkingResumeUpdates);
        Assert.Equal(jump ? Direction.RIGHT : Direction.LEFT, player.Direction);
        Assert.Equal(!jump, player.WalkingOnly);
    }
}
