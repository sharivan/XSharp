using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void SpawnCallbacksCanQueueBothEarlierAndLaterSlotsExactlyOnce()
    {
        Set("aliveEntities", new EntitySet<Entity>());
        engine.spawnedEntities.Clear();
        var earlier = engine.Entities.Create<LogicalTimer>().Target;
        var parent = engine.Entities.Create<LogicalTimer>().Target;
        var later = engine.Entities.Create<LogicalTimer>().Target;
        Assert.True(earlier.Index < parent.Index && parent.Index < later.Index);
        var notifications = new List<int>();
        earlier.SpawnEvent += e => notifications.Add(e.Index);
        later.SpawnEvent += e => notifications.Add(e.Index);
        parent.SpawnEvent += e =>
        {
            notifications.Add(e.Index);
            earlier.Spawn();
            later.Spawn();
        };

        parent.Spawn();
        engine.CompleteGameplaySpawns();
        engine.CompleteGameplaySpawns();
        Assert.Equal([parent.Index, later.Index, earlier.Index], notifications);
        foreach (var entity in new[] { earlier, parent, later })
        {
            Assert.True(entity.Alive);
            Assert.False(entity.Spawning);
        }
        Assert.Empty(engine.spawnedEntities);
    }
}
