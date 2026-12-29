using System.Buffers.Binary;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeatherPlacementTests
{
    private static byte[] Column(byte subtype = 0)
    {
        var bank = new byte[0x8000];
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D1), 0xD400);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D3), 0xD409);
        bank[0x5400] = bank[0x5408] = 22;
        bank[0x5401] = 3;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x5402), 848);
        bank[0x5404] = 0x20;
        bank[0x5405] = subtype;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x5406), 0x8000 | 720);
        return bank;
    }

    [Theory]
    [InlineData(446, 3, 2, 4198)]
    [InlineData(447, 3, 2, 4198)]
    [InlineData(447, 5, 1, 4024)]
    public void OnlyAPlacementClaimSuppressesAnOrbInAnOccupiedColumn(ushort oldX, ushort occupied, byte slot, int cycles)
    {
        var bank = Column();
        // A dynamic child may retain a previous occupant's link. Its
        // occupied slot and the event's placement claim are independent.
        var pending = new X2TriggerPlacementBuffer(0, occupied, queuePendingEnemies: true);
        Assert.Equal(cycles, X2CameraEventScan.Measure(oldX, 784, 448, 784, bank, 0, [], pending));
        Assert.Equal((ushort) 7, pending.OccupiedEnemies);
        Assert.Equal(new X2PendingEnemy(slot, 0x20, 0, 720, 848, 0xFA02), Assert.Single(pending.PendingEnemies));
        Assert.Equal(2174, X2CameraEventScan.Measure(oldX, 784, 448, 784, bank, 0, [], pending));
        Assert.Equal(1, pending.AllocationCount);

        var claimed = new X2TriggerPlacementBuffer(0, occupied, queuePendingEnemies: true);
        Assert.Equal(2174, X2CameraEventScan.Measure(oldX, 784, 448, 784, bank, 0, [0xFA02], claimed));
        Assert.Empty(claimed.PendingEnemies);
        Assert.Equal(occupied, claimed.OccupiedEnemies);
    }

    [Fact]
    public void TheOptInOrbPathRequiresTheNormalSubtypeAndAFreeSlot()
    {
        var full = new X2TriggerPlacementBuffer(0, 0x7FFF, queuePendingEnemies: true);
        Assert.Equal(5448, X2CameraEventScan.Measure(447, 784, 448, 784, Column(), 0, [], full));
        Assert.Empty(full.PendingEnemies);
        Assert.False(full.Attempt(0).Success);
        Assert.Equal(15, full.Attempt(0).Skipped);
        foreach (bool queue in new[] { false, true })
        {
            var unknown = new X2TriggerPlacementBuffer(0, 0, queue);
            Assert.Throws<NotSupportedException>(() =>
                X2CameraEventScan.Measure(447, 784, 448, 784, Column(queue ? (byte) 1 : (byte) 0), 0, [], unknown));
            Assert.Empty(unknown.PendingEnemies);
            Assert.Equal((ushort) 0, unknown.OccupiedEnemies);
        }
    }

    private sealed class WithSourceAttribute : TheoryAttribute
    {
        public WithSourceAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the approved X2 USA image.";
        }
    }

    [WithSource]
    [InlineData(448, 736, 720, 848, 0xFA2A, 0)]
    [InlineData(1184, 752, 1456, 864, 0xFA70, 326)]
    [InlineData(2880, 224, 3136, 336, 0xFB6A, 880)]
    [InlineData(4032, 224, 4304, 336, 0xFB9C, 0)]
    public void EachOriginalOrbRetainsItsOwnNeighborCost(
        ushort x, ushort y, ushort orbX, ushort orbY, ushort address, int extra)
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank = rom.AsSpan(0x29 * 0x8000, 0x8000);
        ushort[] links = address == 0xFB6A ? [0xFB65, 0xFB6F] : [];
        var admitted = new X2TriggerPlacementBuffer(0, 0, queuePendingEnemies: true);
        var full = new X2TriggerPlacementBuffer(0, 0x7FFF, queuePendingEnemies: true);
        var owned = new X2TriggerPlacementBuffer(0, 0, queuePendingEnemies: true);
        Assert.Equal(3850 + extra, X2CameraEventScan.Measure((ushort) (x - 1), y, x, y, bank, 2, links, admitted));
        Assert.Equal(new X2PendingEnemy(0, 0x20, 0, orbX, orbY, address), Assert.Single(admitted.PendingEnemies));
        Assert.Equal(5448 + extra, X2CameraEventScan.Measure((ushort) (x - 1), y, x, y, bank, 2, links, full));
        Assert.Empty(full.PendingEnemies);
        Assert.Equal(2174 + extra, X2CameraEventScan.Measure((ushort) (x - 1), y, x, y, bank, 2, [.. links, address], owned));
        Assert.Empty(owned.PendingEnemies);
    }
}
