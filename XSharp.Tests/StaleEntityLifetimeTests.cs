using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void StaleEntityLifetimeFactoryRestoreBindsTheCameraToTheCurrentInstance()
    {
        PrepareEventSpawning();
        var original = engine.Camera;
        var handle = engine.Entities.GetReferenceTo(original);
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        engine.Entities.Serialize(serializer);
        bytes.Position = 0;
        engine.Entities.Deserialize(serializer);
        serializer.Resolve();

        var restored = Assert.IsType<Camera>(engine.Entities[original.Index]);
        Assert.NotSame(original, restored);
        Assert.Same(restored, engine.Camera);
        Assert.Null(handle.Target);
    }

    [Theory]
    [InlineData(false, "kill")]
    [InlineData(true, "kill")]
    [InlineData(false, "remove")]
    [InlineData(true, "remove")]
    [InlineData(false, "spawn")]
    [InlineData(true, "spawn")]
    [InlineData(false, "lookup")]
    [InlineData(true, "lookup")]
    [InlineData(false, "retained")]
    [InlineData(true, "retained")]
    public void StaleEntityLifetimeCannotRemoveCurrentSlotOwnerAfterClearOrRestore(bool restore, string operation)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        ColumnPlacementProbe SpawnOwner()
        {
            var controller = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8);
            var actor = engine.Entities.Create<ColumnPlacementProbe>().Target;
            Assert.True(controller.TryReserveUntilDeath(actor, out var slot));
            actor.CameraEventSlotAddress = slot.Address;
            actor.Spawn();
            engine.CompleteGameplaySpawns();
            return actor;
        }

        // Keep a raw object, as a delayed callback can do even after its
        // original EntityReference has been invalidated by a level change.
        var previous = SpawnOwner();
        int index = previous.Index;
        var oldHandle = engine.Entities.GetReferenceTo(previous);
        if (restore)
        {
            using var bytes = new MemoryStream();
            using var serializer = new EngineBinarySerializer(bytes);
            engine.Entities.Serialize(serializer);
            bytes.Position = 0;
            engine.Entities.Deserialize(serializer);
            serializer.Resolve();
        }
        else
        {
            Set("freezingSpriteExceptions", new EntitySet<Sprite>());
            typeof(BaseEngine).GetMethod("ClearEntities", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
            Set("camera", engine.Entities.Create<Camera>());
            SpawnOwner();
        }

        var current = Assert.IsType<ColumnPlacementProbe>(engine.Entities[index]);
        Assert.NotSame(previous, current);
        Assert.True(current.Alive);
        var pool = Assert.Single(engine.Entities.OfType<SnesObjectPoolController>()).Pool;
        Assert.True(pool.TryGetOwnedSlot(index, out var reserved));
        Assert.Equal(0x1428, reserved.Address);

        switch (operation)
        {
            case "kill":
                previous.Kill();
                DrainCancelledSpawns();
                break;
            case "remove":
                engine.Entities.Remove(previous);
                break;
            case "lookup":
                Assert.Null(engine.Entities.GetReferenceTo((Entity)previous));
                Assert.Null(engine.Entities.GetReferenceTo(previous)?.Target);
                Assert.Same(current, engine.Entities.GetReferenceTo(index).Target);
                break;
            case "retained":
                Assert.Null(oldHandle.Target);
                break;
            case "spawn":
                previous.Spawn();
                Assert.False(previous.Spawning);
                Assert.DoesNotContain(current, (IEnumerable<Entity>)engine.spawnedEntities);
                break;
        }
        Assert.Same(current, engine.Entities[index]);
        Assert.True(current.Alive && !current.MarkedToRemove);
        Assert.True(pool.TryGetOwnedSlot(index, out var retained));
        Assert.Equal(reserved, retained);

        current.Kill();
        DrainCancelledSpawns();
        Assert.Null(engine.Entities[index]);
        Assert.Equal(8, pool.FreeCount);
        Assert.False(pool.TryGetOwnedSlot(index, out _));
    }
}
