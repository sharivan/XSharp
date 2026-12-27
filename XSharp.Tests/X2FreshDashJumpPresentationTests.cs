using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(PlayerState.STAND, false)]
    [InlineData(PlayerState.PRE_WALK, false)]
    [InlineData(PlayerState.WALK, false)]
    [InlineData(PlayerState.STAND, true)]
    [InlineData(PlayerState.PRE_WALK, true)]
    [InlineData(PlayerState.WALK, true)]
    public void X2FreshDashJumpKeepsTheOutgoingDashImageAndMuzzle(PlayerState start, bool fire)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var poses = new List<byte?>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.CaptureX2GunPose()));
        var direction = start == PlayerState.STAND ? Keys.NONE : Keys.RIGHT;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, direction);
        player.Direction = Direction.RIGHT;
        if (start != PlayerState.STAND)
            player.Walk(Direction.RIGHT, start == PlayerState.PRE_WALK);
        var animation = new PlayerAnimationController();
        var input = direction | Keys.DASH | Keys.JUMP | (fire ? Keys.SHOT : Keys.NONE);
        animation.BeforePlayerUpdate(player);
        player.Tick(input, animate: true);
        animation.AfterPlayerMotion(player);

        // Gator Capsule 1985 (walking), 2546 (idle) and 3358 (startup)
        // all enter $06/00 from the first dash cell with its full duration.
        Assert.True(player.NormalJumping);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.Equal((byte)(fire ? 57 : 54), player.HorizontalDashPresentation?.Image);
        Assert.Equal((byte)2, player.HorizontalDashPresentation?.Ticks);
        if (fire)
            Assert.Equal((byte)38, Assert.Single(poses));
        else
        {
            Assert.Empty(poses);
            Assert.Equal(new X2PlayerAnimationState(2, 0, 54, 0xA614), animation.OriginalState);
        }

        animation.BeforePlayerUpdate(player);
        player.Tick(input, animate: true);
        animation.AfterPlayerMotion(player);
        Assert.Null(player.HorizontalDashPresentation);
        if (!fire)
            Assert.Equal(new X2PlayerAnimationState(3, 0, 23, 0xA517), animation.OriginalState);
    }
}
