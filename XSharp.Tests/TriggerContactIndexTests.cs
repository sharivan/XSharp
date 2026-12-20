using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void TriggerContactIndexReleasesOverlappingVolumesInSlotOrderEvenWhenAnExitDisablesAnother()
    {
        var (player, first) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Activators = "OtherSprites" });
        var second = SpawnTestController<TriggerMultiple>();
        var third = SpawnTestController<TriggerMultiple>();
        var actor = CreateOccupant(92);
        var signals = new List<BaseTrigger>();
        foreach (var volume in new[] { third, second, first })
        {
            volume.Activators = TriggerActivators.OtherSprites;
            volume.Origin = first.Origin;
            volume.Hitbox = first.Hitbox;
            volume.UpdatePartition(true);
            volume.OnEndTouchAll += (source, activator) =>
            {
                Assert.Same(actor, activator);
                signals.Add(source);
                if (source == first) second.Disable();
            };
            StepVolume(volume, player);
            Assert.True(volume.IsTouching(actor));
        }
        actor.Kill();
        FinishRemoval(actor);
        Assert.Equal(new BaseTrigger[] { first, third }, signals);
        Assert.Empty(second.TouchingEntities);
    }

    [Fact]
    public void TriggerContactIndexDropsDisabledAndRemovedVolumesBeforeSlotReuse()
    {
        var (player, first) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Activators = "OtherSprites" });
        var actor = CreateOccupant(92);
        StepVolume(first, player);
        Assert.True(first.IsTouching(actor));
        first.Disable();
        first.Enable();
        StepVolume(first, player);
        Assert.True(first.IsTouching(actor));
        int slot = first.Index;
        first.Kill();
        FinishRemoval(first);
        var other = CreateOccupant(180);
        Assert.Equal(slot, other.Index);
        actor.Kill();
        FinishRemoval(actor);
        Assert.True(other.Alive);
    }

    [Fact]
    public void TriggerContactIndexRemovalCostDoesNotAllocateAnEnumeratorForEveryActor()
    {
        PrepareEventSpawning();
        var remove = typeof(BaseEngine).GetMethod("RemoveEntity", BindingFlags.NonPublic | BindingFlags.Instance)!
            .CreateDelegate<Action<Entity, bool>>(engine);
        var actors = Enumerable.Range(0, 32).Select(_ => CreateOccupant(180)).ToArray();
        var active = Get<EntitySet<Entity>>("aliveEntities");
        foreach (var actor in actors)
        {
            actor.Respawnable = true;
            actor.CheckTouchingEntities = false;
            active.Add(actor);
            remove(actor, false);
            actor.Alive = true;
            actor.Dead = false;
            active.Add(actor);
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        foreach (var actor in actors) remove(actor, false);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(0, allocated);
    }
}

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void TriggerContactIndexRestoresBothDirectionsBeforeFirstContactPass()
    {
        var first = OutputEntity<TriggerMultiple>("first");
        var actor = OutputEntity<TriggerMultiple>("actor");
        var last = OutputEntity<TriggerMultiple>("last");
        // Simulate an old snapshot that also retained a fourth, already freed slot.
        var removed = OutputEntity<TriggerMultiple>("removed");
        first.touchingEntities.Add(removed);
        engine.Entities.Remove(removed);
        first.touchingEntities.Add(actor);
        last.touchingEntities.Add(actor);
        int[] ids = [first.Index, actor.Index, last.Index];
        using var state = new MemoryStream();
        using (var writer = new EngineBinarySerializer(state)) engine.Entities.Serialize(writer);
        using var copy = new MemoryStream(state.ToArray());
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        var restored = ids.Select(i => Assert.IsType<TriggerMultiple>(engine.Entities[i])).ToArray();
        Assert.Equal(1, restored[0].touchingEntities.Count);
        var signals = new List<BaseTrigger>();
        foreach (var volume in new[] { restored[0], restored[2] })
            volume.OnEndTouchAll += (source, _) => signals.Add(source);
        Set("aliveEntities", new EntitySet<Entity>(restored));
        typeof(BaseEngine).GetMethod("RemoveEntity", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, [restored[1], false]);
        Assert.Equal(new BaseTrigger[] { restored[0], restored[2] }, signals);
    }
}
