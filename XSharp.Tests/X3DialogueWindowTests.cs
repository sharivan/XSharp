using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3DialogueWindowTests
{
    private static byte[] Program()
    {
        var ram = new byte[8192];
        Convert.FromHexString("010026020900000100270B090000").CopyTo(ram, 0x8D1);
        // Height zero terminates both tables at the second count.
        Convert.FromHexString("50FF00007FFF11FF00500000807F00110000").CopyTo(ram, 0x952);
        return ram;
    }

    [Fact]
    public void ClosedWindowUsesThePreviousShadowIncludingItsOwnSecondPointer()
    {
        var ram = Program();
        var program = X3DialogueWindow.Prepare(ram)!;
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(225 * 1364);
        ram[0x8DB] = 9;
        ram.AsSpan(0x952, 80).Fill(255);
        var scan = new X3DialogueWindow.Scan(program, clock);
        scan.Actors(300000, Enumerable.Repeat((byte)8, 37500).ToArray());
        Assert.True(scan.Finished);
        // One setup, one line with two writes and 79 reload-only lines.
        Assert.Equal((81, 32 + 48 + 79 * 32), (scan.Requests, scan.Total));
    }

    [Fact]
    public void APreparedWindowChargesTheNextHandlerAndRemainsActiveDuringShutdown()
    {
        var (scene, program) = X3CameraStagingClockTests.Setup();
        scene.AsSpan(0x40, 16).Clear();
        scene.AsSpan(0x90, 16).Clear();
        var run = new X3TaskReturnClock.CameraSequence(program, 225 * 1364, 14,
            X3TaskLoadTests.Waiting(), default);
        Program().AsSpan(0x8D1, 0x9A2 - 0x8D1).CopyTo(scene.AsSpan(0x8D1));
        var first = run.Advance(80000, scene, [], null, new(0));
        Assert.Equal(0, first.TotalHdma);
        int cpu = run.Current.NormalHandler.CpuMasterCycles;
        long? next = run.NextPlayerAt;
        scene[0x8D1] = scene[0x8D8] = 0;
        scene[0xC4] = 0xC0;
        Assert.Throws<ArgumentException>(() => run.Advance(90000, scene, [], null, new(0)));
        Assert.Throws<ArgumentException>(() => run.Advance(90000, scene, [], null, new(0), actorBus: [7]));
        Assert.Equal(next, run.NextPlayerAt);
        var bus = Enumerable.Repeat((byte)6, 15000).ToArray();
        var second = run.Advance(90000, scene, [], null, new(0), actorBus: bus);
        Assert.True(second.TotalHdma > second.ActorHdma && second.ActorHdma > 0);
        Assert.Equal(81, second.Requests);
        Assert.Equal(5054, cpu - run.Current.NormalHandler.CpuMasterCycles);
        Assert.Throws<NotSupportedException>(() => run.Advance(90000, scene, [], null, null));
        scene[0xC4] = 0;
        Assert.Throws<ArgumentException>(() => run.Advance(90000, scene, [], null, null, actorBus: bus));
        Assert.Equal(0, run.Advance(90000, scene, [], null, null).TotalHdma);
    }

    [Theory]
    [InlineData(0x8D1, 0)]
    [InlineData(0x8D2, 1)]
    [InlineData(0x8DA, 0x2C)]
    [InlineData(0x8DB, 8)]
    [InlineData(0x8DC, 10)]
    [InlineData(0x952, 128)]
    [InlineData(0x95B, 255)]
    public void MissingChannelWrongModeAndRepeatingCountsAreRejected(int address, byte value)
    {
        var ram = Program();
        ram[address] = value;
        Assert.Throws<NotSupportedException>(() => X3DialogueWindow.Prepare(ram));
    }
}
