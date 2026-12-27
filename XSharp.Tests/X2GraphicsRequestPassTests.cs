using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

/// <summary>
/// Isolated native scheduler visits from one initial phase and actor snapshot
/// per case. Control is held constant. No additional phase, controller state,
/// poll count or transfer is imported after that boundary.
/// </summary>
public sealed class X2GraphicsRequestPassTests
{
    private static ReadOnlySpan<byte> Buttons => [0x40, 0x80, 0x20, 8, 4, 1];

    private readonly record struct Result(long DecoderEntry, long Nmi, long Handler,
        X2GraphicsSlotState State, int Remaining, bool Pending, bool Discarded, ushort Seed);

    [SourceFact]
    public void LiveTasksAndQueuedTransfersChooseOppositeDisplayResultsForTheSameResource()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (image.Length % 0x8000 == 512)
            image = image[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(image)));
        using var stream = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        Assert.Equal("3DFE1ABA99C90586329A32C0422C949CD2B7FD7D45F0442892B4042B6F0936A8",
            Convert.ToHexString(SHA256.HashData(stream)));

        byte[] Prior(int index)
        {
            byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
            stream.Position = index * memory.Length;
            stream.ReadExactly(memory);
            return memory;
        }

        // Idle upper-memory weather timer reconstructed from its initial
        // 171 and the preceding actor admissions, wrapping at 600.
        static ushort Read(byte[] data, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(offset));
        var first = Prior(1832);
        var loader = new X2ObjectGraphicsLoader();
        // The first prior update has reached $CF4E with one admitted
        // priority effect and three transfers. Finish it on the same clock.
        var clock = new SnesNtscCpuClock(4641531706, 718, 45, false);
        FinishPriorMain(image, first, clock, loader);
        var tasks = new X2NormalStageTasks(clock, first, Buttons, new(4, 0, 0, 0, 0, 0, 13, 13, 24, 139), loader);
        var running = tasks.Gameplay;
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var earlier = tasks.Advance(image, Read(first, 0xA8), tile, true, true)!.Value;
        Assert.Equal(4641776622, earlier.Admission.NmiEntry);
        Assert.Equal(4641804686, earlier.MainEntry);
        var dash = Observe(running, earlier.Display);
        Assert.Equal(new Result(4641982264, 4642133994, 17846,
            X2GraphicsSlotState.Suspended, 32, true, false, 0xB83E), dash);
        Assert.Equal(X2NormalGameplayPhase.Retained, running.Phase);
        var immediately = running.BeginDisplay(0x8180)!.Value;
        Assert.Null(immediately.NmiEntry);
        Assert.Equal(4642157902, clock.MasterCycles);
        Assert.Equal(0x8000, immediately.Controller.Pressed);
        Assert.Equal(7, running.LogicCounter);

        // The preceding $8125 clear and JMP end at $80F8. The general
        // and tile queues are empty. A new splitter request replaces the
        // completed, unposted object list before its next slot-one visit.
        var second = Prior(2183);
        clock = new SnesNtscCpuClock(4767101482, 1354, 143, true);
        loader = new X2ObjectGraphicsLoader();
        ushort raw = Read(second, 0xA8);
        Assert.Equal(0, Read(second, 0xA4) | Read(second, 0xA6) | second[0xA1]);
        tasks = new X2NormalStageTasks(clock, second, Buttons, new(4, 0, 0, 0, 0, 0, 13, 13, 24, 388), loader);
        running = tasks.Gameplay;
        var admitted = tasks.Advance(image, raw, tile, true, true)!.Value;
        Assert.Equal(4767212088, admitted.Admission.NmiEntry);
        Assert.Equal(4767227912, admitted.MainEntry);
        var fall = Observe(running, admitted.Display);
        Assert.Equal(new Result(4767405438, 4767569484, 17838,
            X2GraphicsSlotState.Inactive, 0, false, true, 0x2691), fall);

        // A fresh wait is required after the lost post. There is no input,
        // RNG or actor call for the display passed inside the final copy.
        Assert.Equal(4767589266, clock.MasterCycles);
        Assert.Equal(X2NormalGameplayPhase.Discarded, running.Phase);
        var saved = X2NormalGameplayClockTests.Restore(running);
        Assert.Null(saved.BeginDisplay(0x8000));
        Assert.Equal(4767589266, saved.Clock.MasterCycles);
        Assert.Equal(running.Player, saved.Player);
        Assert.Equal(fall.Seed, saved.Seed);
        Assert.Equal(102, saved.LogicCounter);
        Assert.Equal(admitted.Admission.Controller.Held, saved.Held);
        Assert.Equal(X2NormalGameplayPhase.Waiting, saved.Phase);
        var next = saved.BeginDisplay(raw)!.Value;
        Assert.Equal(0, next.Controller.Pressed);
        Assert.Equal(102, saved.LogicCounter);
        clock = saved.Clock;
        Assert.Equal(4767926832, next.NmiEntry);
        Assert.Equal(4767942656, clock.MasterCycles);
    }

    private static void FinishPriorMain(byte[] image, byte[] memory, SnesNtscCpuClock clock, X2ObjectGraphicsLoader loader)
    {
        ushort Word(int i) => BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(i));
        X2Cx4SpriteRecord Record(int i) => new(memory[i + 22], (byte) (memory[i + 23] & 127),
            (byte) (memory[i + 17] & 0xC0), Word(i + 8));
        loader.PostDisplaySignal();
        Assert.Equal(0, Word(0xA6) | memory[0xA1]);
        for (int i = 0x500; i < 0x500 + memory[0xA4]; i += 8)
        {
            int source = Word(i + 5) | (memory[i + 7] << 16);
            loader.Queue.Append([new(memory[i], Word(i + 1), source, Word(i + 3))]);
        }
        Assert.Equal(memory[0x1F38], loader.Queue.UsedUnits);
        var records = new List<X2Cx4SpriteRecord>();
        for (int i = 0x1818; i < 0x1D18; i += 32)
            if (memory[i] != 0 && (memory[i + 14] & 128) != 0)
                records.Add(Record(i));
        Assert.Single(records);
        bool visible = memory[0x9E6] != 0;
        clock.AdvanceCpuWork(X2SpriteCommandWorkPlanner.PrepareNormal(Word(0x1E7A), Word(0x1E7C),
            Word(0x1E5D), Word(0x1E60), memory[0x9FF], memory[0x1FD1], visible, records.Count));
        if (visible) records.Add(Record(0x9D8));
        var work = X2Cx4SpriteWork.Measure(image, Word(0x1E60), 16, records.ToArray());
        Assert.Equal(0, X2SpriteCommandClock.Run(clock, work, previousResident: true, commandResident: true).NmiCount);
        clock.AdvanceCpuWork(X2SpriteCommandWorkPlanner.ReturnToSlotOneMasterCycles);
        for (int i = 0x40; i <= 0x90; i += 16) Assert.Equal(0, memory[i]);
        clock.AdvanceCpuWork(loader.Visit(image).IntrinsicMasterCycles);
        clock.AdvanceCpuWork(X2ObjectGraphicsLoader.ScanInactiveSlotsToDecoderMasterCycles);
        var idle = new X2GraphicsDecodeClock(clock, loader);
        idle.Dispatch();
        Assert.Equal(0, idle.NmiCount);
        Assert.False(loader.DisplaySignalPending);
    }

    private static Result Observe(X2NormalGameplayClock running, X2NormalDisplayResult result)
    {
        var loader = running.Loader;
        Assert.Equal(0, result.Sprites.NmiCount);
        Assert.Equal(0x19, loader.Resource);
        Assert.Empty(running.Tiles.Sizes.ToArray());
        return new(result.DecoderEntry, result.NmiEntry!.Value, result.NmiDuration,
            loader.DecoderState, loader.RemainingBytes, loader.DisplaySignalPending, result.Discarded, running.Seed);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_GAP_SCENE to compare the native graphics passes.";
        }
    }
}
