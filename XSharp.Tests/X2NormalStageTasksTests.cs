using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2NormalStageTasksTests
{
    private static ReadOnlySpan<byte> Buttons => [0x40, 0x80, 0x20, 8, 4, 1];

    [SourceFact]
    public void LiveStageTasksAdvanceThroughTheFirstWallKickFromOneInitialImport()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (image.Length % 0x8000 == 512)
            image = image[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(image)));
        using var stream = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        Assert.Equal("3DFE1ABA99C90586329A32C0422C949CD2B7FD7D45F0442892B4042B6F0936A8",
            Convert.ToHexString(SHA256.HashData(stream)));
        stream.Position = 0;
        byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
        ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(address));
        stream.ReadExactly(memory);

        // The upper-memory idle queue is a separate part of the initial state.
        // Start at an ordinary synthetic wait phase. No intermediate state
        // or CPU phase is resupplied. This test checks state and admissions.
        var tasks = new X2NormalStageTasks(new(), memory, Buttons, new(4, 0, 0, 0, 0, 0, 13, 13, 24, 171));
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        const int p = X2SceneMemory.PlayerAddress;
        int palettes = 0;
        for (int i = 0; i < 161; i++)
        {
            ushort pad = (ushort) (i < 65 ? 0 : i < 73 ? 0x100 : i < 79 ? 0x180 :
                i < 88 ? 0x8180 : i == 88 ? 0x180 : i < 106 ? 0x100 :
                i < 114 ? 0x180 : i == 114 ? 0x8180 : i < 121 ? 0x8100 :
                i < 124 ? 0x100 : i < 131 ? 0x8100 : i < 140 ? 0x8000 :
                i < 145 ? 0x8200 : i < 150 ? 0x8000 : i < 152 ? 0 : 0x8080);
            if (i is 40 or 75 or 81 or 102 or 105 or 118 or 125 or 127 or 133 or 141 or 153 or 157 or 159 or 160)
                tasks = Restore(tasks);
            var result = tasks.Advance(image, pad, tile, previousResident: true, commandResident: true);
            Assert.NotNull(result);
            Assert.False(result.Value.Display.Discarded);
            Assert.Equal(X2NormalGameplayPhase.Waiting, tasks.Gameplay.Phase);
            stream.ReadExactly(memory);
            var game = tasks.Gameplay;
            Assert.Equal(memory[0x9CC], game.LogicCounter);
            Assert.Equal(Word(0x9D6), game.Seed);
            Assert.Equal(Word(p + 0x36), game.Held);
            Assert.Equal(Word(p + 0x3A), game.Pressed);
            Assert.Equal(memory[p + 4] | Word(p + 5) << 8, game.Player.Motion.XRaw);
            Assert.Equal(memory[p + 7] | Word(p + 8) << 8, game.Player.Motion.YRaw);
            Assert.Equal(Word(p + 20), game.Player.Animation.ScriptAddress);
            Assert.Equal(unchecked((short) Word(p + 28)), game.Player.Motion.VelocityY);
            Assert.Equal(unchecked((short) Word(p + 26)), game.Player.Motion.VelocityX);
            Assert.Equal(memory[p + 30], game.Player.Motion.GravityY);
            Assert.Equal(memory[p + 0x4E], game.Player.Timers.StepTime);
            Assert.Equal(memory[p + 0x4F], game.Player.Timers.WalkGrace);
            Assert.Equal(memory[p + 0x56], game.Player.Wall.DashWindow56);
            Assert.Equal(memory[p + 0x77], game.Player.Wall.SlideDelay77);
            Assert.Equal(memory[p + 0x81], game.Player.Wall.Probe81);
            Assert.Equal(unchecked((short) Word(p + 0x61)), game.Player.Wall.SlideVelocity61);
            Assert.Equal(memory[p + 0x2B], game.Player.Contacts2B);
            Assert.Equal(memory[p + 0x2D], game.Player.SideTile2D);
            Assert.Equal(memory[p + 0x2F], tasks.FloorState);
            Assert.Equal(memory[p + 0x2E], game.Player.Slope2E);
            Assert.Equal(memory[p + 0x55], game.Player.DashBoost55);
            Assert.Equal((memory[p + 2], memory[p + 3]), (game.Player.Mode, game.Player.Substate));
            Assert.Equal(Word(0x1E5D), game.CameraX);
            Assert.Equal(Word(0x1E60), game.CameraY);
            Assert.Equal(X2SceneMemory.DecodeCameraLimits(memory), tasks.CameraLimits);
            Assert.Equal(X2SceneMemory.DecodeRequestedCameraLimits(memory), tasks.RequestedCameraLimits);
            Assert.Equal(Word(0x1E9D), game.BackgroundX);
            Assert.Equal(Word(0x1EA0), game.BackgroundY);
            Assert.Equal(Word(0xA6), game.Tiles.QueueBytes);
            Assert.Equal(memory[0xA4] / 8, game.Loader.Queue.Transfers.Length);
            Assert.Equal(memory[0x1F38], game.Loader.Queue.UsedUnits);
            Assert.Equal(memory[0xA1] != 0, game.Loader.Queue.PalettePending);
            if (game.Loader.Queue.PalettePending) palettes++;
            var item = tasks.Pickups[0];
            Assert.Equal(Word(0x1518 + 20), item.ScriptAddress);
            Assert.Equal(memory[0x1518 + 19], item.Remaining);
            Assert.Equal(memory[0x1518 + 23], item.FrameFlags);
            Assert.Equal(170 - i, tasks.Weather.Timer);
            for (int slot = 0; slot < 40; slot++)
            {
                int a = 0x1818 + 32 * slot;
                var effect = tasks.ReadEffect(slot);
                if (memory[a] == 0 || memory[a + 10] is not (0x31 or 0x0B or 0x10))
                {
                    Assert.Null(effect);
                    continue;
                }
                Assert.NotNull(effect);
                Assert.Equal(memory[a + 10], effect.Value.Id);
                Assert.Equal(memory[a + 17], effect.Value.Flags11);
                Assert.Equal(Word(a + 5), effect.Value.X);
                Assert.Equal(memory[a + 7] | Word(a + 8) << 8, effect.Value.YRaw);
                Assert.Equal(Word(a + 20), effect.Value.Animation.AnimationScript);
                Assert.Equal(memory[a + 19], effect.Value.Animation.AnimationRemaining);
                Assert.Equal(memory[a + 14] != 0, effect.Value.Visible);
            }
        }
        Assert.True(palettes > 0);
        // Up and left request a distinct ladder transition on the next visit.
        Assert.Throws<NotSupportedException>(() => tasks.Advance(image, 0x8A80, tile, true, true));
        Assert.True(tasks.Faulted);
        Assert.Throws<InvalidOperationException>(() => tasks.Advance(image, 0, tile, true, true));
    }

    [SourceFact]
    public void AResumedWallSlotUsesItsLiveScriptAfterTheSubtypeWasCleared()
    {
        using var stream = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
        stream.ReadExactly(memory);
        const int slot = 11;
        int a = 0x1818 + slot * 32;
        memory.AsSpan(a, 32).Clear();
        memory[a] = 1;
        memory[a + 1] = 1;
        memory[a + 10] = 0x10;
        memory[a + 17] = 0x64;
        memory[a + 18] = 2;
        memory[a + 22] = 0x17;
        X2WallDustOriginalState[] poses = [new(6, 0, 0x83, 0xC69B), new(2, 0, 0x80, 0xC728)];
        foreach (var pose in poses)
        {
            memory[a + 19] = pose.AnimationRemaining;
            BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(a + 20), pose.AnimationScript);
            memory[a + 23] = pose.AnimationFrame;
            var tasks = new X2NormalStageTasks(new(), memory, Buttons, new(4, 0, 0, 0, 0, 0, 13, 13, 24, 171));
            var effect = Restore(tasks).ReadEffect(slot);
            Assert.NotNull(effect);
            Assert.Equal(pose, effect.Value.Animation);
            Assert.False(effect.Value.Visible);
        }
    }

    [Fact]
    public void InvalidInitialPoolAndModeAreRejectedBeforeRunningTheClock()
    {
        var clock = new SnesNtscCpuClock();
        Assert.Throws<ArgumentException>(() => new X2NormalStageTasks(clock, [], Buttons, default));
        Assert.Throws<NotSupportedException>(() =>
            new X2NormalStageTasks(clock, new byte[X2SceneMemory.BytesPerFrame], Buttons, default));
        Assert.Equal(0, clock.MasterCycles);
    }

    private static X2NormalStageTasks Restore(X2NormalStageTasks tasks)
    {
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(tasks);
        stream.Position = 0;
        return (X2NormalStageTasks) serializer.ReadObject();
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_GAP_SCENE to verify the initial actor sequence.";
        }
    }
}
