using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PenguinDoorHoldSavesOneActionAndRestoresItOnTheFirstCrossingVisit(bool dash)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
        var player = SolidPlayer("x1-strict");
        if (dash)
            player.Dash(Direction.RIGHT, 30);
        var action = player.State;
        var animation = player.CurrentAnimation;
        var speed = new Vector(3, 1);
        var door = PrepareRoomCrossing(OriginalGame.X1, player, speed);
        using var source = new GZipStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/X1", dash ? "penguin-fight.bin.gz" : "penguin-ending.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i < (dash ? 84 : 556); i++)
            source.ReadExactly(ram);
        int slot = dash ? 0x1628 : 0x1688;
        for (int i = 0; i < 52; i++)
        {
            source.ReadExactly(ram);
            Assert.Equal(0xFF, ram[slot]);
            Assert.Equal(4, ram[slot + 1]);
            Assert.Equal(7, ram[slot + 10]);
            Assert.Equal(0x18, ram[0xBAA]);
            Assert.Equal(dash ? 0x14 : 8, ram[0xC12]);
            Assert.Equal("DOOR_HOLD", player.State.ToString());
            Assert.Equal(action, player.X1SavedController);
            Assert.Equal(dash, player.Dashing);
            Assert.Equal(!dash, player.Falling);
            Assert.Same(animation, player.CurrentAnimation);
            Assert.Equal(speed, player.ControllerVelocity);
            if (i != 51)
                player.Tick(Keys.SHOT);
        }
        door.OnStartPlayerCrossing();
        Assert.Equal("DOOR_HOLD", player.State.ToString());
        source.ReadExactly(ram);
        door.OnPlayerCrossing(0);
        Assert.Equal(6, ram[slot + 1]);
        Assert.Equal(0x1C, ram[0xBAA]);
        Assert.Equal(ram[0xC12], ram[0xC15]);
        Assert.Equal(action, player.State);
        Assert.Null(player.X1SavedController);
        Assert.Same(animation, player.CurrentAnimation);
        Assert.True(player.CrossingBossDoor && player.InputLocked);
    }

    [Theory]
    [InlineData("x1-strict", true)]
    [InlineData("x1", false)]
    [InlineData("x2", false)]
    public void PenguinDoorHoldCanBeCancelledBeforeScrolling(string profile, bool active)
    {
        var player = SolidPlayer(profile);
        player.StartBossDoorCrossing();
        Assert.Equal(active, player.State.ToString() == "DOOR_HOLD");
        Assert.Equal(active, player.X1SavedController.HasValue);
        player.StopBossDoorCrossing();
        Assert.True(player.Falling);
        Assert.Null(player.X1SavedController);
    }

    [Fact]
    public void PenguinBossHoldSavesTheLandingOnTheFirstRestrictedVisit()
    {
        var boss = PreparePenguinDefeat(true);
        boss.LockPlayerOnDefeat = true;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict, Keys.NONE);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        player.SetFiringPose(PlayerState.LAND, Direction.RIGHT, 0);
        player.Velocity = (0, 2);
        var speed = player.Velocity;
        var origin = player.Origin;
        var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(engine);
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= 2172; i++)
            source.ReadExactly(ram);
        boss.Die();
        Assert.Equal(0x0A, ram[0xBAA]);
        Assert.Equal(PlayerState.LAND, player.State);
        Assert.Null(player.X1SavedController);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        for (int i = 2173; i <= 2232; i++)
        {
            effects();
            source.ReadExactly(ram);
            Assert.Equal(0x18, ram[0xBAA]);
            Assert.Equal(0x0A, ram[0xC12]);
            Assert.Equal(2, ram[0x0E6B]);
            Assert.True(engine.FreezingSprites);
            Assert.Equal("BOSS_HOLD", player.State.ToString());
            Assert.Equal(PlayerState.LAND, player.X1SavedController);
            Assert.True(player.Landing);
            Assert.False(player.Shooting);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            Assert.Equal(speed, player.ControllerVelocity);
        }
        effects();
        source.ReadExactly(ram);
        Assert.Equal(0x1E, ram[0xBAA]);
        Assert.False(engine.FreezingSprites);
        Assert.True(boss.Exploding && player.InputLocked);
        Assert.True(player.Standing);
        Assert.Null(player.X1SavedController);
        Assert.Equal(speed, player.ControllerVelocity);
    }
}
