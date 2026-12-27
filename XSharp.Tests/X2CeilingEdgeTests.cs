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
    private static Vector X2CeilingPoint(int x, int y) =>
        new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2KickChecksTheLastHeadPixelAfterMovingAcrossTheLedge(bool contact)
    {
        // Gator Capsule 5937..5949 and 7124..7134 translated by (-1168, -592).
        // At age ten the head reaches Y=219 in both passes. Only the first
        // reaches X=240 at the right endpoint. The other stops at X=239.
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        engine.World.ForegroundLayout.AddMap((240, 208), CollisionData.SOLID);
        player.Origin = contact ? X2CeilingPoint(56607, 65691) : X2CeilingPoint(56243, 65548);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Velocity = ArmorAirDashTests.Velocity(-885, contact ? -640 : -576);
        const Keys buttons = Keys.JUMP | Keys.DASH;
        for (int age = 1; age <= 9; age++)
            player.Tick(buttons | (age <= 5 ? Keys.LEFT : Keys.NONE));
        Assert.Equal(9, player.WallJumpAge);
        Assert.Equal(contact ? X2CeilingPoint(59262, 61986) : X2CeilingPoint(58898, 61843), player.Origin);
        Assert.False(player.BlockedUp);

        player.Tick(buttons | Keys.RIGHT);
        Assert.Equal(10, player.WallJumpAge);
        Assert.Equal(contact ? X2CeilingPoint(60147, 60879) : X2CeilingPoint(59783, 60736), player.RequestedPhysicsOrigin);
        Assert.Equal(contact, player.BlockedUp);
        var speed = ArmorAirDashTests.Velocity(885, 1107);
        Assert.Equal(speed, player.Velocity);
        if (!contact)
        {
            Assert.Equal(player.RequestedPhysicsOrigin, player.Origin);
            return;
        }

        // $08:D0DE pushes out five whole pixels. The next $08:9B26
        // consumes the ceiling bit before the kick timer or steering.
        var impact = X2CeilingPoint(60147, 62159);
        Assert.Equal(impact, player.Origin);
        var pose = player.AirPresentation;
        Assert.True(pose is { Image: 43, Ticks: 251 });
        player.Tick(buttons | Keys.RIGHT);
        Assert.True(player.Falling);
        Assert.False(player.WallJumping);
        Assert.Equal(impact, player.Origin);
        Assert.Equal(speed, player.Velocity);
        Assert.Equal(pose, player.AirPresentation);

        player.Tick(buttons | Keys.RIGHT);
        Assert.Equal(X2CeilingPoint(61032, 62223), player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(885, -64), player.Velocity);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
    }

    [Fact]
    public void X2RightmostCeilingContactStillAppliesSpikeDamage()
    {
        var player = PrepareSpikeContact(PlayerPhysicsProfile.MegaManX2, Direction.UP);
        player.Origin -= (14, 0); // The spike starts at 128. Only 122 + 6 touches it.
        player.Tick(Keys.NONE);
        Assert.Equal(112, player.CollisionBox.Top.Floor());
        Assert.True(player.TouchingNonLethalSpikeUp);
        Assert.Equal((FixedSingle)14, player.Health);
    }

    [Theory]
    [InlineData("x2", 1)]
    [InlineData("x1-strict", 0)]
    [InlineData("x3", 0)]
    [InlineData("legacy", 0)]
    public void X2CeilingExtensionIsLimitedToTheWorldProbe(string profile, int extra)
    {
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        Assert.Equal(player.CollisionBox.Width, player.WorldCollider.UpCollider.Width);
        player.Velocity = (0, -1);
        Assert.Equal(player.CollisionBox.Width + extra, player.WorldCollider.UpCollider.Width);
        Assert.Equal(player.Hitbox.Width, player.SpriteCollider.UpCollider.Width);
        player.Velocity = (0, 1);
        Assert.Equal(player.CollisionBox.Width, player.WorldCollider.UpCollider.Width);
    }
}
