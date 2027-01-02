using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2IdleBlockedStepRetainsWalkingMagnitudeOnBothSides(bool left)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        int wall = left ? 48 : 80;
        for (int y = 272; y < 320; y += 16)
            engine.World.ForegroundLayout.AddMap((wall, y), CollisionData.SOLID);
        player.Origin = (left ? 70 : 73, 303);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.Tick(left ? Keys.LEFT : Keys.RIGHT);
        Assert.True(left ? player.BlockedLeft : player.BlockedRight);
        Assert.True(player.Standing);
        Assert.Equal(0, player.Velocity.X.RawValue);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
        Assert.Equal(0x178, player.MagneticResistance);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void X2IdleTurnAwayFromWallConsumesBlockedDashBeforeWalking(bool left, bool dash)
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        for (int y = 272; y < 320; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 48 : 80, y), CollisionData.SOLID);
        player.Origin = (left ? 70 : 73, 303);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.Tick(left ? Keys.LEFT : Keys.RIGHT);
        Assert.True(left ? player.BlockedLeft : player.BlockedRight);
        var start = player.Origin.X;
        var away = (left ? Keys.RIGHT : Keys.LEFT) | (dash ? Keys.DASH : Keys.NONE);
        foreach (int distance in new[] { 0, 0, 256, 512, 768, 1024, 1024, 1400 })
        {
            player.Tick(away, true);
            Assert.Equal(left ? Direction.RIGHT : Direction.LEFT, player.Direction);
            Assert.False(player.Dashing || player.PostDashing);
            Assert.Equal((left ? distance : -distance) * 256, (player.Origin.X - start).RawValue);
        }
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(false, 3)]
    [InlineData(true, 3)]
    public void X2IdleTurnIntoWallProbesOldFacingThenConsumesContact(bool left, int resume)
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        for (int y = 272; y < 320; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 48 : 80, y), CollisionData.SOLID);
        int x = left ? 70 : 73;
        player.Origin = (x, 303);
        player.Direction = left ? Direction.RIGHT : Direction.LEFT;
        typeof(Player).GetProperty(nameof(Player.WalkingResumeUpdatesRemaining))!.SetValue(player, resume);
        int speed = (left ? -1 : 1) * (resume == 0 ? 256 : 376);
        for (int tick = 0; tick < 4; tick++)
        {
            player.Tick(left ? Keys.LEFT : Keys.RIGHT, true);
            Assert.Equal(tick < 2 ? resume == 0 ? PlayerState.PRE_WALK : PlayerState.WALK : PlayerState.STAND,
                player.State);
            Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, player.Direction);
            Assert.Equal(tick is 1 or 2 ? speed : 0, player.Velocity.X.RawValue >> 8);
            Assert.Equal(x * 256 + (tick == 0 ? 0 : speed & 255), player.Origin.X.RawValue >> 8);
            Assert.Equal(303, player.Origin.Y.Floor());
        }
    }

    [Fact]
    public void X2IdleRestoresTheWalkingMagnitudeAfterTheLastCapsulePose()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        var scene = PrepareX2CapsuleWalkout(player, 6);
        scene.RequestCelebration();
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Tick(Keys.NONE);
        Assert.True(scene.ControlsPlayer(player));
        Assert.True(player.Standing);
        Assert.Equal(0x375, player.MagneticResistance);
        scene.BeginWalkout();
        Assert.Equal(0x375, player.MagneticResistance);
        player.Tick(Keys.NONE);
        Assert.False(scene.ControlsPlayer(player));
        Assert.True(player.Standing);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
        Assert.Equal(0x178, player.MagneticResistance);
    }
}
