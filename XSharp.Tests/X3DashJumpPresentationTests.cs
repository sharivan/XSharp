using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X3DashJumpKeepsTheFreshDashImageUntilLaunch(bool left, bool walking)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.PlayerBuster = BusterProfile.X3;
        var profile = PlayerPhysicsProfile.MegaManX3 with { AllowHeldDashGroundJumps = false };
        var player = StandingPlayer(profile, Keys.NONE);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        if (walking) player.Walk(player.Direction);
        player.ConfirmFloorContact();
        var origin = player.Origin;
        Keys side = left ? Keys.LEFT : Keys.RIGHT;

        // X3 US $04:8A46 selects $3F:D03E before $A74A requests $06/00.
        // The prepared impulse keeps the full first cell until $06 dispatches.
        var input = Keys.DASH | Keys.JUMP;
        player.Tick(walking ? input | side : input);
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(0, 1363), player.Velocity);
        var dash = player.HorizontalDashPresentation;
        Assert.Equal((byte)54, dash?.Image);
        Assert.Equal((byte)2, dash?.Ticks);
        Assert.Equal("PreDashing", dash?.Sequence);
        Assert.Null(player.AirPresentation);

        // The first moving update has already spent one tick of $3F:CF03.
        player.Tick(input | side);
        Assert.Null(player.HorizontalDashPresentation);
        var air = Assert.IsType<Player.X1AirPose>(player.AirPresentation);
        Assert.Equal((byte)23, air.Image);
        Assert.Equal((byte)3, air.Ticks);
        Assert.Equal(ArmorAirDashTests.Velocity(left ? -885 : 885, 1299), player.Velocity);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3DashJumpRequiresANewDashEdge(bool held)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var dash = held ? Keys.DASH : Keys.NONE;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, dash);
        player.ConfirmFloorContact();
        player.Tick(dash | Keys.JUMP);
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.Null(player.HorizontalDashPresentation);
    }
}
