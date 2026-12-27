using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe X2AtPlatformEdge(PlayerState state, Keys held)
    {
        // Gator Capsule, translated by whole tiles. The previous walk step
        // cleared support at the right edge while the state remained $04.
        engine.World.ForegroundLayout.AddMap((112, 144), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2 with { AllowHeldDashGroundJumps = false });
        player.Direction = Direction.RIGHT;
        if (state != PlayerState.STAND)
            player.Walk(Direction.RIGHT, state == PlayerState.PRE_WALK);
        player.Origin = (FixedSingle.FromSubpixels(354133) - 1248, FixedSingle.FromSubpixels(241576) - 816);
        player.PushKeys(held);
        player.PushKeys(held);
        Assert.False(player.Landed);
        return player;
    }

    [Fact]
    public void X2FreshDashJumpOnTheLastWalkingStepPreparesBeforeMoving()
    {
        var player = X2AtPlatformEdge(PlayerState.WALK, Keys.RIGHT);
        var animation = new PlayerAnimationController();
        const Keys input = Keys.RIGHT | Keys.DASH | Keys.JUMP;
        var origin = player.Origin;
        animation.BeforePlayerUpdate(player);
        player.Tick(input);
        animation.AfterPlayerMotion(player);

        // Gator Capsule states 1985 and 1986, including the first dash cell.
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-1363)), player.Velocity);
        Assert.Equal(new X2PlayerAnimationState(2, 0, 54, 0xA614), animation.OriginalState);

        animation.BeforePlayerUpdate(player);
        player.Tick(input);
        animation.AfterPlayerMotion(player);
        Assert.Equal(origin + new Vector(FixedSingle.FromSubpixels(885), FixedSingle.FromSubpixels(-1299)), player.Origin);
        Assert.Equal(new X2PlayerAnimationState(3, 0, 23, 0xA517), animation.OriginalState);
    }

    [Theory]
    [InlineData(PlayerState.WALK, Keys.RIGHT, Keys.JUMP, PlayerState.JUMP, 376)]
    [InlineData(PlayerState.WALK, Keys.RIGHT | Keys.DASH, Keys.JUMP, PlayerState.JUMP, 376)]
    [InlineData(PlayerState.WALK, Keys.RIGHT | Keys.JUMP, Keys.NONE, PlayerState.FALL, 0)]
    [InlineData(PlayerState.PRE_WALK, Keys.RIGHT, Keys.JUMP, PlayerState.JUMP, 0)]
    [InlineData(PlayerState.STAND, Keys.NONE, Keys.JUMP, PlayerState.FALL, 0)]
    [InlineData(PlayerState.STAND, Keys.NONE, Keys.DASH | Keys.JUMP, PlayerState.JUMP, 0)]
    public void X2SupportLossUsesTheOutgoingGroundControllersJumpPriority(
        PlayerState state, Keys held, Keys pressed, PlayerState expected, int immediateSpeed)
    {
        var player = X2AtPlatformEdge(state, held);
        var origin = player.Origin;
        player.Tick(held | pressed);
        Assert.Equal(expected, player.State);
        Assert.Equal(origin.X + FixedSingle.FromSubpixels(immediateSpeed), player.Origin.X);
        Assert.Equal(origin.Y + FixedSingle.FromSubpixels(immediateSpeed == 0 ? 0 : -1299), player.Origin.Y);
        if (expected == PlayerState.JUMP && immediateSpeed == 0)
            Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
    }
}
