using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2NormalPlayerAdmissionTests
{
    private static ReadOnlySpan<byte> Buttons => [0x40, 0x80, 0x20, 8, 4, 1];

    [Fact]
    public void MappingKeepsDirectionsComparesAllButtonsAndChargesDisabledEntries()
    {
        var ordinary = X2NormalPlayerAdmission.Decode(0x9180, 0x0100, 0xBF49, Buttons);
        Assert.Equal(new X2MainControllerWork(0x9180, 0x9080, 0x3D86, 3524), ordinary);
        byte[] custom = [0, 0, 0x60, 0, 0, 0];
        var both = X2NormalPlayerAdmission.Decode(0x4180, 0x0100, 0xE7B4, custom);
        Assert.Equal(new X2MainControllerWork(0x0180, 0x0080, 0xB76B, 3354), both);
        Assert.Equal(0x0100, X2NormalPlayerAdmission.Decode(0x0180, 0, 0, custom).Held);
        Assert.Throws<ArgumentException>(() => X2NormalPlayerAdmission.Decode(0, 0, 0, [0]));
    }

    [Theory]
    [InlineData(4642294732L, 1272, 80, false, 4642491374L, true, 4642507220L)]
    [InlineData(4767101482L, 1354, 143, true, 4767212088L, false, 4767227912L)]
    [InlineData(4767589266L, 830, 239, false, 4767926832L, false, 4767942656L)]
    public void ReleasedTaskReachesTheOriginalMainFromTheWaitLoopBeforeTheDisplayEdge(
        long start, int h, int v, bool odd, long nmi, bool interruptedLoad, long main)
    {
        // Prior $8125 clear and JMP have completed. No pending transfers.
        var clock = new SnesNtscCpuClock(start, h, v, odd);
        var loader = new X2ObjectGraphicsLoader();
        var admitted = X2NormalPlayerAdmission.Run(clock, loader, 0x100, 0x100, 0, Buttons);
        Assert.Equal(nmi, admitted.NmiEntry);
        Assert.Equal(interruptedLoad, admitted.InterruptedLoad);
        Assert.True(loader.DisplaySignalPending);
        Assert.Equal(main, clock.MasterCycles);
    }

    [Fact]
    public void ThePostPrecedesBindingDependentWork()
    {
        for (int disabled = 0; disabled <= Buttons.Length; disabled++)
        {
            var loader = new X2ObjectGraphicsLoader();
            loader.PostDisplaySignal();
            var clock = new SnesNtscCpuClock();
            byte[] bindings = Buttons.ToArray();
            Array.Clear(bindings, 0, disabled);
            var admitted = X2NormalPlayerAdmission.Run(clock, loader, 0xFFFF, 0, 0, bindings);
            Assert.Null(admitted.NmiEntry);
            Assert.Equal(82 + 32 + 16, admitted.Admission);
            // Three refresh periods intervene before $CE75 in all seven cases.
            Assert.Equal(82 + 3524 - 34 * disabled + 3 * 40, clock.MasterCycles);
        }
    }

    [Fact]
    public void APostPreservedByTheDecoderSkipsTheWaitAndLeavesTheNewQueueAlone()
    {
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        loader.Queue.RequestPalette();
        var clock = new SnesNtscCpuClock(100 * 1364, 0, 100);
        var expected = new SnesNtscCpuClock(100 * 1364, 0, 100);
        expected.AdvanceCpuWork(82 + 3524);
        var admitted = X2NormalPlayerAdmission.Run(clock, loader, 0x100, 0x100, 0, Buttons);
        Assert.Null(admitted.NmiEntry);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.True(loader.DisplaySignalPending);
        Assert.True(loader.Queue.PalettePending);
    }

    [SceneFact]
    public void EveryAdmittedPadSampleMapsToTheMeasuredHeldAndNewlyPressedWords()
    {
        using var stream = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        Assert.Equal("3DFE1ABA99C90586329A32C0422C949CD2B7FD7D45F0442892B4042B6F0936A8",
            Convert.ToHexString(SHA256.HashData(stream)));
        stream.Position = 0;
        byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
        ushort Read(int address) => BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(address));
        stream.ReadExactly(memory);
        ushort previous = Read(0xA0E);
        int count = 0;
        // The independently measured callbacks select admissions only.
        // Carry the mapped word forward without reloading it from WRAM.
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        foreach (string row in File.ReadLines(Path.Combine(directory, "player-graphics-transfers-gap.csv")).Skip(1))
        {
            int index = int.Parse(row.Split(',')[0]);
            stream.Position = index * memory.Length;
            stream.ReadExactly(memory);
            var pad = X2NormalPlayerAdmission.Decode(Read(0xA8), previous, 0, Buttons);
            Assert.Equal(Read(0xA0E), pad.Held);
            Assert.Equal(Read(0xA10), previous);
            Assert.Equal(Read(0xA12), pad.Pressed);
            previous = pad.Held;
            count++;
        }
        Assert.Equal(4185, count);
    }

    private sealed class SceneFactAttribute : FactAttribute
    {
        public SceneFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")))
                Skip = "Set XSHARP_TEST_X2_GAP_SCENE to compare the mapped native controls.";
        }
    }
}
