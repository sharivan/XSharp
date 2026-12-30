using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2LockedFallTests
{
    private static byte[] Initial(bool charging, int velocity = -1280, byte controlLock = 0x80,
        byte lowHealth = 0, byte timer = 2, byte selector = 2)
    {
        byte[] memory = new byte[8192];
        var p = memory.AsSpan(0x9D8);
        p[1] = 2;
        p[2] = 0x1E;
        p[3] = 2;
        p[4] = 92;
        p[5] = 137;
        p[7] = 138;
        p[8] = 99;
        p[15] = 0x82;
        p[17] = 0x72;
        p[19] = 4;
        BinaryPrimitives.WriteUInt16LittleEndian(p[20..], 0xA530);
        p[23] = charging ? (byte) 0x1B : (byte) 0x9B;
        BinaryPrimitives.WriteInt16LittleEndian(p[28..], (short) velocity);
        p[30] = 64;
        BinaryPrimitives.WriteUInt16LittleEndian(p[0x20..], 0xA153);
        p[0x2F] = 8;
        p[0x50] = charging ? (byte) 0 : (byte) 0xFF;
        p[0x57] = charging ? (byte) 92 : (byte) 69;
        BinaryPrimitives.WriteInt16LittleEndian(p[0x5F..], -1408);
        p[0x69] = 0x40;
        p[0x6E] = controlLock;
        p[0x73] = lowHealth;
        p[0xA2] = 0x30;
        p[0xA4] = 0x1B;
        if (charging)
        {
            p[0x37] = 0x40;
            p[0x58] = 6;
            p[0x5A] = timer;
            p[0x5B] = 2;
            p[0x82] = selector;
            p[0xA5] = 1;
        }
        else
            p[0x7E] = 0x40;
        return memory;
    }

    private static X2NormalGameplayClock Import(byte[] memory) =>
        X2NormalGameplayClock.FromInitialState(new(), new(), new(), memory, [0x40, 0x80, 0x20, 8, 4, 1]);

    [Fact]
    public void InitialLockedFallKeepsTheResidentChargeAndPalette()
    {
        var clock = Import(Initial(true));
        Assert.Equal(new X2JumpShotState(0, 92, 6, 0), clock.Player.Shot);
        Assert.Equal(2, clock.Player.Arm.PaletteCountdown5A);
        Assert.Equal(2, clock.Player.Arm.PaletteSelector82);
        Assert.Equal(2, clock.Player.Arm.PaletteTimer5B);
        Assert.Equal(1, clock.Player.Arm.TriggerA5);
    }

    [Fact]
    public void InitialUnchargedFallKeepsItsInactiveArmAndTimer()
    {
        var clock = Import(Initial(false));
        Assert.Equal(new X2JumpShotState(0xFF, 69, 0, 0), clock.Player.Shot);
        Assert.Equal(0x40, clock.Player.Arm.Active7E);
        Assert.Equal(0, clock.Player.Arm.PaletteTimer5B);
        Assert.Equal(0, clock.Player.Arm.TriggerA5);
    }

    [Fact]
    public void PendingFallRequestKeepsItsPreviousChargeBeforeTheActionSwitch()
    {
        var memory = Initial(true);
        memory[X2SceneMemory.PlayerAddress + 2] = 0x18;
        memory[X2SceneMemory.PlayerAddress + 0xA3] = 0x9E;
        var player = Import(memory).Player;
        Assert.Equal(0x18, player.Mode);
        Assert.Equal(6, player.Shot.ChargeMode58);
        Assert.Equal(2, player.Arm.PaletteCountdown5A);
    }

    private static byte[] WithEffect(int index = 0, int image = 21)
    {
        var memory = Initial(true);
        var effect = memory.AsSpan(0xB48 + 32 * index, 32);
        effect[0] = 0xFF;
        effect[1] = 1;
        effect[4] = 31;
        effect[5] = 137;
        effect[7] = 61;
        effect[8] = 99;
        effect[10] = 1;
        effect[14] = 0x81;
        effect[15] = (byte)(image == 21 ? 0x80 : 0);
        effect[16] = 4;
        effect[17] = 0x74;
        effect[18] = 2;
        effect[19] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(effect[20..], (ushort)(0xD3A5 + 3 * image));
        effect[22] = 0x70;
        effect[23] = (byte)(image | 0x80);
        return memory;
    }

    [Theory]
    [InlineData(0, 21)]
    [InlineData(1, 0)]
    [InlineData(11, 19)]
    public void AnExistingEffectKeepsItsSlotAndLoopsBeforeSubmitting(int index, int image)
    {
        var particle = X2ChargeParticleTask.FromInitialState(WithEffect(index, image));
        Assert.True(particle.Active);
        Assert.Equal(0xB48 + 32 * index, particle.Address);
        Assert.Equal(image, particle.Image);
        Assert.Equal(1, particle.Visit(1, new(92, 6, 2, 1, 2), 16, false, 137, 104, 0x72, 0, 0));
        Assert.Equal((image + 1) % 22, particle.Image);
        Assert.Equal(2490 + (image == 21 ? 108 : 0), particle.HandlerMasterCycles);
        Assert.True(particle.Submitted);
        Assert.Equal(0x74, particle.Flags11);
        Assert.Equal(0x70, particle.Group);
    }

    [Fact]
    public void NoSlotDoesNotInventAParticleFromTheLatchedTrigger()
    {
        var memory = Initial(true);
        var effect = X2ChargeParticleTask.FromInitialState(memory);
        Assert.False(effect.Active);
        Assert.Equal(1, effect.Visit(1, new(92, 6, 2, 1, 2), 16, false, 0, 0, 0, 0, 0));
        Assert.Equal(0, effect.HandlerMasterCycles);
        Assert.False(effect.Submitted);
    }

    [Theory]
    [InlineData(0x9D8 + 0xA5, 0)]
    [InlineData(0xB48 + 10, 2)]
    [InlineData(0xB48 + 20, 0)]
    [InlineData(0xB48 + 22, 0x72)]
    [InlineData(0xB48 + 23, 0x96)]
    public void InitialParticleRejectsAnUnrelatedOwnerOrSequence(int address, byte value)
    {
        var memory = WithEffect();
        memory[address] = value;
        Assert.Throws<NotSupportedException>(() => X2ChargeParticleTask.FromInitialState(memory));
    }

    [Fact]
    public void ASecondOwnerCannotClaimTheSameTrigger()
    {
        var memory = WithEffect();
        memory.AsSpan(0xB48, 32).CopyTo(memory.AsSpan(0xB68));
        Assert.Throws<NotSupportedException>(() => X2ChargeParticleTask.FromInitialState(memory));
    }

    private static X2BusterChargeControl Charge(X2PlayerDispatchState player)
    {
        X2BusterChargeControl charge = new();
        charge.Restore(new(player.Shot.Charge57, player.Shot.ChargeMode58,
            player.Arm.PaletteTimer5B, player.Arm.PaletteCountdown5A, player.Arm.PaletteSelector82));
        return charge;
    }

    [Theory]
    [InlineData(-1280, -1344, 1344, 10682)]
    [InlineData(-1343, -1407, 1407, 10682)]
    [InlineData(-1344, -1408, 1408, 10714)]
    [InlineData(-1345, -1408, 1409, 10714)]
    [InlineData(-1408, -1408, 1472, 10714)]
    [InlineData(-2048, -1408, 2112, 10714)]
    public void GravityMovesBeforeTerminalVelocityIsStored(int velocity, int after, int descent, int clocks)
    {
        var clock = Import(Initial(false, velocity));
        Assert.NotNull(clock.BeginDisplay(0));
        var result = clock.DispatchLockedFall(5, 16, 16, Charge(clock.Player));
        Assert.Equal(clocks, result.IntrinsicMasterCycles);
        Assert.Equal(5UL, result.SmallSlots);
        Assert.Equal(137 * 256 + 92, result.Player.Motion.XRaw);
        Assert.Equal(99 * 256 + 138 + descent, result.Player.Motion.YRaw);
        Assert.Equal(after, result.Player.Motion.VelocityY);
        Assert.Empty(result.Transfers);
        Assert.Equal(X2NormalGameplayPhase.Terrain, clock.Phase);
        clock.ResolvePlayer(8, 0, static (_, _) => 0);
        Assert.Equal(X2NormalGameplayPhase.Camera, clock.Phase);
    }

    [Theory]
    [InlineData(0, 0, 3, 0, 10670, 30)]
    [InlineData(0, 0, 4, 1, 10670, 30)]
    [InlineData(0, 0, 5, 1, 10790, 0)]
    [InlineData(0, 0, 5, 0, 10682, 0)]
    [InlineData(1, 2, 5, 0, 16242, 0)]
    [InlineData(1, 0, 5, 0, 16244, 0)]
    [InlineData(2, 2, 5, 0, 10742, 0)]
    public void HealthAndPaletteCountdownSurviveARoundTrip(byte timer, byte selector, byte health,
        byte previousLow, int clocks, byte nextLow)
    {
        var memory = Initial(timer != 0, lowHealth: previousLow, timer: timer, selector: selector);
        var clock = Import(memory);
        clock.BeginDisplay(0);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream) { MemberMetadata = true };
        serializer.WriteObject(clock);
        stream.Position = 0;
        clock = (X2NormalGameplayClock) serializer.ReadObject();
        var charge = Charge(clock.Player);
        var before = charge.Snapshot;
        var result = clock.DispatchLockedFall(0, health, 16, charge);
        Assert.Equal(clocks, result.IntrinsicMasterCycles);
        Assert.Equal(nextLow, clock.LowHealthTimer);
        Assert.Equal(before.Counter, charge.Snapshot.Counter);
        Assert.Equal(before.Phase, charge.Snapshot.Phase);
        Assert.Equal(timer == 1 ? 1 : 0, clock.Loader.Queue.PlayerPaletteRequests);
        Assert.Equal(timer == 0 ? 0 : 3 - timer, result.Player.Arm.PaletteCountdown5A);
        Assert.Equal(selector ^ (timer == 1 ? 2 : 0), result.Player.Arm.PaletteSelector82);
    }

    [Fact]
    public void AnOlderSnapshotCannotInventAControlLock()
    {
        var clock = Import(Initial(false, lowHealth: 30));
        clock.BeginDisplay(0);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream) { MemberMetadata = false };
        serializer.WriteObject(clock);
        stream.Position = 0;
        var restored = (X2NormalGameplayClock) serializer.ReadObject();
        // The positional stream predates the arm and the lock fields.
        Assert.Equal(clock.Player with { Arm = default }, restored.Player);
        Assert.Equal(0, restored.LowHealthTimer);
        Assert.Throws<NotSupportedException>(() => restored.DispatchLockedFall(0, 2, 16, Charge(restored.Player)));
    }

    [Theory]
    [InlineData(false, 0x1B, 2, 11602)]
    [InlineData(false, 0x3C, 2, 15700)]
    [InlineData(true, 0x1B, 16, 17176)]
    [InlineData(true, 0x3C, 16, 21274)]
    public void RequestedActionSelectsOneFrameAndClearsMotionBeforeTheFirstFall(
        bool charging, byte cached, byte health, int clocks)
    {
        var memory = Initial(charging, -512, timer: 1, selector: 0);
        var p = memory.AsSpan(X2SceneMemory.PlayerAddress);
        p[2] = 0x18;
        p[3] = 0;
        p[17] = 0x62;
        p[23] = (byte)(cached | 0x80);
        p[0xA3] = 0x9E;
        p[0xA4] = cached;
        var clock = Import(memory);
        clock.BeginDisplay(charging ? (ushort)0x4000 : (ushort)0);
        var work = clock.DispatchLockedFall(0, health, 16, Charge(clock.Player));
        Assert.Equal(clocks, work.IntrinsicMasterCycles);
        Assert.Equal(0x1E, clock.Player.Mode);
        Assert.Equal(2, clock.Player.Substate);
        Assert.Equal(0, clock.Player.Motion.VelocityY);
        Assert.Equal(99 * 256 + 138, clock.Player.Motion.YRaw);
        Assert.Equal(0x72, clock.Player.Flags11);
        Assert.Equal(0x1B, clock.Player.CachedFrame);
        Assert.Equal(cached == 0x1B ? 0x9B : 0x1B, clock.Player.Animation.FrameFlags);
        Assert.Equal(cached == 0x1B ? 0 : 3, work.Transfers.Count);
        Assert.Equal(cached == 0x1B ? 0 : 40, clock.Loader.Queue.UsedUnits);
    }

    [Theory]
    [InlineData(2, 8)]
    [InlineData(3, 4)]
    [InlineData(0x2B, 4)]
    [InlineData(0x5E, 4)]
    [InlineData(0x6E, 0)]
    [InlineData(0x8F, 1)]
    [InlineData(0xA3, 0x90)]
    public void UnsupportedMovementLeavesTheChargeAndTransferQueueAlone(int offset, byte value)
    {
        var memory = Initial(true, timer: 1);
        memory[X2SceneMemory.PlayerAddress + offset] = value;
        var clock = Import(memory);
        clock.BeginDisplay(0);
        var charge = Charge(clock.Player);
        var before = charge.Snapshot;
        Assert.Throws<NotSupportedException>(() => clock.DispatchLockedFall(0, 16, 16, charge));
        Assert.Equal(before, charge.Snapshot);
        Assert.Equal(0, clock.Loader.Queue.PlayerPaletteRequests);
        Assert.Equal(X2NormalGameplayPhase.Faulted, clock.Phase);
    }

    [Fact]
    public void ActiveParticleAdvancesBetweenTheLockedPlayerAndLateTerrain()
    {
        var memory = WithEffect();
        var clock = Import(memory);
        var particle = X2ChargeParticleTask.FromInitialState(memory);
        var charge = Charge(clock.Player);
        clock.BeginDisplay(0x4000);
        var work = clock.DispatchLockedFall(0, 16, 16, charge);
        Assert.Equal(10742, work.IntrinsicMasterCycles);
        clock.ResolveChargingPlayer(8, 0, static (_, _) => 0, particle, charge.Snapshot, 16, arms: false);
        Assert.Equal(0, particle.Image);
        Assert.Equal(2598, particle.HandlerMasterCycles);
        Assert.Equal(104, particle.Origin.Y.Floor());
        Assert.Equal(137, particle.Origin.X.Floor());
        Assert.Equal(1, clock.Player.Arm.TriggerA5);
        Assert.Equal(X2NormalGameplayPhase.Camera, clock.Phase);
        Assert.Equal(0, particle.Visit(1, default, 16, false, 0, 0, 0, 0, 0));
        Assert.False(particle.Active);
        Assert.Equal(1, particle.Request(0));
        Assert.Equal(0xB48, particle.Address);
    }

    [Theory]
    [InlineData(0, 850)]
    [InlineData(1, 890)]
    [InlineData(2, 850)]
    [InlineData(32, 850)]
    [InlineData(33, 850)]
    [InlineData(34, 850)]
    [InlineData(255, 850)]
    public void DelayTransitionsWhenDecrementReachesZero(byte remaining, int expected) =>
        Assert.Equal(expected, X2MainActorWorkPlanner.MechaniloidDelay(remaining));

    [Theory]
    [InlineData(true, 354, 15948)]
    [InlineData(false, 2036, 17630)]
    public void TheObjectSlotStillExecutesWhenTheEffectAndTheLoaderAreActive(bool busy,
        int expected, int between)
    {
        var gate = X2MainActorWorkPlanner.MechaniloidGate(busy);
        Assert.Equal(expected, gate);
        Assert.Equal(between, X2MainActorWorkPlanner.BetweenPlayerCalls(pool0D18: [gate]));
        Assert.Equal(between + 2716,
            X2MainActorWorkPlanner.BetweenPlayerCalls(pool0B48: [2490], pool0D18: [gate]));
        var clock = Import(Initial(false));
        clock.BeginDisplay(0);
        var shot = Charge(clock.Player);
        clock.DispatchLockedFall(0, 16, 16, shot);
        var empty = X2ChargeParticleTask.FromInitialState(Initial(false));
        var late = clock.ResolveChargingPlayer(8, 0, static (_, _) => 0, empty, shot.Snapshot, 16, false, [gate]);
        Assert.Equal(13576, late.IntrinsicMasterCycles);
        Assert.Equal(X2NormalGameplayPhase.Camera, clock.Phase);
    }

    private static byte[] LockedGateMemory()
    {
        var memory = Initial(false);
        memory[0xD0] = memory[0x30] = 2;
        memory[0xD1] = memory[0xD2] = memory[0x1F23] = 4;
        memory[0x31] = 1;
        memory[0x1F18] = 10;
        memory[0x1FD1] = memory[0x9D8 + 39] = 16;
        memory[0xD18] = 1;
        memory[0xD19] = 2;
        memory[0xD22] = 14;
        return memory;
    }

    [Theory]
    [InlineData(0xD18, 0)] // Owner missing, stale routine.
    [InlineData(0xD19, 4)] // Already admitted.
    [InlineData(0xD22, 13)] // Wrong kind.
    [InlineData(0x1318, 1)] // Unhandled projectile.
    [InlineData(0x1518, 1)] // Live pickup.
    [InlineData(0x1818, 1)] // Unhandled small actor.
    [InlineData(0x1FD0, 2)] // Upgraded arm.
    [InlineData(0xA46, 0)] // Input lock lifted.
    [InlineData(0x9FF, 0)] // Death.
    public void LockedGateRejectsOtherTasksInsteadOfDroppingTheirWork(int address, byte value)
    {
        var memory = LockedGateMemory();
        var clock = Import(memory);
        clock.Loader.Request(0, 10);
        memory[address] = value;
        Assert.Throws<NotSupportedException>(() => new X2LockedFallStageTasks(clock, memory));
        Assert.Equal(X2NormalGameplayPhase.Waiting, clock.Phase);
        Assert.Equal(0, clock.Clock.MasterCycles);
    }

    [Fact]
    public void LockedGateSharesTheCallerClockOnlyWithTheMatchingTaskAndPlayer()
    {
        var memory = LockedGateMemory();
        var clock = Import(memory);
        Assert.Throws<ArgumentException>(() => new X2LockedFallStageTasks(clock, memory));
        clock.Loader.Request(0, 9);
        Assert.Throws<ArgumentException>(() => new X2LockedFallStageTasks(clock, memory));
        clock.Loader.Request(0, 10);
        memory[0x9D8 + 0x57]++;
        Assert.Throws<ArgumentException>(() => new X2LockedFallStageTasks(clock, memory));
        memory[0x9D8 + 0x57]--;
        var tasks = new X2LockedFallStageTasks(clock, memory);
        Assert.Same(clock, tasks.Gameplay);
        Assert.Equal(69, tasks.Charge.Counter);
        Assert.False(tasks.Particle.Active);
        Assert.Equal(0, tasks.Palettes.Length);
        Assert.Equal(0, tasks.Triggers.Length);
        Assert.Throws<ArgumentException>(() =>
            tasks.Advance([], 0, static (_, _) => 0, static _ => throw new InvalidOperationException(), true, true));
        Assert.False(tasks.Faulted);
        Assert.Equal(X2NormalGameplayPhase.Waiting, clock.Phase);
    }
}
