using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX3HorizontalDashClock()
    {
        PrepareX2Boots("x3");
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        engine.PlayerBuster = BusterProfile.X3;
        var player = CapturePlayer();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        player.Origin = (128, 160);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.RIGHT;
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        return player;
    }

    [Theory]
    [InlineData(11, false)] // Catfish heart tank 82..94. Button release.
    [InlineData(16, true)]  // Neons 190..207. Timer underflow.
    public void X3AirDashPoseClockHoldsTheOutgoingCellThroughBothRequests(int moving, bool firing)
    {
        var player = PrepareX3HorizontalDashClock();
        if (firing)
            SetX3FiringTimer(player, 16);
        const Keys dash = Keys.RIGHT | Keys.DASH;
        int start = firing ? 57 : 54;
        for (int elapsed = 1; elapsed <= moving; elapsed++)
        {
            player.Tick(dash);
            Assert.True(player.AirDashing);
            var pose = player.HorizontalDashPresentation;
            int offset = elapsed == 1 ? 0 : elapsed <= 3 ? 1 : 2;
            Assert.Equal((byte)(start + offset), pose?.Image);
            Assert.Equal((byte)(elapsed >= 4 && elapsed % 2 == 0 ? 2 : 1), pose?.Ticks);
        }

        var outgoing = player.HorizontalDashPresentation;
        player.Tick(moving == 16 ? dash : Keys.RIGHT);
        Assert.True(player.RecoveringAirDash);
        Assert.Equal(outgoing, player.HorizontalDashPresentation);
        player.Tick(Keys.RIGHT);
        Assert.False(player.RecoveringAirDash);
        Assert.True(player.Falling);
        Assert.Equal((byte)start, player.HorizontalDashPresentation?.Image);
        Assert.Equal((byte)2, player.HorizontalDashPresentation?.Ticks);
        player.Tick(Keys.RIGHT);
        Assert.Null(player.HorizontalDashPresentation);
    }

    [Fact]
    public void X3AirDashPoseClockCompletesRecoveryBeforeFallConsumesTheNextImage()
    {
        var player = PrepareX3HorizontalDashClock();
        for (int elapsed = 1; elapsed <= 6; elapsed++)
            player.Tick(Keys.DASH);
        player.Tick(Keys.NONE);
        Assert.True(player.RecoveringAirDash);
        Assert.Equal((byte)2, player.HorizontalDashPresentation?.Ticks);
        byte[] expected = [1, 6, 5, 4, 3, 2, 1, 1];
        for (int i = 0; i < expected.Length; i++)
        {
            player.Tick(Keys.NONE);
            Assert.Equal(i < 7, player.RecoveringAirDash);
            Assert.Equal((byte)54, player.HorizontalDashPresentation?.Image);
            Assert.Equal(expected[i], player.HorizontalDashPresentation?.Ticks);
        }
        player.Tick(Keys.NONE);
        Assert.Null(player.HorizontalDashPresentation);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3AirDashPoseClockRestartsRecoveryOnAcceptedFireOrFiringExpiry(bool expire)
    {
        var player = PrepareX3HorizontalDashClock();
        if (expire)
            SetX3FiringTimer(player, 5);
        else
        {
            engine.PlayerBuster = BusterProfile.X2;
            ObserveWeaponRequestsWithoutAllocatingEntities(_ => { });
        }
        for (int elapsed = 1; elapsed <= 3; elapsed++)
            player.Tick(Keys.DASH);
        player.Tick(Keys.NONE); // $56/00 holds the running dash row.
        player.Tick(Keys.NONE);
        player.Tick(Keys.NONE);
        Assert.Equal((byte)6, player.HorizontalDashPresentation?.Ticks);

        // $04:A4C2 rebinds the firing row before the ordinary tick.
        // $04:A61F rebinds the idle row and returns without a tick.
        player.Tick(expire ? Keys.NONE : Keys.SHOT);
        Assert.Equal(!expire, player.Shooting);
        Assert.Equal(expire ? (byte)54 : (byte)57, player.HorizontalDashPresentation?.Image);
        Assert.Equal(expire ? (byte)2 : (byte)1, player.HorizontalDashPresentation?.Ticks);
        player.Tick(Keys.NONE);
        Assert.Equal(expire ? (byte)1 : (byte)6, player.HorizontalDashPresentation?.Ticks);
    }
}
