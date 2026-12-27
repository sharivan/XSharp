using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private BigHealthRecover SpawnPlacedX2Health(byte fraction, byte contact, int y = 184)
    {
        PrepareX2Health(out _);
        var records = new byte[8192];
        records[0x1518 + 7] = fraction;
        records[0x1518 + 0x2B] = contact;
        var objects = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);
        objects.Pool.RestoreVacantRecords(records);
        var item = engine.AddBigHealthRecover((128, y));
        Assert.True(item.TryReserveX2Health(item.ProximitySpawnOrigin));
        item.Spawn();
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        return item;
    }

    [Theory]
    [InlineData(186, 40)]
    [InlineData(40, 150)]
    public void X2RecycledFloorContactReachesSupportOnTheFirstFallVisit(byte fraction, byte settled)
    {
        // Both placements are eight pixels above a flat floor. The second
        // inherits the previous landing fraction and must still snap down.
        var item = SpawnPlacedX2Health(fraction, 4);
        TickRecoveryActor(item); // initialization
        TickRecoveryActor(item); // placed item skips upward launch
        TickRecoveryActor(item); // apex returns without a terrain check
        Assert.Equal(FixedSingle.FromSubpixels(184 * 256 + fraction + 55), item.Origin.Y);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        TickRecoveryActor(item);
        var landing = new Vector(128, FixedSingle.FromSubpixels(185 * 256 + settled));
        Assert.Equal(landing, item.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(55), item.Velocity.Y);
        Assert.Equal(BigHealthRecoverState.DROPPING, item.State);
        for (int i = 0; i < 3; i++)
        {
            TickRecoveryActor(item);
            Assert.Equal(landing, item.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(55), item.Velocity.Y);
            Assert.Equal(BigHealthRecoverState.IDLE, item.State);
            Assert.Equal(i, item.CurrentAnimation.CurrentFrame);
        }
    }

    [Fact]
    public void X2FreshFallWaitsForTwoFloorProbesAndRetainsSupportOnRetirement()
    {
        var item = SpawnPlacedX2Health(186, 0);
        for (int visit = 1; visit <= 5; visit++)
            TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(185 * 256 + 150), item.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(110), item.Velocity.Y);
        for (int visit = 6; visit <= 8; visit++)
            TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(185 * 256 + 23), item.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(220), item.Velocity.Y);
        Assert.Equal(BigHealthRecoverState.IDLE, item.State);

        engine.Camera.SetOrigin(128, 128 + 250, false);
        TickRecoveryActor(item);
        Assert.True(item.KilledOnOffscreen);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        Assert.Equal(16, pool.FreeCount);
        Assert.Equal(23, pool.VacantRecord(0)[7]);
        Assert.Equal(4, pool.VacantRecord(0)[0x2B] & 4);
    }

    [Fact]
    public void X2PreviousSupportSelectsTheLandingPassBeforeRecheckingAnEmptyTile()
    {
        var item = SpawnPlacedX2Health(0, 4, y: 176);
        for (int visit = 1; visit <= 4; visit++)
            TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(176 * 256 + 110), item.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(55), item.Velocity.Y);
        TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(176 * 256 + 110), item.Origin.Y);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(176 * 256 + 165), item.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(55), item.Velocity.Y);
    }

    [Fact]
    public void X2RetainedCeilingSkipsOneIntegrationAndTheDrawBeforeFalling()
    {
        var item = SpawnPlacedX2Health(17, 8);
        for (int visit = 1; visit <= 3; visit++)
            TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(184 * 256 + 17), item.Origin.Y);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        Assert.False(item.Visible);
        TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(184 * 256 + 72), item.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(55), item.Velocity.Y);
        Assert.True(item.Visible);
        item.Kill();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        Assert.Equal(0, pool.VacantRecord(0)[0x2B] & 8);
    }

    [Fact]
    public void X2RisingDropClearsTheFormerItemsSupportBeforeItsSlotIsReused()
    {
        PrepareX2Health(out _);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        var records = new byte[8192];
        records[0x1518 + 0x2B] = 4;
        pool.RestoreVacantRecords(records);
        Item.DropX2Health(engine, (128, 144), large: false);
        var item = Assert.Single(engine.Entities.OfType<SmallHealthRecover>());
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        for (int visit = 1; visit <= 3; visit++)
            TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(-702), item.Velocity.Y);
        item.Kill();
        Assert.Equal(0, pool.VacantRecord(0)[0x2B] & 4);
    }
}
