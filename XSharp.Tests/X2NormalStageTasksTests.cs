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
    public void LiveStageTasksAdvanceThroughTheFirstDashShotFromOneInitialImport()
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
        for (int i = 0; i < 553; i++)
        {
            ushort pad = (ushort) (i < 65 ? 0 : i < 73 ? 0x100 : i < 79 ? 0x180 :
                i < 88 ? 0x8180 : i == 88 ? 0x180 : i < 106 ? 0x100 :
                i < 114 ? 0x180 : i == 114 ? 0x8180 : i < 121 ? 0x8100 :
                i < 124 ? 0x100 : i < 131 ? 0x8100 : i < 140 ? 0x8000 :
                i < 145 ? 0x8200 : i < 150 ? 0x8000 : i < 152 ? 0 : i < 161 ? 0x8080 :
                i < 261 ? X2LadderDispatchWorkTests.LadderPad(i - 160) : i < 289 ? 0x280 :
                i < 292 ? 0x80 : i == 292 ? 0 : i < 315 ? 0x100 : i < 324 ? 0x180 :
                i < 329 ? 0x8180 : i < 331 ? 0x180 : i < 348 ? 0x100 : i < 353 ? 0x180 :
                i < 358 ? 0x8180 : i < 361 ? 0x8100 : i < 365 ? 0x100 : i < 370 ? 0x8100 :
                i < 380 ? 0x8000 : i < 385 ? 0x8200 : i < 389 ? 0x8000 : i < 391 ? 0 :
                i == 391 ? 0x8000 : i < 400 ? 0x8080 : i < 422 ? 0x8280 : i < 433 ? 0x8200 :
                i < 435 ? 0x200 : i < 448 ? 0x280 : i < 458 ? 0x8280 : i < 460 ? 0x200 :
                i < 464 ? 0x8200 : i < 471 ? 0x8000 : i < 479 ? 0x8100 :
                i < 487 ? 0x8000 : i < 489 ? 0 : i < 493 ? 0x8000 : i < 505 ? 0x8100 :
                i < 507 ? 0x100 : i < 513 ? 0x180 : i < 529 ? 0x8180 : i < 531 ? 0x8100 :
                i < 533 ? 0x100 : i < 534 ? 0x180 : i < 549 ? 0x8180 : 0xC180);
            if (i is 40 or 75 or 81 or 102 or 105 or 118 or 125 or 127 or 133 or 141 or 153 or 157 or 159 or 160
                or 162 or 169 or 170 or 171 or 186 or 195 or 209 or 231 or 233 or 243 or 255 or 263 or 274 or 287 or 293 or 294
                or 301 or 302 or 325 or 341 or 363 or 374 or 384 or 393 or 398 or 399 or 400 or 401 or 405 or 413 or 427 or 429 or 436
                or 446 or 447 or 449 or 450 or 451 or 454 or 460 or 462 or 466 or 471 or 472 or 473 or 478 or 479
                or 482 or 483 or 484 or 485 or 486 or 487 or 490 or 494 or 497 or 500 or 501 or 503 or 506 or 507 or 514
                or 515 or 522 or 531 or 534 or 535 or 540 or 548 or 549 or 550 or 551 or 552)
                tasks = Restore(tasks);
            int previousTriggers = tasks.Triggers.Length;
            var result = tasks.Advance(image, pad, tile, previousResident: true, commandResident: true);
            Assert.NotNull(result);
            Assert.False(result.Value.Display.Discarded);
            Assert.Equal(previousTriggers, result.Value.Display.Triggers.Count);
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
            Assert.Equal(memory[p + 0x11], game.Player.Flags11);
            Assert.Equal(memory[p + 0x13], game.Player.Animation.Remaining);
            Assert.Equal(memory[p + 0x17], game.Player.Animation.FrameFlags);
            Assert.Equal(unchecked((short) Word(p + 0x5C)), game.Player.Motion.AirSpeed);
            Assert.Equal(memory[p + 0x64], game.Player.Ladder.Skip64);
            Assert.Equal(memory[p + 0x86], game.Player.Ladder.Offset86);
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
            Assert.Equal(BinaryPrimitives.ReadUInt32LittleEndian(memory.AsSpan(0x1FB6)), tasks.SubTanks);
            Assert.Equal(memory[0x1518] == 0 ? 0 : 1, tasks.Pickups.Length);
            if (tasks.Pickups.Length != 0)
            {
                var item = tasks.Pickups[0];
                Assert.Equal(Word(0x1518 + 20), item.ScriptAddress);
                Assert.Equal(memory[0x1518 + 19], item.Remaining);
                Assert.Equal(memory[0x1518 + 23], item.FrameFlags);
                Assert.Equal(memory[0x1518 + 2] == 6 ? memory[0x1518 + 0x26] : 0, item.CollectionDelay);
            }
            if (i is 446 or 450)
                Assert.Equal((byte) 0x16, Assert.Single(result.Value.PickupCommands));
            else
                Assert.Empty(result.Value.PickupCommands);
            Assert.Equal(i < 170 ? 170 - i : 770 - i, tasks.Weather.Timer);
            Assert.Equal(memory[p + 0x35], game.Player.Shot.Active35);
            Assert.Equal(memory[0x10D8] != 0, tasks.Buster != null);
            if (tasks.Buster is X2DashBusterTask buster)
            {
                Assert.Equal(memory[p + 0x50], game.Player.Shot.Timer50);
                Assert.Equal(memory[p + 0x57], game.Player.Shot.Charge57);
                Assert.Equal(memory[p + 0x58], game.Player.Shot.ChargeMode58);
                Assert.Equal(memory[p + 0x63], game.Player.Shot.Active35);
                const int a = 0x10D8;
                var state = buster.State;
                Assert.Equal(memory[a + 1], state.Routine);
                Assert.Equal(memory[a + 10], state.Id);
                Assert.Equal(memory[a + 0x3C], state.PoseIndex);
                Assert.Equal(memory[a + 4] | Word(a + 5) << 8, buster.XRaw);
                Assert.Equal(memory[a + 7] | Word(a + 8) << 8, buster.YRaw);
                Assert.Equal(memory[a + 17], buster.Flags11);
                Assert.Equal(memory[a + 19], state.AnimationRemaining);
                Assert.Equal(Word(a + 20), state.AnimationScript);
                Assert.Equal(memory[a + 15], state.AnimationFlags);
                Assert.Equal(memory[a + 23] & 127, state.AnimationFrame);
                Assert.Equal(memory[a + 0x30] == 0, state.CanDamage);
            }
            int scrivers = 0;
            for (int slot = 0; slot < 15; slot++)
            {
                int a = 0x0D18 + slot * 64;
                if (memory[a] == 0 || memory[a + 10] != 9) continue;
                var actor = tasks.Scrivers[scrivers++];
                Assert.Equal(slot, actor.Slot);
                Assert.Equal(Word(a + 12), actor.PlacementAddress);
                Assert.Equal(Word(a + 5), actor.X);
                Assert.Equal(Word(a + 8), actor.Y);
                Assert.Equal(memory[a + 1], actor.Mode);
                Assert.Equal(memory[a + 2], actor.Substate);
                if (actor.Mode == 0) continue; // The new actor has not initialized its other fields.
                Assert.Equal(memory[a + 7] | Word(a + 8) << 8, actor.YRaw);
                Assert.Equal(memory[a + 0x11], actor.Flags11);
                Assert.Equal(memory[a + 0x18], actor.TilePage);
                Assert.Equal(unchecked((short) Word(a + 26)), actor.VelocityX);
                Assert.Equal(unchecked((short) Word(a + 28)), actor.VelocityY);
                Assert.Equal(memory[a + 0x2B], actor.Contacts);
                Assert.Equal(memory[a + 0x2F], actor.FloorState);
                Assert.Equal(memory[a + 0x33], actor.FacingClock);
                Assert.Equal(memory[a + 0x34], actor.CanFace);
                Assert.Equal(memory[a + 0x36], actor.IdleTimer);
                Assert.Equal(memory[a + 14] != 0, actor.Visible);
                Assert.Equal(Word(a + 20), actor.Animation.ScriptAddress);
                Assert.Equal(memory[a + 19], actor.Animation.Remaining);
                Assert.Equal(memory[a + 15], actor.Animation.Flags);
                Assert.Equal(memory[a + 23], actor.Animation.FrameFlags);
            }
            Assert.Equal(scrivers, tasks.Scrivers.Length);
            int triggerCount = 0;
            for (int slot = 0; slot < 16; slot++)
            {
                int a = 0x1D18 + 16 * slot;
                if (memory[a] == 0) continue;
                var trigger = tasks.Triggers[triggerCount++];
                Assert.Equal(slot, trigger.Slot);
                Assert.Equal(memory[a + 1], trigger.Routine);
                Assert.Equal(memory[a + 10], trigger.Id);
                Assert.Equal(memory[a + 11], trigger.Packed);
                Assert.Equal(Word(a + 12), trigger.PlacementAddress);
                Assert.Equal(Word(a + 12) != 0, trigger.Linked);
                if (trigger.Id == 0 && trigger.Routine != 0) continue; // Camera locks reuse +5 and +8 as scratch.
                Assert.Equal(memory[a + 2], trigger.Side);
                Assert.Equal(Word(a + 5), trigger.X);
                Assert.Equal(Word(a + 8), trigger.Y);
            }
            Assert.Equal(triggerCount, tasks.Triggers.Length);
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
        // The next visit moves the Scriver into the projectile hitbox.
        Assert.Throws<NotSupportedException>(() => tasks.Advance(image, 0xC180, tile, true, true));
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
