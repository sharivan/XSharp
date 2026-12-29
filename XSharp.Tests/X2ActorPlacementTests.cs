using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ActorPlacementTests
{
    private sealed class StageFactAttribute : FactAttribute
    {
        public StageFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA image.";
        }
    }

    private static byte[] Image() => File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);

    [Theory]
    [InlineData(0, 1, 0, true, 7598, false)]
    [InlineData(1, 3, 2, true, 7808, false)]
    [InlineData(1, 7, 2, true, 8018, false)]
    [InlineData(39, 0xFFFFFFFFFFL, 0, false, 15788, false)]
    [InlineData(1, 3, 1, false, 732, true)]
    [InlineData(1, 3, 1, true, 880, true)]
    [InlineData(0, 3, 2, true, 1170, true)]
    [InlineData(0, 0x8D, 0x80, true, 2670, true)]
    [InlineData(0, 0x8000000001L, 0x8000000000L, false, 7862, true)]
    [InlineData(0, 0x800000000DL, 0x8000000000L, true, 8430, true)]
    [InlineData(0, 0x8000000003L, 0x8000000002L, true, 1170, true)]
    public void PaletteStartupSearchStopsAtTheFirstMatchingPeer(int slot, long occupied, long same,
        bool linked, int clocks, bool retired)
    {
        Assert.Equal((clocks, retired), X2SmallObjectWorkPlanner.StartPalette(
            slot, (ulong)occupied, (ulong)same, linked));
    }

    [Fact]
    public void PaletteStartupRequiresAnActiveOwnerAndValidPeerMask()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => X2SmallObjectWorkPlanner.StartPalette(40, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2SmallObjectWorkPlanner.StartPalette(1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2SmallObjectWorkPlanner.StartPalette(0, 1, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2SmallObjectWorkPlanner.StartPalette(0, 1UL << 40 | 1));
    }

    [StageFact]
    public void AnEarlyVerticalSearchPlacesThePaletteAfterTheCameraLock()
    {
        byte[] image = Image();
        int Tick(X2TriggerPlacementBuffer pool, ushort from) =>
            X2CameraEventScan.Measure(0, from, 0, (ushort)(from + 8),
                image.AsSpan(0x29 * 0x8000, 0x8000), 1, placements: pool);
        foreach (int busy in new[] { 0, 1, 7, 39, 40 })
        {
            var pool = new X2TriggerPlacementBuffer(0, null, false, (1UL << busy) - 1);
            Assert.Equal(13366, Tick(pool, 600));
            Assert.Equal(0xFA02, Assert.Single(pool.Added).PlacementAddress);
            Assert.Equal(11690, Tick(pool, 608));
            Assert.Equal(11690, Tick(pool, 616));
            Assert.Equal(busy == 40 ? 19314 : 13366 + 174 * busy, Tick(pool, 624));
            Assert.Equal(busy == 40 ? 19314 : 11690, Tick(pool, 632));
            Assert.Empty(pool.Markers);
            if (busy < 40)
                Assert.Equal(new X2PalettePlacement((byte)busy, 0x20, 128, 896, 0xFA07), Assert.Single(pool.Palettes));
            else
                Assert.Empty(pool.Palettes);
            Assert.Single(pool.Added);
            Assert.Equal((1UL << System.Math.Min(40, busy + 1)) - 1, pool.OccupiedSmall);
        }
    }

    [StageFact]
    public void ATracerUsesTheSmallPoolAndCannotTakeEitherTriggerSlot()
    {
        byte[] image = Image();
        int Scan(X2TriggerPlacementBuffer pool, ushort previous = 543) =>
            X2CameraEventScan.Measure(previous, 760, 545, 760,
                image.AsSpan(0x29 * 0x8000, 0x8000), 1, placements: pool);
        Assert.Throws<NotSupportedException>(() => Scan(new(0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new X2TriggerPlacementBuffer(0, null, false, 1UL << 40));
        Assert.Throws<ArgumentOutOfRangeException>(() => new X2TriggerPlacementBuffer(0, null, false, 0, [0xFA25]));
        var previousMarker = new X2TriggerPlacementBuffer(0, null, false, 2, [0xFA25]);
        Scan(previousMarker);
        Assert.Empty(previousMarker.Markers);
        Assert.Equal(2, previousMarker.Added.Count);
        foreach (int count in new[] { 0, 1, 7, 8, 9, 39, 40 })
        {
            var used = (1UL << count) - 1;
            var pool = new X2TriggerPlacementBuffer(0, null, false, used);
            Assert.Equal(646, Scan(pool, 544));
            Assert.Empty(pool.Markers);
            Assert.Equal(count == 40 ? 14530 : 8582 + 174 * count, Scan(pool));
            Assert.Equal(3, pool.OccupiedSlots);
            Assert.Equal(new ushort[] { 0xFA2A, 0xFA2F }, pool.Added.Select(actor => actor.PlacementAddress));
            if (count == 40)
            {
                Assert.Empty(pool.Markers);
                Assert.Equal(used, pool.OccupiedSmall);
            }
            else
            {
                Assert.Equal(new X2TracerPlacement((byte)count, 816, 768, 0xFA25), Assert.Single(pool.Markers));
                Assert.Equal(used | (1UL << count), pool.OccupiedSmall);
                Assert.Equal(3380, Scan(pool));
                Assert.Single(pool.Markers);
            }
        }
    }

    [StageFact]
    public void FirstEnemyReservesOneHeaderAndRemainsLinkedOnTheNextSearch()
    {
        byte[] image = Image();
        int Scan(int previous, int x, int y, X2TriggerPlacementBuffer pool) =>
            X2CameraEventScan.Measure((ushort)previous, (ushort)y, (ushort)x, (ushort)y,
                image.AsSpan(0x29 * 0x8000, 0x8000), 1, placements: pool);
        Assert.Throws<NotSupportedException>(() => Scan(95, 96, 760, new(0, 0)));
        var open = new X2TriggerPlacementBuffer(0, 0, queuePendingEnemies: true);
        Assert.Equal(646, Scan(92, 95, 760, open));
        Assert.Equal(2114, Scan(95, 96, 616, open));
        Assert.Equal(2114, Scan(95, 96, 905, open));
        Assert.Empty(open.PendingEnemies);
        foreach (int y in new[] { 617, 760, 904 })
        foreach (int busy in new[] { 0, 1, 2, 14, 15 })
        {
            var pool = new X2TriggerPlacementBuffer(0, (ushort)((1 << busy) - 1), true);
            Assert.Equal(busy == 15 ? 5448 : 3850 + 174 * busy, Scan(93, 96, y, pool));
            Assert.Equal(busy == 15 ? 5448 : 2174, Scan(95, 96, y, pool));
            Assert.Empty(pool.AddedEnemies);
            if (busy == 15) Assert.Empty(pool.PendingEnemies);
            else Assert.Equal(new X2PendingEnemy((byte)busy, 0x11, 0, 373, 872, 0xFA0C), Assert.Single(pool.PendingEnemies));
        }
    }

    [StageFact]
    public void TheSecondSupportUsesTheNextHeaderAndAFullSearchCanBeRetried()
    {
        byte[] image = Image();
        int Scan(X2TriggerPlacementBuffer pool, ushort previous = 381, ushort x = 384) =>
            X2CameraEventScan.Measure(previous, 760, x, 760, image.AsSpan(0x29 * 0x8000, 0x8000), 1, placements: pool);
        var open = new X2TriggerPlacementBuffer(0, 0, true);
        Assert.Equal(6140, Scan(open));
        Assert.Equal(2614, Scan(open));
        Assert.Equal(new X2PendingEnemy(0, 0x11, 0, 661, 864, 0xFA11), open.PendingEnemies[0]);
        Assert.Equal(new X2PendingEnemy(1, 0x11, 0, 643, 880, 0xFA16), open.PendingEnemies[1]);
        var last = new X2TriggerPlacementBuffer(0, 0x3FFF, true);
        Assert.Equal(10000, Scan(last));
        Assert.Equal(5888, Scan(last));
        Assert.Equal(new X2PendingEnemy(14, 0x11, 0, 661, 864, 0xFA11), Assert.Single(last.PendingEnemies));
        Assert.Equal((ushort)0x7FFF, last.OccupiedEnemies);
        Assert.Equal(9162, Scan(new(0, 0x7FFF, true)));
        var next = new X2TriggerPlacementBuffer(0, 0, true);
        Assert.Equal(3850, Scan(next, 447, 449));
        Assert.Equal(new X2PendingEnemy(0, 0x49, 0, 720, 896, 0xFA1B), Assert.Single(next.PendingEnemies));
    }
}
