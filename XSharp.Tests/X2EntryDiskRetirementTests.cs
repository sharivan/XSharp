using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2EntryDiskRetirementTests
{
    [Theory]
    [InlineData(0, 400, 580, 640)]
    [InlineData(1, 400, 580, 640)]
    [InlineData(0, 686, 579, 788)]
    [InlineData(1, 686, 579, 788)]
    public void EachSlotWaitsForItsOwnNextVisitBeforeRelease(int slot, int cx, int cy, int ownerCost)
    {
        var memory = new byte[8192];
        memory[0x0D18 + slot * 64 + 4] = 0x42;
        memory[0x0D18 + slot * 64 + 7] = 0x77;
        var actors = new X2EntryActors(memory);
        actors.Place(new((byte)slot, 0x49, 0, 720, 867, 0xFA1B));
        var clock = new X2NormalGameplayClock(new(), new(), new(), [64, 128, 32, 8, 4, 1],
            0, 0xCDEF, 0, new(), (ushort)cx, (ushort)cy, 0, 0);
        var commands = new Queue<byte>();
        int[] Visit()
        {
            ulong small = 0;
            Span<int> handlers = stackalloc int[2];
            int count = actors.Visit(clock, (_, _) => throw new InvalidOperationException(),
                ref small, handlers, commands, 0);
            Assert.Equal(0UL, small);
            Assert.Empty(commands);
            Assert.Equal(0xCDEF, clock.Seed);
            return handlers[..count].ToArray();
        }

        Assert.Equal(slot == 0 ? 2 : 1, Visit().Length);
        Assert.Equal(3, actors.Occupied);
        Assert.Equal(1 - slot, actors.Disk!.ShieldSlot);
        Assert.Equal(slot == 0 ? new[] { ownerCost, 676 } : new[] { 1966, ownerCost }, Visit());
        Assert.Equal(3, actors.Occupied);
        Assert.Equal(0xFA1B, Assert.Single(actors.Links.ToArray()));
        Assert.Equal(slot == 0 ? new[] { 666, 414 } : new[] { 676, 666 }, Visit());
        Assert.Null(actors.Disk);
        Assert.Empty(actors.Links.ToArray());
        Assert.Equal(slot, actors.Occupied);
        if (slot == 1) Assert.Equal(new[] { 414 }, Visit());
        Assert.Equal(0, actors.Occupied);
        Assert.Empty(Visit());

        actors.Place(new((byte)slot, 0x11, 0, 500, 700, 0xFA0C));
        Assert.Equal((500 << 8) | 0x42, actors[slot]!.XRaw);
        Assert.Equal((700 << 8) | 0x77, actors[slot]!.YRaw);
    }
}
