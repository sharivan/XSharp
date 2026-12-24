using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX2StoredArmDash(PlayerState pose, Direction direction)
    {
        var player = PrepareEquippedX3Arms("x2");
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        player.ClearFloorContact();
        player.Origin = (128, 320);
        player.Dash(direction, pose == PlayerState.PRE_DASH ? 1 : 6);
        player.SetFiringPose(pose, direction, 0);
        player.Velocity = (FixedSingle.FromSubpixels(direction == Direction.LEFT ? -885 : 885), 0);
        player.RestoreNativeBusterCharge(new(200, 0, 1, 2, 4, 0, 2));
        Assert.Equal(pose, player.State);
        Assert.False(player.Landed);
        return player;
    }

    [Theory]
    [InlineData(PlayerState.PRE_DASH, Direction.LEFT, false)]
    [InlineData(PlayerState.PRE_DASH, Direction.LEFT, true)]
    [InlineData(PlayerState.PRE_DASH, Direction.RIGHT, false)]
    [InlineData(PlayerState.PRE_DASH, Direction.RIGHT, true)]
    [InlineData(PlayerState.DASH, Direction.LEFT, false)]
    [InlineData(PlayerState.DASH, Direction.LEFT, true)]
    [InlineData(PlayerState.DASH, Direction.RIGHT, false)]
    [InlineData(PlayerState.DASH, Direction.RIGHT, true)]
    [InlineData(PlayerState.POST_DASH, Direction.LEFT, false)]
    [InlineData(PlayerState.POST_DASH, Direction.LEFT, true)]
    [InlineData(PlayerState.POST_DASH, Direction.RIGHT, false)]
    [InlineData(PlayerState.POST_DASH, Direction.RIGHT, true)]
    public void X2StoredArmDashPressUsesTheIncomingPoseBeforeSupportLoss(PlayerState pose, Direction direction, bool neon)
    {
        var player = PrepareX2StoredArmDash(pose, direction);
        Execute(ConsoleForTest(), "sv_x2_neon_jump " + (neon ? "1" : "0"));
        var horizontal = direction == Direction.LEFT ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(horizontal);
        var origin = player.Origin;
        var incomingX = player.Velocity.X;
        var input = horizontal | Keys.SHOT | Keys.JUMP;

        // X2 $08:BDDF checks fresh Shot and stock before $08:BD9A classifies the dash.
        // The second ground shot at $08:A85C tests Jump before the saved support bit.
        player.Tick(input);
        var firing = player.NativeArmFiringState;
        Assert.True(firing.Active);
        Assert.True(firing.Second);
        Assert.True(firing.Air);
        Assert.NotEqual(0, firing.PendingSelector);
        Assert.Equal(FixedSingle.FromSubpixels(376), player.AirSpeed);
        var launch = new Vector(incomingX, FixedSingle.FromSubpixels(neon ? -1363 : 0));
        Assert.Equal(launch, player.Velocity);
        Assert.Equal(origin, player.Origin);

        // The stored shot enters $50/02 without motion before its first air step.
        player.Tick(input);
        Assert.Equal(launch, player.Velocity);
        Assert.Equal(origin, player.Origin);
        player.Tick(input);
        var step = new Vector(FixedSingle.FromSubpixels(direction == Direction.LEFT ? -376 : 376),
            FixedSingle.FromSubpixels(neon ? -1299 : 64));
        Assert.Equal(step, player.Velocity);
        Assert.Equal(origin + step, player.Origin);
    }

    [Theory]
    [InlineData(PlayerState.PRE_DASH)]
    [InlineData(PlayerState.DASH)]
    [InlineData(PlayerState.POST_DASH)]
    public void X2StoredArmDashHeldShotKeepsTheSecondStockWithoutANewEdge(PlayerState pose)
    {
        var player = PrepareX2StoredArmDash(pose, Direction.RIGHT);
        player.PushKeys(Keys.RIGHT | Keys.SHOT);
        player.Tick(Keys.RIGHT | Keys.SHOT | Keys.JUMP);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(2, player.NativeBusterChargeState.SecondStored);
        Assert.Equal(2, player.NativeBusterChargeState.Phase);
    }
}
