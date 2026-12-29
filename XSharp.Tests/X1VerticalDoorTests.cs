using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X1VerticalDoor PlaceX1VerticalDoor(Vector origin, byte parameter, ushort link)
    {
        var door = engine.Entities.Create<X1VerticalDoor>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        door.Parameter = parameter;
        door.EventLink = link;
        door.Place(respawnable: false);
        return door;
    }

    [Fact]
    public void X1VerticalDoorSharesTheBankAndWaitsForTheColumnAfterAllocationFails()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var door = PlaceX1VerticalDoor((312, 135), 8, 0xFBB5);
        var scan = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16);
        for (int i = 0; i < 16; i++)
            Assert.True(slots.Pool.TryAllocate(1000 + i, out _));
        scan.OnCameraUpdated();
        engine.Camera.SetOrigin(160, 128, false);
        scan.OnCameraUpdated();
        Assert.False(door.Spawning);
        slots.Pool.Release(1001, (0, FixedSingle.FromSubpixels(71)));
        scan.OnCameraUpdated();
        Assert.False(door.Spawning);
        engine.Camera.SetOrigin(128, 128, false);
        scan.OnCameraUpdated();
        engine.Camera.SetOrigin(160, 128, false);
        scan.OnCameraUpdated();
        Assert.True(door.Spawning);
        Assert.Equal(0x1658, door.CameraEventSlotAddress);
        Assert.Equal(FixedSingle.FromPixelsAndSubPixels(135, 71), door.Origin.Y);
        engine.CompleteGameplaySpawns();
        Assert.False(door.AdmitsContact);
        Assert.Equal(0, slots.Pool.ReadRetainedByte(door.Index, 0x12));
        TickRecoveryActor(door);
        Assert.True(door.AdmitsContact);
        Assert.Equal(4, slots.Pool.ReadRetainedByte(door.Index, 0x12));
        engine.Camera.SetOrigin(504, 128, false);
        TickRecoveryActor(door);
        Assert.True(door.AdmitsContact); // exactly 64 pixels behind the camera
        engine.Camera.SetOrigin(505, 128, false);
        TickRecoveryActor(door);
        Assert.True(door.KilledOnOffscreen);
        Assert.False(door.AdmitsContact);
        Assert.Equal(0, door.CameraEventSlotAddress);
        Assert.Equal(4, slots.Pool.VacantRecord(1)[0x12]);
    }

    [Theory]
    [InlineData(509, true, false)]
    [InlineData(510, true, true)]
    [InlineData(556, false, false)]
    public void X1VerticalDoorImportsOnlyAUniquePendingOrClosedPlacement(int update, bool admitted, bool ready)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var door = PlaceX1VerticalDoor((7416, 391), 8, 0xFBB5);
        const int address = 0x1688;
        var clip = X1PortReplay.Join(("penguin-stage-ending", 838));
        var row = clip.AsSpan(update * 8192, 8192).ToArray();
        Assert.Equal(7, row[address + 10]);

        row[address + 12] ^= 1;
        X1DropImport.Restore(engine, row, SpawnImportedActor);
        Assert.False(door.Alive);
        row[address + 12] ^= 1;
        row.AsSpan(address, 48).CopyTo(row.AsSpan(address + 48));
        X1DropImport.Restore(engine, row, SpawnImportedActor);
        Assert.False(door.Alive);
        row.AsSpan(address + 48, 48).Clear();

        X1DropImport.Restore(engine, row, SpawnImportedActor);
        Assert.Equal(admitted, door.Alive);
        Assert.Equal(ready, door.AdmitsContact);
        Assert.Equal(admitted ? address : 0, door.CameraEventSlotAddress);
        if (!admitted) return;
        Assert.Equal(row[address + 1], (byte)door.Phase);
        engine.Camera.SetOrigin(7272, 384, false);
        TickRecoveryActor(door);
        Assert.True(door.AdmitsContact);
    }
}
