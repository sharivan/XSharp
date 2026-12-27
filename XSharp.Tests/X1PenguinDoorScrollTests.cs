using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("penguin-fight", 84, 136, 254, true)]
    [InlineData("penguin-ending", 556, 608, 726, false)]
    public void PenguinDoorScrollTicksOnlyTheOutgoingImageAfterOpening(
        string fixture, int contact, int crossing, int request, bool dash)
    {
        using var trace = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1", fixture + ".bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= contact; i++)
            trace.ReadExactly(ram);
        engine.PlayerProfile = PlayerProfile.X1Strict;
        var player = SolidPlayer("x1-strict");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        if (dash)
            player.Dash(Direction.RIGHT, player.Physics.DashDuration - 1 - ram[0xBFA]);
        else
            for (int i = 0; i < 8; i++)
                player.Tick(Keys.NONE);
        var velocity = player.ControllerVelocity;
        var origin = player.Origin;
        player.InputLocked = true;
        player.StartBossDoorCrossing();
        for (int frame = contact; frame <= request; frame++)
        {
            if (frame > contact)
            {
                trace.ReadExactly(ram);
                player.Tick(Keys.RIGHT | Keys.DASH);
            }
            // The door acts after X on the opening and closing requests.
            if (frame == crossing)
                player.EndX1DoorHold();
            if (frame == request)
                player.BeginDoorLanding();
            Assert.Equal(0, ram[0xBD7]);
            Assert.Equal(frame < crossing ? 0x18 : frame == request ? 0x1E : 0x1C, ram[0xBAA]);
            Assert.Equal(velocity, player.ControllerVelocity);
            Assert.Equal(origin, player.Origin);
            if (dash)
            {
                var pose = player.HorizontalDashPresentation;
                Assert.NotNull(pose);
                Assert.Equal((frame, ram[0xBBF], (byte?)ram[0xBBB]), (frame, pose.Value.Image, pose.Value.Ticks));
                Assert.Equal((int?)ram[0xBFA], player.X1MovementClocks?.DashTimer);
            }
            else
                Assert.Equal(new Player.X1AirPose(ram[0xBBF], ram[0xBBB], "Falling", 4), player.X1AirPresentation);
        }
        player.Tick(Keys.NONE);
        Assert.Null(player.HorizontalDashPresentation);
        Assert.False(player.Shooting);
    }

    [Theory]
    [InlineData("x1", 5)]
    [InlineData("x2", 5)]
    [InlineData("x1-strict", 0)]
    public void PenguinDoorScrollDoesNotInferDashTimeForOtherProfilesOrMissingClock(string profile, int age)
    {
        var player = SolidPlayer(profile);
        player.Dash(Direction.RIGHT, age);
        player.StartBossDoorCrossing();
        Assert.Null(player.HorizontalDashPresentation);
        player.StopBossDoorCrossing();
        Assert.Null(player.HorizontalDashPresentation);
    }
}
