using System.Buffers.Binary;

using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    // $06:E34D tests the player after the center floor probe. The item
    // retains its submitted frame even when the lives counter is capped.
    [Theory]
    [InlineData(836, 674, 2, 26, 11156, false)]
    [InlineData(837, 674, 2, 26, 12360, true)]
    [InlineData(839, 674, 2, 26, 12360, true)]
    [InlineData(861, 674, 2, 26, 12414, true)]
    [InlineData(862, 674, 2, 26, 11210, false)]
    [InlineData(839, 662, 2, 26, 11916, false)]
    [InlineData(839, 663, 2, 26, 12360, true)]
    [InlineData(839, 709, 2, 26, 12414, true)]
    [InlineData(839, 710, 2, 26, 11970, false)]
    [InlineData(839, 674, 8, 26, 12360, true)]
    [InlineData(839, 674, 9, 26, 11754, true)]
    [InlineData(839, 674, 10, 26, 11818, true)]
    [InlineData(839, 674, 2, 128, 8778, false)]
    [InlineData(839, 674, 2, 0, 8778, false)]
    [InlineData(839, 697, 2, 26, 12396, true, 0xB045)]
    [InlineData(839, 698, 2, 26, 11952, false, 0xB045)]
    [InlineData(839, 674, 2, 26, 13732, true, 0xA153, 3)]
    [InlineData(839, 674, 9, 26, 13126, true, 0xA153, 3)]
    public void ExtraLifePickupKeepsTheFrameAndRetiresOnTheNextCall(int x, int y, byte lives, byte health,
        int cost, bool found, ushort descriptor = 0xA153, int visits = 5)
    {
        var bank = Script();
        var slot = PlacedLife();
        var player = X2AirborneBusterWorkTests.Load(Initial()).Player with
        {
            Flags11 = 0x62, Descriptor20 = 0xA153
        };
        player = player with { Motion = player.Motion with { XRaw = 836 << 8, YRaw = 674 << 8 } };
        for (int i = 0; i < visits; i++)
            X2PlacedLifeWork.Visit(slot, bank, 708, 571, player, 26, Tile, lives);

        var prior = slot.AsSpan(19, 5).ToArray();
        player = player with { Descriptor20 = descriptor, Motion = player.Motion with { XRaw = x << 8, YRaw = y << 8 } };
        var work = X2PlacedLifeWork.Visit(slot, bank, 708, 571, player, health, Tile, lives);
        Assert.Equal(cost, work.HandlerMasterCycles);
        Assert.NotNull(work.Sprite);
        Assert.Equal(found && lives < 9 ? (byte?)0x1A : null, work.SoundRequest);
        if (!found)
        {
            Assert.Null(work.UpdatedLives);
            Assert.Equal(2, slot[1]);
            return;
        }
        Assert.Equal((byte)System.Math.Min(lives + 1, 9), work.UpdatedLives);
        Assert.Equal(4, slot[1]);
        Assert.Equal(prior, slot.AsSpan(19, 5).ToArray());
        var retained = (byte[])slot.Clone();
        retained.AsSpan(0, 4).Clear();
        retained.AsSpan(14, 2).Clear();
        retained.AsSpan(5, 2).CopyTo(retained.AsSpan(34));
        retained.AsSpan(8, 2).CopyTo(retained.AsSpan(36));
        var release = X2PlacedLifeWork.Visit(slot, bank, 708, 571, player, health, Tile, work.UpdatedLives);
        Assert.Equal(new X2PlacedLifeWork(792, null), release);
        Assert.Equal(retained, slot);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(0x80)]
    public void HeartPlacementPreservesTheLowBytesOfTheFirstFreeSlot(byte mask)
    {
        byte[] slots = new byte[0x300];
        slots[0] = slots[49] = 1; // Each occupied entry has just one nonzero header byte.
        var vacant = slots.AsSpan(96, 48);
        vacant[7] = 220;
        vacant[43] = 4;
        BinaryPrimitives.WriteInt16LittleEndian(vacant[28..], -110);
        var pool = new X2TriggerPlacementBuffer(0);
        byte[] entry = [0, 0x55, 2, 0x0B, mask, 0xF0, 3];
        Assert.Equal(1770 + 2 * 174, pool.Allocate(entry, 0, 0xFA4D, 0, slots));
        Assert.Equal(0, vacant[0]);
        var next = pool.ItemSlots.Slice(96, 48);
        Assert.Equal(1, next[0]);
        Assert.Equal(1008, BinaryPrimitives.ReadUInt16LittleEndian(next[5..]));
        Assert.Equal(597, BinaryPrimitives.ReadUInt16LittleEndian(next[8..]));
        Assert.Equal(0x0B, next[10]);
        Assert.Equal(mask, next[11]);
        Assert.Equal(0xFA4D, BinaryPrimitives.ReadUInt16LittleEndian(next[12..]));
        Assert.Equal(220, next[7]);
        Assert.Equal(-110, BinaryPrimitives.ReadInt16LittleEndian(next[28..]));
        Assert.Equal(4, next[43]);
    }

    // $08:BE9B controls in p01-neons-climb. Test both previous signs,
    // stationary facing and a reversal on each of the fourteen materials.
    [Theory]
    [InlineData(0, 376, -376, 702, 744)]
    [InlineData(1, 376, -456, 770, 762)]
    [InlineData(2, 376, -456, 770, 762)]
    [InlineData(3, 456, -376, 822, 814)]
    [InlineData(4, 456, -376, 822, 814)]
    [InlineData(5, 376, -408, 874, 866)]
    [InlineData(6, 376, -408, 874, 866)]
    [InlineData(7, 376, -408, 874, 866)]
    [InlineData(8, 376, -408, 874, 866)]
    [InlineData(9, 408, -376, 926, 918)]
    [InlineData(10, 408, -376, 926, 918)]
    [InlineData(11, 408, -376, 926, 918)]
    [InlineData(12, 408, -376, 926, 918)]
    [InlineData(59, 376, -376, 900, 942)]
    public void WalkMagnitudeUsesThePreviousDirectionBeforeApplyingTheNewSign(byte tile, short right, short left,
        int forward, int backward)
    {
        Assert.Equal((right, forward), X2PlayerDispatchWorkPlanner.WalkStep(376, tile, true, true));
        Assert.Equal((left, backward), X2PlayerDispatchWorkPlanner.WalkStep(-376, tile, false, false));
        Assert.Equal((right, forward + 6), X2PlayerDispatchWorkPlanner.WalkStep(0, tile, true, true));
        Assert.Equal((left, backward + 6), X2PlayerDispatchWorkPlanner.WalkStep(0, tile, false, false));
        Assert.Equal(((short)-right, forward + 32), X2PlayerDispatchWorkPlanner.WalkStep(376, tile, false, false));
        Assert.Equal(((short)-left, backward - 32), X2PlayerDispatchWorkPlanner.WalkStep(-376, tile, true, true));
    }
}
