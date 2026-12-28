using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static void CheckPenguinWait(Probe player, byte[] ram)
    {
        Assert.Equal(0x1E, ram[0xBAA]);
        Assert.Equal(4, ram[0xBAB]);
        Assert.True(player.Standing && player.InputLocked);
        var pose = player.X1StandPresentation!.Value;
        Assert.Equal(ram[0xBBF] & 127, pose.Image);
        Assert.Equal(ram[0xBBB], pose.Ticks);
        Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBBC)), pose.Cursor);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1PenguinWaitKeepsTheIdleCursorUntilTheSculptureHit(bool animate)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict, Keys.NONE);
        // The block took control after the contact update. Begin with
        // the state consumed by the first player wait dispatch.
        player.ForcedStateException = PlayerState.TAKING_DAMAGE;
        player.ForcedState = PlayerState.STAND;
        player.InputLocked = true;
        var origin = player.Origin;
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= 1856; i++)
            source.ReadExactly(ram);
        Assert.Equal(0, ram[0xBAB]);
        for (int i = 1857; i <= 1975; i++)
        {
            source.ReadExactly(ram);
            player.Tick(Keys.RIGHT, animate);
            Assert.Equal(origin, player.Origin);
            if (i < 1975)
                CheckPenguinWait(player, ram);
        }

        // The actor requests $0E after the final wait visit. Capture the
        // outgoing cell before selecting the sound-free fixture recoil.
        typeof(Player).GetMethod("CaptureX1RecoilEntry", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(player, null);
        player.StartRecoil();
        Assert.Equal(0x0E, ram[0xBAA]);
        Assert.Equal(0, ram[0xBAB]);
        Assert.True(player.TakingDamage);
        Assert.Equal(new Player.X1AirPose(ram[0xBBF], ram[0xBBB], "Stand", 0), player.X1RecoilPresentation);
        source.ReadExactly(ram);
        player.Tick(Keys.NONE, animate);
        Assert.Equal(new Player.X1AirPose(ram[0xBBF], ram[0xBBB], "TakingDamage", 0), player.X1RecoilPresentation);
    }

    [Fact]
    public void X1PenguinWaitPreservesTheShootingLandingAndTicksOnceBeforeSaving()
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X1Strict;
        var boss = PreparePenguinDefeat(true);
        boss.LockPlayerOnDefeat = true;
        engine.PlayerBuster = BusterProfile.X1Strict;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict, Keys.NONE);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        // The preceding fall already emitted its shot. Start the ordinary
        // landing with one buster update spent, without allocating another shot.
        typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(player, true);
        typeof(Player).GetField("shotFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, 1);
        player.SetFiringPose(PlayerState.LAND, Direction.RIGHT, 0);
        player.Velocity = (0, 2);
        player.Tick(Keys.NONE, true);
        Assert.Equal(14, player.X1BusterPoseTimer);
        Assert.Equal(3, player.LandingUpdatesRemaining);
        var origin = player.Origin;
        var speed = player.Velocity;
        var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(engine);
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i < 2172; i++)
            source.ReadExactly(ram);
        boss.Die();
        for (int i = 2172; i <= 2232; i++)
        {
            if (i != 2172)
                effects();
            source.ReadExactly(ram);
            Assert.Equal(i == 2172 ? PlayerState.LAND : PlayerState.BOSS_HOLD, player.State);
            Assert.True(player.Shooting && player.Landing);
            Assert.Equal((int)ram[0xBF6], player.X1MovementClocks?.ActionTimer);
            Assert.Equal((int)ram[0xBF8], player.X1BusterPoseTimer);
            Assert.Equal(new Player.X1LandingPose(ram[0xBBF], ram[0xBBB], "ShootLanding", 0,
                BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBBC))), player.X1LandingPresentation);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(speed, player.ControllerVelocity);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        }

        effects();
        source.ReadExactly(ram);
        player.Tick(Keys.NONE, true);
        Assert.Equal(0x1E, ram[0xBAA]);
        Assert.Equal(0, ram[0xBAB]);
        Assert.True(player.Standing);
        Assert.Equal(new Player.X1RequestPose(ram[0xBBF], "ShootLanding", 0), player.X1RequestPresentation);
        Assert.Equal(ram[0xBBB], player.X1MovementRequestTicks);
        Assert.Equal((int)ram[0xBF8], player.X1BusterPoseTimer);
        for (int i = 2234; i < 2676; i++)
        {
            source.ReadExactly(ram);
            player.Tick(Keys.LEFT, true);
            Assert.False(player.Shooting);
            Assert.Null(player.X1BusterPoseTimer);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(speed, player.ControllerVelocity);
            CheckPenguinWait(player, ram);
        }
    }
}
