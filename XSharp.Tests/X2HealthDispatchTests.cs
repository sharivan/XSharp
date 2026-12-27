using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(29249, 0x5697, 51, 0, -55)]
    [InlineData(18932, 0xDDD1, 71, 5880, 317)]
    public void X2ScriverDropKeepsTheReleasedHealthOrDoorWordsUntilLaunch(
        ushort seed, ushort draw, byte fraction, short oldX, short oldY)
    {
        // The two $08:DFFD calls from the same enemy slot both choose small
        // health. The second allocation follows a closed vertical door.
        PrepareX2Health(out _);
        var records = new byte[8192];
        var slot = records.AsSpan(0x1518, 48);
        slot[7] = fraction;
        BinaryPrimitives.WriteInt16LittleEndian(slot[26..], oldX);
        BinaryPrimitives.WriteInt16LittleEndian(slot[28..], oldY);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        pool.RestoreVacantRecords(records);
        engine.RNG.UpdateSeed(seed);
        Assert.Equal(1, X2RowFourDrop.Spawn(engine, (138.5, 142.5)));
        Assert.Equal(draw, engine.RNG.Value);
        var item = Assert.Single(engine.Entities.OfType<SmallHealthRecover>());
        Assert.Equal(0x1518, item.CameraEventSlotAddress);
        var initial = new Vector(138, FixedSingle.FromSubpixels(142 * 256 + fraction));
        var retained = new Vector(FixedSingle.FromSubpixels(oldX), FixedSingle.FromSubpixels(-oldY));
        Assert.Equal(initial, item.Origin);
        Assert.Equal(retained, item.Velocity);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        TickRecoveryActor(item);
        Assert.Equal(initial, item.Origin);
        Assert.Equal(retained, item.Velocity);
        TickRecoveryActor(item);
        Assert.Equal(initial, item.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-757)), item.Velocity);
    }

    [Fact]
    public void X2HealthImportMatchesSizeColumnAndMapCellAtTheOccupiedSlot()
    {
        PrepareX2Health(out _);
        var match = engine.AddBigHealthRecover((128, 184));
        var otherSize = engine.AddSmallHealthRecover((128, 184));
        var otherColumn = engine.AddBigHealthRecover((129, 184));
        var otherCell = engine.AddBigHealthRecover((128, 192));
        var records = SupportedX2HealthSlot();
        records.AsSpan(0x1518, 48).CopyTo(records.AsSpan(0x1578, 48));
        records.AsSpan(0x1518, 48).Clear();
        X2HealthImport.Restore(engine, records, SpawnImportedActor);
        Assert.True(match.Alive);
        Assert.Equal(0x1578, match.CameraEventSlotAddress);
        Assert.Equal(new Vector(128, FixedSingle.FromSubpixels(185 * 256 + 51)), match.Origin);
        Assert.False(otherSize.Alive || otherColumn.Alive || otherCell.Alive);
        Assert.False(otherSize.Spawning || otherColumn.Spawning || otherCell.Spawning);

        // $00:D813 retains an origin exactly 64 pixels above the camera.
        var camera = engine.Camera;
        camera.SetOrigin(128, 128 + 249 - camera.Top.Floor(), false);
        Assert.Equal(249, camera.Top.Floor());
        TickRecoveryActor(match);
        Assert.False(match.MarkedToRemove);
        camera.SetOrigin(128, camera.Origin.Y.Floor() + 1, false);
        TickRecoveryActor(match);
        Assert.True(match.MarkedToRemove && match.KilledOnOffscreen);
        Assert.Equal(0, match.CameraEventSlotAddress);
    }
}
