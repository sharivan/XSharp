using XSharp.Engine;
using XSharp.Engine.Collision;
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
