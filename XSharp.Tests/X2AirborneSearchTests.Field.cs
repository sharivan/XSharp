using XSharp.Engine;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    private static X2SteadyMagneticField PlaceField(byte[] image, ref ulong occupied)
    {
        var bank = image.AsSpan(6 * 32768, 32768);
        var field = new X2SteadyMagneticField(new(3, 0, 896, 928, 0xFA3E), bank);
        int work = field.VisitOwner(ref occupied, 7, 772, 792, bank, new(),
            () => throw new InvalidOperationException(), out var gravity);
        Assert.Null(gravity);
        Assert.Equal(8864, X2MainActorWorkPlanner.LongHandler(work));
        return field;
    }

    [CartridgeFact]
    public void MagneticFieldRequestsThePaletteBeforeTryingToAllocateTheStageGraphics()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        var bank = image.AsSpan(6 * 32768, 32768);
        foreach (int small in new[] { 4, 5, 7, 8, 12, 39, 40 })
        foreach (int enemy in new[] { 0, 3, 14, 15 })
        {
            ulong occupied = 15;
            var field = PlaceField(image, ref occupied);
            occupied = (1UL << small) - 1;
            var rng = new RNG(0x6515);
            int work = field.VisitOwner(ref occupied, (ushort)((1 << enemy) - 1), 781, 928, bank,
                new(), rng.NextValue, out var gravity);
            int expected = small == 40 ? 8672 : 3012 + 174 * small + (enemy == 15 ? 2052 : 174 * enemy);
            Assert.Equal(expected, X2MainActorWorkPlanner.LongHandler(work));
            Assert.Equal(small < 40 ? small : null, field.PaletteSlot);
            Assert.Equal(small < 40 && enemy < 15 ? enemy : null, field.GraphicsSlot);
            Assert.Equal((1UL << System.Math.Min(40, small + 1)) - 1, occupied);
            Assert.Equal(0x6515, rng.Value);
            Assert.Null(gravity);
            Assert.Equal(MagneticPolarity.Off, field.Applied);
        }
    }

    [CartridgeFact]
    public void MagneticEmissionRetriesOutOfRangeColumnsBeforeTheGravityChangeTakesEffect()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        var bank = image.AsSpan(6 * 32768, 32768);
        (ushort X, ushort Y, int Emit, int Hold, byte Gravity, int Seed)[] cases =
        [
            (735, 792, 2402, 0, 64, 0x6515), (736, 792, 17216, 1916, 64, 0xA0EB),
            (927, 956, 17216, 1916, 64, 0xA0EB), (928, 928, 17304, 2004, 32, 0xA0EB),
            (950, 800, 14280, 2004, 32, 0xA97A), (1727, 959, 14280, 2004, 32, 0xA97A),
            (1728, 959, 14248, 1972, 64, 0xA97A), (1919, 844, 21610, 1972, 64, 0xC51F),
            (1920, 840, 2488, 0, 64, 0x6515), (749, 791, 2590, 0, 64, 0x6515),
            (749, 960, 2652, 0, 64, 0x6515)
        ];
        foreach (var (x, y, emit, hold, strength, seed) in cases)
        {
            ulong occupied = 15;
            var field = PlaceField(image, ref occupied);
            var queue = new X2GraphicsTransferQueue();
            var rng = new RNG(0x6515);
            field.VisitOwner(ref occupied, 7, 781, 928, bank, queue, rng.NextValue, out _);
            int work = field.VisitOwner(ref occupied, 15, x, y, bank, queue, rng.NextValue, out byte? gravity);
            Assert.Equal(emit, X2MainActorWorkPlanner.LongHandler(work));
            Assert.Equal(strength, gravity);
            Assert.Equal(seed, rng.Value);
            Assert.Equal(hold == 0, queue.PalettePending);
            if (hold == 0)
            {
                Assert.True(field.Owner.Retired);
                Assert.Null(field.GraphicsSlot);
                Assert.Null(field.PaletteSlot);
                Assert.Equal(7UL, occupied);
                Assert.Equal(MagneticPolarity.Off, field.Applied);
                continue;
            }
            Assert.Equal(5, field.Delay);
            Assert.Equal(32UL, field.Fragments);
            Assert.Equal(MagneticPolarity.Up, field.Applied);
            int next = field.VisitOwner(ref occupied, 15, x, y, bank, queue, rng.NextValue, out gravity);
            Assert.Equal(hold, X2MainActorWorkPlanner.LongHandler(next));
            Assert.Equal(strength, gravity);
            Assert.Equal(seed, rng.Value);
            Assert.Equal(4, field.Delay);
        }
    }

    [CartridgeFact]
    public void OnlyLaterMagneticFragmentsStartImmediatelyAndRetainTheSlotFractionOnRelease()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        var bank = image.AsSpan(6 * 32768, 32768);
        foreach (int slot in new[] { 1, 5 })
        {
            ulong occupied = 15;
            var field = PlaceField(image, ref occupied);
            var queue = new X2GraphicsTransferQueue();
            var rng = new RNG(0x6515);
            field.VisitOwner(ref occupied, 7, 781, 928, bank, queue, rng.NextValue, out _);
            byte[] fractions = new byte[40];
            fractions[slot] = 64;
            int[] handlers = new int[40];
            var behind = new List<X2Cx4SpriteRecord>();
            int Children(bool early) => field.VisitChildren(early, ref occupied, fractions, 800, 800,
                781, 928, 26, queue, image, () => new(0x3B, 0x50, 0x28), rng.NextValue, handlers, behind);
            Assert.Equal(1, Children(false));
            Assert.Equal(8542, X2MainActorWorkPlanner.LongHandler(handlers[0]));
            if (slot == 1) occupied &= ~2UL;
            Assert.Equal(0, Children(true));
            int emission = field.VisitOwner(ref occupied, 15, 781, 928, bank, queue, rng.NextValue, out _);
            Assert.Equal(slot == 1 ? 16392 : 17216, X2MainActorWorkPlanner.LongHandler(emission));
            Assert.Equal(0xA0EB, rng.Value);
            Assert.Equal(1UL << slot, field.Fragments);
            Assert.Equal(slot == 1 ? 1 : 2, Children(false));
            if (slot == 1)
            {
                Assert.Equal(0xA0EB, rng.Value);
                Assert.Equal(1, Children(true));
            }
            Assert.Equal(2734, X2MainActorWorkPlanner.LongHandler(handlers[slot == 1 ? 0 : 1]));
            Assert.Equal(0xE2CD, rng.Value);
            Assert.Equal(((ushort)995, (ushort)960, (short)0, (short)269), field.Fragment(slot));
            Assert.Equal(64, fractions[slot]);
            Assert.Empty(behind);
            field.VisitOwner(ref occupied, 15, 781, 791, bank, queue, rng.NextValue, out _);
            Assert.Equal(1, Children(slot == 1));
            Assert.Equal(2494, X2MainActorWorkPlanner.LongHandler(handlers[0]));
            Assert.Equal(56, fractions[slot]);
            Assert.Equal(8, field.Fragment(slot).Speed);
            var sprite = Assert.Single(behind);
            Assert.Equal(new X2Cx4SpriteRecord(0x3B, 1, 0x28, 960) { X = 995, TilePage = 0x50 }.InSmallSlot(slot),
                sprite);
            for (int i = 0; i < 200 && field.Fragments != 0; i++) Children(slot == 1);
            Assert.Equal(0UL, field.Fragments);
            Assert.Equal(0UL, occupied & (1UL << slot));
            Assert.Equal(0xE2CD, rng.Value);
        }
    }

    [CartridgeFact]
    public void MagneticStageGraphicsUpdateTheirTilePageWithoutAnObjectSubmission()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        var bank = image.AsSpan(6 * 32768, 32768);
        foreach (int active in new[] { 1, 2, 3, 4, 14, 15 })
        {
            ulong occupied = 15;
            var field = PlaceField(image, ref occupied);
            var queue = new X2GraphicsTransferQueue();
            field.VisitOwner(ref occupied, 7, 781, 928, bank, queue, () => 0, out _);
            ushort mask = (ushort)(active < 4 ? 8 | ((1 << (active - 1)) - 1) : (1 << active) - 1);
            Assert.Equal(4726 + 210 * (active - 1), field.VisitGraphics(mask, 800, image, queue));
            Assert.True(queue.Transfers.IsEmpty);
            foreach (var (work, source) in new[] { (2696, 0x2BF300), (3270, 0x2BF500), (942, 0),
                (3378, 0x2BF300), (942, 0), (3270, 0x2BF500), (942, 0) })
            {
                queue = new();
                Assert.Equal(work, field.VisitGraphics(mask, 8190, image, queue));
                if (source == 0) Assert.True(queue.Transfers.IsEmpty);
                else Assert.Equal(new X2SpriteTileTransfer(128, 0x2800, source, 512),
                    Assert.Single(queue.Transfers.ToArray()));
            }
            Assert.Equal(544, field.VisitGraphics(mask, 8191, image, queue));
            Assert.True(field.GraphicsActive);
            Assert.Equal(518, field.VisitGraphics(mask, 8190, image, queue));
            Assert.False(field.GraphicsActive);
            Assert.Equal(3, field.GraphicsSlot);
            int release = field.VisitOwner(ref occupied, 7, 781, 791, bank, queue, () => 0, out _);
            Assert.Equal(2590, X2MainActorWorkPlanner.LongHandler(release));
            Assert.Null(field.GraphicsSlot);
        }
    }
}
