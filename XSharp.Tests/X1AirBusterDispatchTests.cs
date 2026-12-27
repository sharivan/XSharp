using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(13, 53, 15)]
    [InlineData(14, 40, 16)]
    public void X1KickReleaseUsesTheOutgoingGunAndDoesNotSpendTheExitTick(int releaseAge, byte charge, int timer)
    {
        // Cave 1350..1351 releases before the exit. 1040..1041 releases
        // on the exit. Both use gun +$3C = $36 and select $22 with four ticks.
        using var geometry = LoadGeometry();
        var poses = new List<byte>();
        var requests = ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true, SourceGame = null };
        var initial = geometry.RootElement.GetProperty("cases")[0].GetProperty("trace")[0];
        var player = FallingPlayer(initial, PlayerPhysicsProfile.MegaManXStrict);
        for (int age = 1; age < releaseAge; age++)
            player.Tick(Keys.JUMP);
        Assert.Equal(releaseAge - 1, player.WallJumpAge);
        player.RestoreX1BusterCharge(new(charge, 4, 2, 1, 2, true));
        player.PushKeys(Keys.JUMP | Keys.SHOT);
        player.Tick(Keys.JUMP);
        Assert.Equal(PlayerWeaponKind.Charged, Assert.Single(requests));
        Assert.Equal(0x36, Assert.Single(poses));
        Assert.Equal(timer, player.X1BusterPoseTimer);
        if (releaseAge == 13)
            player.Tick(Keys.JUMP);
        Assert.Equal(14, player.WallJumpAge);
        Assert.True(player.GoingUp);
        Assert.Equal(timer, player.X1BusterPoseTimer);
        Assert.Equal(new Player.X1AirPose(0x22, 4, "ShootGoingUp", 0), player.X1AirPresentation);
        player.Tick(Keys.JUMP);
        Assert.Equal(timer - 1, player.X1BusterPoseTimer);
        Assert.Equal(new Player.X1AirPose(0x22, 3, "ShootGoingUp", 0), player.X1AirPresentation);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1FallContactFiresBeforeLandingChoosesJumpOrWalk(bool jump)
    {
        // Cave 371 and 1619 shoot on the first landing visit. +$3C
        // retains the falling selector even if walking starts immediately.
        var poses = new List<byte>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (72, 290);
        player.ClearFloorContact();
        player.Fall();
        player.Velocity = Vector.NULL_VECTOR;
        // Stop on the first contact, before the controller consumes it.
        for (int tick = 0; tick < 20 && !player.Landed; tick++)
            player.Tick(Keys.RIGHT);
        Assert.True(player.X1AirPresentation is { Image: 0x1B });
        Assert.True(player.Landed);
        player.Tick(Keys.RIGHT | Keys.SHOT | (jump ? Keys.JUMP : Keys.NONE));
        Assert.Equal(12, Assert.Single(poses));
        Assert.Equal(jump ? PlayerState.JUMP : PlayerState.WALK, player.State);
        Assert.Equal(jump ? 16 : 15, player.X1BusterPoseTimer);
        if (jump)
        {
            Assert.Equal(new Player.X1RequestPose(0x25, "ShootLanding", 0), player.X1RequestPresentation);
            Assert.Equal((byte)3, player.X1MovementRequestTicks);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1CeilingRequestHoldsTheRiseAndRespectsChargedShotOwnership(bool occupied)
    {
        // Translated $06/02 contact at cave 1278. After the capsule the
        // same transition occurs with +$7D set, which freezes the clock.
        for (int x = 208; x <= 272; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 224), CollisionData.SOLID);
        var player = PrepareNativeChargeHost();
        engine.PlayerBuster = BusterProfile.X1Strict;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManXStrict);
        player.ClearFloorContact();
        player.AscendingJump(21);
        player.Direction = Direction.LEFT;
        player.Origin = (FixedSingle.FromPixelsAndSubPixels(234, 176), FixedSingle.FromPixelsAndSubPixels(259, 54));
        player.SetAirSpeed(FixedSingle.FromSubpixels(456));
        player.Velocity = (FixedSingle.FromSubpixels(-456), FixedSingle.FromSubpixels(-545));
        var held = Keys.LEFT | Keys.JUMP | (occupied ? Keys.NONE : Keys.SHOT);
        player.PushKeys(held);
        player.PushKeys(held);
        player.shootingCharged = occupied;
        player.RestoreX1BusterCharge(occupied ? new(139, 0, 0, 0, 0, false) : new(125, 4, 3, 1, 2, true));
        player.Tick(held);
        Assert.True(player.BlockedUp);
        var impact = player.Origin;
        var speed = player.Velocity;
        var rise = new Player.X1AirPose(0x19, 3, "GoingUp", 0);
        Assert.Equal(rise, player.X1AirPresentation);
        Assert.Equal(occupied ? 139 : 124, player.X1BusterChargeState.Countdown);
        player.Tick(occupied ? Keys.LEFT : held);
        Assert.True(player.Falling);
        Assert.Equal(impact, player.Origin);
        Assert.Equal(speed, player.Velocity);
        Assert.Equal(rise, player.X1AirPresentation);
        Assert.Equal(occupied ? 139 : 123, player.X1BusterChargeState.Countdown);
        Assert.Equal(occupied ? 0 : 1, player.X1BusterChargeState.PaletteTimer);
        player.Tick(occupied ? Keys.LEFT : held);
        Assert.Equal(occupied ? 139 : 122, player.X1BusterChargeState.Countdown);
        Assert.Equal(FixedSingle.FromSubpixels(64), player.Velocity.Y);
        Assert.Equal(rise, player.X1AirPresentation);
    }
}
