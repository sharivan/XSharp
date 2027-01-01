using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GateDoorReleaseTests
{
    private static byte[] Before(int item, int owner, byte hp = 1, byte flags = 0)
    {
        var memory = new byte[X2SceneMemory.BytesPerFrame];
        int door = 0x1518 + 48 * item, gate = 0xD18 + 64 * owner;
        memory[door] = 0xFF;
        memory[door + 1] = 8;
        memory[door + 2] = 0x55;
        memory[door + 3] = 0xAA;
        memory[door + 10] = 6;
        memory[door + 11] = 0x80;
        memory[door + 14] = 1;
        memory[door + 15] = 128;
        memory[door + 28] = 0x40;
        memory[door + 29] = 0xFA;
        memory[gate] = 1;
        memory[gate + 5] = 0x80;
        memory[gate + 6] = 0x1C;
        memory[gate + 8] = 0x60;
        memory[gate + 9] = 3;
        memory[gate + 10] = 14;
        memory[gate + 14] = 0x83;
        memory.AsSpan(0x1F25, 6).Fill(1);
        memory[0x9FF] = hp;
        memory[0xA7D] = flags;
        memory[0xA7B] = 0x88;
        memory[0xA08] = 3;
        return memory;
    }

    // Independently measured in test_x2_gate_selection, excluding DRAM refresh.
    [Theory]
    [InlineData(0, 0, 1, 0, 5054, 848)]
    [InlineData(1, 0, 1, 0, 4812, 848)]
    [InlineData(0, 1, 1, 0, 5054, 1090)]
    [InlineData(15, 14, 1, 0, 1424, 4236)]
    [InlineData(2, 4, 0x80, 0, 4338, 1816)]
    [InlineData(0, 0, 0, 0, 4822, 848)]
    [InlineData(0, 0, 2, 0x90, 4948, 848)]
    [InlineData(8, 8, 4, 0x81, 3118, 2784)]
    public void HatchRetirementAndGateSelectionKeepTwoIndependentScanCosts(int item, int owner,
        byte hp, byte flags, int before, int after)
    {
        var memory = Before(item, owner, hp, flags);
        var clock = new SnesNtscCpuClock();
        var reference = new SnesNtscCpuClock();
        reference.AdvanceCpuWork(before);
        long enemies = X2LockedFallStageTasks.ReleaseGateDoor(clock, memory, item);
        Assert.Equal(reference.MasterCycles, enemies);
        reference.AdvanceCpuWork(after);
        Assert.Equal(reference.MasterCycles, clock.MasterCycles);

        int door = 0x1518 + 48 * item, gate = 0xD18 + 64 * owner;
        Assert.Equal(new byte[4], memory[door..(door + 4)]);
        Assert.Equal(new byte[2], memory[(door + 14)..(door + 16)]);
        Assert.Equal(new byte[] { 6, 0x80 }, memory[(door + 10)..(door + 12)]);
        Assert.Equal(new byte[6], memory[0x1F25..0x1F2B]);
        Assert.Equal(new byte[] { 0x40, 0xFA }, memory[0x9F4..0x9F6]);
        Assert.Equal(new byte[] { 0x80, 0x1C, 0x60, 3 }, memory[(gate + 34)..(gate + 38)]);
        Assert.Equal(3, memory[gate + 14]);
        var expected = (hp & 127) == 0 ? (0x88, (int)flags, 0, 3) :
            (flags & 16) != 0 ? (0x88, flags | 32, 0, 3) : (0x9E, flags & 127, 128, 0);
        Assert.Equal(expected, ((int)memory[0xA7B], (int)memory[0xA7D], (int)memory[0xA46], (int)memory[0xA08]));
    }

    [Theory]
    [InlineData(0x1548)] // occupied later item
    [InlineData(0x0D18)] // occupied earlier enemy
    [InlineData(0x0D59)] // gate has already started
    [InlineData(0x1519)] // different door state
    public void AnotherActiveVisitCannotBeChargedAsAVacantSlot(int changed)
    {
        var memory = Before(0, 1);
        memory[changed] = 3;
        var original = memory.ToArray();
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() => X2LockedFallStageTasks.ReleaseGateDoor(clock, memory, 0));
        Assert.Equal(original, memory);
        Assert.Equal(0, clock.MasterCycles);
    }
}
