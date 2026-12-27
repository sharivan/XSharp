using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1GeneratorTombotUsesTheFirstEnemyRecordAndItsOwnViewportPass(bool reuseEarlierSlot)
    {
        var igloo = PrepareIglooGenerator();
        engine.UseOriginalObjectSlots = true;
        igloo.SpawnOnCameraColumn = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15);
        if (reuseEarlierSlot)
            Assert.True(slots.Pool.TryAllocate(9000, out _));
        Assert.True(slots.TryReserveUntilDeath(igloo, out var source));
        igloo.CameraEventSlotAddress = source.Address;
        if (reuseEarlierSlot)
            slots.Pool.Release(9000, Vector.NULL_VECTOR);

        // $87:E422 replaces only the integer words. The slot that was
        // already visited waits until the next enemy dispatcher.
        int index = reuseEarlierSlot ? 0 : 1;
        int address = 0x0E68 + index * 64;
        var ram = new byte[8192];
        ram[address + 4] = 32;
        ram[address + 7] = 64;
        slots.Pool.RestoreVacantRecords(ram);
        igloo.Origin = (544.25, 100.5);
        var body = igloo.SpawnTombot().Target;
        Assert.Equal((ushort)address, body.CameraEventSlotAddress);
        Assert.Equal(!reuseEarlierSlot, body.InitializeInCurrentUpdate);
        Assert.Same(igloo, body.Igloo);
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(new Vector(544.125, 138.25), body.Origin);
        Assert.True(body.MarkedToRemove);
        Assert.True(slots.Pool.IsVacant(index));
        Assert.Equal(14, slots.Pool.FreeCount);
        Assert.True(slots.Pool.TryAllocateAt(9001, index, out _));
        Assert.Equal(0x123A, slots.Pool.ReadRetainedWord(9001, 0x0A));
        Assert.Equal(0x29, slots.Pool.ReadRetainedByte(9001, 0x11));
        Assert.Equal(0x1006, slots.Pool.ReadRetainedWord(9001, 0x12));
        Assert.Equal(0xCE75, slots.Pool.ReadRetainedWord(9001, 0x14));
        Assert.Equal(0x8064, slots.Pool.ReadRetainedWord(9001, 0x16));
        Assert.Equal(0x0100, slots.Pool.ReadRetainedWord(9001, 0x1C));
        Assert.Equal(0xD16A, slots.Pool.ReadRetainedWord(9001, 0x20));
        Assert.Equal(544, slots.Pool.ReadRetainedWord(9001, 0x22));
        Assert.Equal(138, slots.Pool.ReadRetainedWord(9001, 0x24));
        Assert.Equal(544, slots.Pool.ReadRetainedWord(9001, 0x3C));
    }

    [Fact]
    public void X1GeneratorDoesNotQueueAnUnnumberedTombotWhenTheEnemyPoolIsFull()
    {
        var igloo = PrepareIglooGenerator();
        engine.UseOriginalObjectSlots = true;
        igloo.SpawnOnCameraColumn = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15);
        for (int i = 0; i < 15; i++)
            Assert.True(slots.Pool.TryAllocate(9000 + i, out _));
        Assert.Null(igloo.SpawnTombot());
        Assert.Empty(engine.Entities.OfType<Tombot>());
    }

    [Fact]
    public void X1TombotDustAndLoadInheritFractionsAndReleaseTheirFinalMotion()
    {
        PrepareIglooGenerator();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        // Keep the three dust births queued, so the first fragment occupies
        // index 3. Seed it with the fractions from ride 179, before gravity.
        ram[0x1928 + 4] = 128;
        ram[0x1928 + 7] = 17;
        ram[0x1988 + 4] = 128;
        ram[0x1988 + 7] = 81;
        ram[0x1928 + 0x1F] = ram[0x1988 + 0x1F] = 0xBE;
        pool.RestoreVacantRecords(ram);
        Tombot body = engine.Entities.Create<Tombot>(new
        {
            Origin = new Vector(100, 100), ImmediateTakeoff = true, Direction = Direction.RIGHT
        });
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        for (int i = 0; i < 62; i++)
            TickTombotActor(body);
        Assert.Equal(26, pool.FreeCount);

        var dust = engine.Entities.OfType<TombotTakeoffDust>().Single(e => e.NativeSlot == 0);
        dust.NotifySpawn();
        dust.PostSpawn();
        Assert.Equal(new Vector(0.5, FixedSingle.FromSubpixels(17)), dust.Origin - dust.Origin.RoundToFloor());
        Assert.Equal(Vector.NULL_VECTOR, dust.Velocity);
        for (int i = 0; i < 24; i++)
            TickTombotActor(dust);
        Assert.False(dust.MarkedToRemove);
        TickTombotActor(dust);
        Assert.True(dust.MarkedToRemove);
        Assert.True(pool.TryAllocateAt(9000, 0, out var afterDust));
        Assert.Equal(new Vector(0.5, FixedSingle.FromSubpixels(81)), afterDust.ApplyFractions(Vector.NULL_VECTOR));
        Assert.Equal(0x180, pool.ReadRetainedWord(9000, 0x1C));
        Assert.Equal(0x0031, pool.ReadRetainedWord(9000, 0x0A));
        Assert.Equal(0x74, pool.ReadRetainedByte(9000, 0x11));
        Assert.Equal(0x0200, pool.ReadRetainedWord(9000, 0x12));
        Assert.Equal(0xAE52, pool.ReadRetainedWord(9000, 0x14));
        Assert.Equal(0x9F17, pool.ReadRetainedWord(9000, 0x16));
        Assert.Equal(0x0010, pool.ReadRetainedWord(9000, 0x1E));

        var load = engine.Entities.OfType<TombotLoad>().Single(e => e.Fragment == X1TombotEffectKind.FrontFragment);
        Assert.Equal(3, load.NativeSlot);
        var start = load.Origin;
        Assert.Equal(new Vector(0.5, FixedSingle.FromSubpixels(81)), start - start.RoundToFloor());
        var camera = engine.Camera;
        camera.SetOrigin(camera.Origin + (0, start.Y.Floor() - 220 - camera.Top), false);
        load.NotifySpawn();
        load.PostSpawn();
        Assert.False(load.Visible);
        Assert.Equal(start.Y + FixedSingle.FromSubpixels(48), load.Origin.Y);
        for (int i = 1; i < 13; i++)
        {
            TickTombotActor(load);
            Assert.Equal((i & 1) == 1, load.Visible);
            Assert.False(load.MarkedToRemove);
        }
        // Visit 14 reaches camera Y + 240 and immediately retires.
        TickTombotActor(load);
        Assert.True(load.MarkedToRemove);
        Assert.True(pool.TryAllocateAt(9001, 3, out var afterLoad));
        Assert.Equal(new Vector(0.5, FixedSingle.FromSubpixels(1)), afterLoad.ApplyFractions(Vector.NULL_VECTOR));
        Assert.Equal(unchecked((ushort)-0x2A0), pool.ReadRetainedWord(9001, 0x1C));
        Assert.Equal(0x0130, pool.ReadRetainedWord(9001, 0x0A));
        Assert.Equal(0x79, pool.ReadRetainedByte(9001, 0x11));
        Assert.Equal(0x0206, pool.ReadRetainedWord(9001, 0x12));
        Assert.Equal(0xCEDE, pool.ReadRetainedWord(9001, 0x14));
        Assert.Equal(0x9664, pool.ReadRetainedWord(9001, 0x16));
        // Dust clears the gravity word, fragments only write the low byte.
        Assert.Equal(0xBE30, pool.ReadRetainedWord(9001, 0x1E));
    }
}
