using System.Buffers.Binary;
using XSharp.Engine.Collision;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 3, 0xFA06, 0, 0, 0x24)]
    [InlineData(true, 67, 0x0600, 4, (int)CollisionData.SOLID, 0)]
    public void X1SlotTerrainRetainsTheLastSignedPickupSample(
        bool supported, int ticks, int offsets, int contact, int below, int airborne)
    {
        var drop = DropIntroAmmo(supported, out _, out var slots);
        var pool = slots.Pool;
        pool.WriteRetainedWord(drop.Index, 0x29, 0xFC04);
        pool.WriteRetainedWord(drop.Index, 0x2C, 0x107D);
        engine.spawnedEntities.Remove(drop);
        FinishSpawn(drop);
        TickRecoveryActor(drop);
        TickRecoveryActor(drop);
        // Admission and launch perform no terrain query.
        Assert.Equal(0xFC04, pool.ReadRetainedWord(drop.Index, 0x29));
        for (int i = 2; i < ticks; ++i)
            TickRecoveryActor(drop);
        Assert.Equal(offsets, pool.ReadRetainedWord(drop.Index, 0x29));
        slots.ReleaseSlot(drop, drop.Origin);
        var record = pool.VacantRecord(0);
        Assert.Equal(offsets, BinaryPrimitives.ReadUInt16LittleEndian(record[0x29..]));
        Assert.Equal(contact, record[0x2B]);
        Assert.Equal(0x7D, record[0x2C]);
        Assert.Equal(0x10, record[0x2D]); // No horizontal displacement.
        Assert.Equal(below, record[0x2E]);
        Assert.Equal(airborne, record[0x2F]);
    }

    [Fact]
    public void X1SlotTerrainRetainsTheCenterFloorProbeForHeartTanks()
    {
        var (heart, _, slots) = SpawnX1Heart();
        for (int tick = 0; tick < 6; ++tick)
            TickRecoveryActor(heart);
        slots.ReleaseSlot(heart, heart.Origin);
        var record = slots.Pool.VacantRecord(0);
        Assert.Equal(0x0800, BinaryPrimitives.ReadUInt16LittleEndian(record[0x29..]));
        Assert.Equal(4, record[0x2B]);
        Assert.Equal((byte)CollisionData.SOLID, record[0x2E]);
        Assert.Equal(0, record[0x2F]);
    }
}
