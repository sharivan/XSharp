using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static byte[] IdleX2MovieAnimation()
    {
        var ram = new byte[8192];
        const int x = 0x9D8;
        ram[x + 1] = ram[x + 3] = 2;
        ram[x + 0x10] = ram[x + 0x50] = 255;
        ram[x + 0x13] = 4;
        ram[x + 0x14] = 0xD1;
        ram[x + 0x15] = 0xA4;
        ram[x + 0x31] = 9;
        ram[x + 0x32] = 0x96;
        ram[x + 0x6F] = 73;
        return ram;
    }

    [Fact]
    public void X2MovieAnimationObservesAcceptedProductionShotsOnlyDuringPlayback()
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        engine.TrySelectWeapon(null!);
        player.SetStandState();
        PlayerWeaponController controller = engine.Entities.Create<PlayerWeaponController>();
        controller.Spawn();
        controller.NotifySpawn();
        controller.PostSpawn();
        object? Observe() => ((IMovieActorSource)controller).DescribeMovieActor(controller);
        JsonElement Animation() => JsonSerializer.SerializeToElement(Observe(),
            JsonSerializerOptions.Web).GetProperty("x2PlayerAnimation");
        Assert.Null(Observe());
        controller.StartMovieAnimationTrace(IdleX2MovieAnimation());
        controller.BeforePlayerUpdate(player);
        controller.AfterPlayerMotion(player);
        Assert.Equal(0, Animation().GetProperty("updates").GetInt32());
        Assert.Equal(4, Animation().GetProperty("timer").GetInt32());

        engine.Demo.StartInputPlayback(new DemoMovie([Keys.SHOT, Keys.NONE]));
        controller.BeforePlayerUpdate(player);
        player.ShootLemon();
        var lemon = Assert.Single(engine.Entities.OfType<BusterLemon>());
        Assert.True(lemon.Spawning);
        var origin = player.Origin;
        var velocity = player.Velocity;
        int count = engine.Entities.Count;
        controller.AfterPlayerMotion(player);
        var first = Animation();
        Assert.Equal(1, first.GetProperty("updates").GetInt32());
        Assert.Equal(0, Assert.Single(first.GetProperty("shots").EnumerateArray()).GetInt32());
        Assert.Equal(49, first.GetProperty("frameFlags").GetInt32() & 127);
        Assert.Equal(4, first.GetProperty("timer").GetInt32());
        Assert.NotEmpty(first.GetProperty("transfers").EnumerateArray());
        Assert.Equal(first.GetRawText(), Animation().GetRawText());
        Assert.Equal(count, engine.Entities.Count);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.True(lemon.Spawning);

        CompleteX2LaunchMotion(player, lemon);
        controller.BeforePlayerUpdate(player);
        controller.AfterPlayerMotion(player);
        var second = Animation();
        Assert.Equal(2, second.GetProperty("updates").GetInt32());
        Assert.Empty(second.GetProperty("shots").EnumerateArray());
        Assert.Equal(3, second.GetProperty("timer").GetInt32());
        Assert.Empty(second.GetProperty("transfers").EnumerateArray());
        controller.StopMovieAnimationTrace();
        Assert.Null(Observe());
        engine.Demo.StopPlayback();
    }

    [Fact]
    public void X2MovieAnimationLeavesTheDeadOwnerAndWaitsForNewMotionWithoutReusingRam()
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        player.SetStandState();
        PlayerWeaponController first = engine.Entities.Create<PlayerWeaponController>();
        PlayerWeaponController second = engine.Entities.Create<PlayerWeaponController>();
        object? Snapshot(PlayerWeaponController owner) => ((IMovieActorSource)owner).DescribeMovieActor(owner);
        JsonElement Animation() => JsonSerializer.SerializeToElement(Snapshot(second),
            JsonSerializerOptions.Web).GetProperty("x2PlayerAnimation");
        first.StartMovieAnimationTrace(IdleX2MovieAnimation());
        engine.Demo.StartInputPlayback(new DemoMovie([Keys.NONE, Keys.NONE]));
        first.BeforePlayerUpdate(player);
        first.AfterPlayerMotion(player);
        Assert.Throws<InvalidOperationException>(() => first.TransferMovieAnimationTrace(second, false, true));
        Assert.Throws<InvalidOperationException>(() => first.TransferMovieAnimationTrace(second, true, false));
        Assert.Throws<InvalidOperationException>(() => first.TransferMovieAnimationTrace(first, true, true));
        Assert.Null(Snapshot(second));
        first.TransferMovieAnimationTrace(second, true, true);
        Assert.Null(Snapshot(first));
        var pending = Animation();
        Assert.Equal(1, pending.GetProperty("updates").GetInt32());
        Assert.Equal(1, pending.GetProperty("restarts").GetInt32());
        Assert.True(pending.GetProperty("awaitingSpawn").GetBoolean());
        Assert.False(pending.TryGetProperty("frameFlags", out _));
        Assert.Empty(pending.GetProperty("transfers").EnumerateArray());
        second.BeforePlayerUpdate(player);
        second.AfterPlayerMotion(player);
        var active = Animation();
        Assert.False(active.GetProperty("awaitingSpawn").GetBoolean());
        Assert.Equal(2, active.GetProperty("updates").GetInt32());
        Assert.Equal(1, active.GetProperty("restarts").GetInt32());
        var clean = new X2PlayerAnimationControl();
        clean.Step(new(PlayerState.STAND, PlayerState.STAND, 0, 0, false, true, false, 0, false));
        Assert.Equal(clean.State.Remaining, active.GetProperty("timer").GetByte());
        Assert.Equal(clean.State.FrameFlags, active.GetProperty("frameFlags").GetByte());
        second.StopMovieAnimationTrace();
        engine.Demo.StopPlayback();
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 0x22)]
    [InlineData(3, 0)]
    [InlineData(0x15, 0)]
    [InlineData(0x18, 1)]
    [InlineData(0x50, 5)]
    public void X2MovieAnimationRejectsUnsupportedStartsWithoutReplacingPlayerState(int offset, byte value)
    {
        var ram = IdleX2MovieAnimation();
        ram[0x9D8 + offset] = value;
        PlayerWeaponController controller = engine.Entities.Create<PlayerWeaponController>();
        controller.StartMovieAnimationTrace(ram);
        var snapshot = ((IMovieActorSource)controller).DescribeMovieActor(controller);
        var observation = JsonSerializer.SerializeToElement(snapshot).GetProperty("x2PlayerAnimation");
        Assert.False(observation.GetProperty("supported").GetBoolean());
        Assert.False(observation.TryGetProperty("frameFlags", out _));
    }
}
