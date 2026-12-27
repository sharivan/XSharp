using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1RecoilWallRequestSpendsTheLastRecoilMotionAndReleasesOnLostContact()
    {
        // USA Rev 1, translated by (-736,-4992). Start just after the
        // damage initializer. +$2B from this move becomes the next +$5E.
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (192, 256);
        player.StartRecoil();
        const Keys held = Keys.RIGHT | Keys.JUMP;
        player.Tick(held, true);
        Assert.Equal(1, player.TakingDamageFrameCounter);
        for (int y = 224; y <= 272; y += 16)
            engine.World.ForegroundLayout.AddMap((256, y), CollisionData.SOLID);
        player.Origin = (248.8203125, 250.5703125);
        player.Velocity = (FixedSingle.FromSubpixels(138), -2);
        player.ClearFloorContact();

        player.Tick(held, true);
        Assert.True(player.TakingDamage);
        Assert.Equal(Direction.RIGHT, player.ResolvedWallContact);
        Assert.Equal(new Vector(248.359375, 248.8203125), player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(138), -1.75), player.Velocity);

        player.Tick(held, true);
        Assert.True(player.WallSliding);
        Assert.Equal(Direction.RIGHT, player.WallSlideDirection);
        Assert.Equal(Direction.NONE, player.ResolvedWallContact);
        Assert.Equal(new Vector(248.8984375, 247.3203125), player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(138), -1.5), player.Velocity);
        Assert.Equal(60, player.RemainingInvincibilityFrames);
        Assert.Equal(new Player.X1RequestPose(0x33, "TakingDamage", 2), player.X1RequestPresentation);
        Assert.Equal((byte)2, player.X1MovementRequestTicks);

        var heldPosition = player.Origin;
        player.Tick(held, true);
        Assert.True(player.Falling);
        Assert.Equal(heldPosition, player.Origin);
        Assert.Equal(new Vector(1, 2), player.Velocity);
        Assert.Equal(new Player.X1RequestPose(0x27, "WallSliding", 0), player.X1RequestPresentation);
        Assert.Equal((byte)5, player.X1MovementRequestTicks);
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(false, false, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    public void X1RecoilWallChecksTheHeldSideOnThePulseVisit(bool left, bool contactLeft, bool exit)
    {
        // $81:86CB..86EF checks both directions before the fifth-visit
        // marker. The outgoing cell and final integration still occur.
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (192, 256);
        player.StartRecoil();
        var held = left ? Keys.LEFT : Keys.RIGHT;
        for (int age = 1; age < 5; age++)
            player.Tick(held, true);
        player.ResolvedWallContact = contactLeft ? Direction.LEFT : Direction.RIGHT;
        var before = player.Origin;
        var velocity = player.Velocity + (0, player.Physics.Gravity);
        player.Tick(held, true);
        Assert.Equal(before + velocity, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(exit, player.WallSliding);
        Assert.Equal(!exit, player.TakingDamage);
        Assert.Equal(exit ? 60 : 0, player.RemainingInvincibilityFrames);
        if (exit)
        {
            Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, player.WallSlideDirection);
            Assert.Equal(new Player.X1RequestPose(0x34, "TakingDamage", 4), player.X1RequestPresentation);
            Assert.Equal((byte)1, player.X1MovementRequestTicks);
        }
    }

    [Theory]
    [InlineData("x1-strict")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void X1RecoilWallSkipsTheInitializerAndLeavesOtherControllersAlone(string profile)
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        player.Origin = (192, 256);
        player.StartRecoil();
        player.ResolvedWallContact = Direction.RIGHT;
        player.Tick(Keys.RIGHT);
        Assert.True(player.TakingDamage);
        player.ResolvedWallContact = Direction.RIGHT;
        player.Tick(Keys.RIGHT);
        Assert.Equal(profile == "x1-strict", player.WallSliding);
        Assert.Equal(profile != "x1-strict", player.TakingDamage);
    }
}
