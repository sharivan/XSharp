using System;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(1, 4, 10, 16, 12)]
    [InlineData(2, 5, 0, 16, 12)]
    [InlineData(1, 1, 10, 9, 5)]
    [InlineData(4, 4, 0, 0, 8)]
    [InlineData(6, 6, 0, 0, 10)]
    [InlineData(0, 0, 0, 0, 0)]
    public void X2WallKickSamplesTheBufferedDashAtTheImpulse(
        int first, int last, int atRequest, int atEntry, int atImpulse)
    {
        // Mirrored Gator Capsule 5117..5123 and 6311..6317, then
        // isolated pulses. $08:BBB6 writes ten. $9AB3 can replace it
        // with sixteen on the next visit. Neither changes +$5C yet.
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        player.Slide(Direction.LEFT);
        player.SetAirSpeed(player.Physics.DashSpeed);
        var origin = player.Origin;
        for (int age = 1; age <= 6; age++)
        {
            var keys = Keys.LEFT | (age <= 3 ? Keys.JUMP : Keys.NONE);
            if (age >= first && age <= last)
                keys |= Keys.DASH;
            player.Tick(keys);
            Assert.Equal(age, player.WallJumpAge);
            Assert.Equal(origin, player.Origin);
            if (age < 6)
                Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
            if (age == 1)
                Assert.Equal(atRequest, (int)player.CommandDashSnapshot.WallRemaining);
            if (age == 2)
                Assert.Equal(atEntry, (int)player.CommandDashSnapshot.WallRemaining);
        }

        int speed = atImpulse == 0 ? 376 : 885;
        Assert.Equal(atImpulse, (int)player.CommandDashSnapshot.WallRemaining);
        Assert.Equal(FixedSingle.FromSubpixels(speed), player.AirSpeed);
        Assert.Equal(ArmorAirDashTests.Velocity(speed, 1363), player.Velocity);
        player.Tick(Keys.NONE);
        Assert.Equal(origin + ArmorAirDashTests.Velocity(speed, 1299), player.Origin);
    }

    [Fact]
    public void X2WallDashButtonNeedsAWallForALatePulse()
    {
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        for (int age = 1; age <= 5; age++)
            player.Tick(Keys.LEFT | Keys.JUMP);
        // The kick is already preparing when the wall leaves probe range.
        player.Origin = (280, 250);
        Assert.Equal(Direction.NONE, player.GetWallJumpDir());
        player.Tick(Keys.DASH | Keys.JUMP);
        Assert.Equal(6, player.WallJumpAge);
        Assert.Equal(0, (int)player.CommandDashSnapshot.WallRemaining);
        Assert.Equal(ArmorAirDashTests.Velocity(376, 1363), player.Velocity);
    }

    [Fact]
    public void X2SecondKickRetainsBothTheWindowAndIncomingSpeedWithoutHoldingDash()
    {
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        player.Tick(Keys.LEFT | Keys.JUMP | Keys.DASH);
        player.Tick(Keys.LEFT | Keys.DASH);
        for (int age = 3; age <= 7; age++)
            player.Tick(Keys.LEFT);
        Assert.Equal(7, player.WallJumpAge);
        Assert.Equal(11, (int)player.CommandDashSnapshot.WallRemaining);
        Assert.Equal(Direction.LEFT, player.GetWallJumpDir());
        var origin = player.Origin;
        for (int age = 1; age <= 6; age++)
        {
            player.Tick(Keys.LEFT | Keys.JUMP);
            Assert.Equal(age, player.WallJumpAge);
            Assert.Equal(11 - age, (int)player.CommandDashSnapshot.WallRemaining);
            Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);
            Assert.Equal(origin, player.Origin);
        }
        Assert.Equal(ArmorAirDashTests.Velocity(885, 1363), player.Velocity);
    }

    [Fact]
    public void X2ButtonReservationStillAdmitsTheAirDashAndNeonRelease()
    {
        var player = PrepareCommandNeonRelease(OriginalGame.X2);
        for (int y = 208; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((240, y), CollisionData.SOLID);
        player.Origin = (230, 250);
        player.Direction = Direction.LEFT;
        Assert.Equal(Direction.RIGHT, player.GetWallJumpDir());
        player.Tick(Keys.DASH | Keys.SHOT);
        Assert.Equal(10, (int)player.CommandDashSnapshot.WallRemaining);
        Assert.False(player.CommandDashSnapshot.Started);
        Assert.True(player.AirDashing);

        var origin = player.Origin;
        player.Tick(Keys.DASH | Keys.JUMP);
        Assert.Equal(9, (int)player.CommandDashSnapshot.WallRemaining);
        Assert.True(player.NativeArmFiringState is { Active: true, Second: false, Air: true, PendingSelector: > 0 });
        Assert.Equal(origin, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
    }

    [Fact]
    public void X2HeldWallDashWindowRoundTripsInTheExistingRuntimeState()
    {
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        player.Tick(Keys.LEFT | Keys.JUMP | Keys.DASH);
        player.Tick(Keys.JUMP | Keys.DASH);
        var expected = player.CommandDashSnapshot;
        Assert.Equal(16, (int)expected.WallRemaining);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerArmorRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerArmorRuntime", flags)!;
        var json = (string)capture.Invoke(engine, null)!;
        player.RestoreCommandDash(default);
        restore.Invoke(engine, [json]);
        Assert.Equal(expected, player.CommandDashSnapshot);
        Assert.Throws<ArgumentException>(() => player.RestoreCommandDash(expected with { WallRemaining = 17 }));
        Assert.Equal(expected, player.CommandDashSnapshot);
        restore.Invoke(engine, [null]);
        Assert.Equal(default, player.CommandDashSnapshot);
    }

    [Fact]
    public void X3WallDashWindowStillRejectsMoreThanTen()
    {
        var player = PrepareRepeatedKick(PlayerProfile.X3, PlayerPhysicsProfile.MegaManX3);
        var invalid = player.CommandDashSnapshot with { WallRemaining = 11 };
        Assert.Throws<ArgumentException>(() => player.RestoreCommandDash(invalid));
    }
}
