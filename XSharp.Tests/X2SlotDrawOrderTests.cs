using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SlotDrawOrderTests
{
    private sealed class Actor(byte queue = 4, int? submission = null) : Sprite
    {
        protected override byte? OriginalObjectQueue => queue;
        protected override int? ObjectSubmissionIndex => submission;
    }

    [Fact]
    public void ReusingAnEarlierRecordWinsWithinTheSameQueueAndPool()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX2(12, 1, levelTest: true);
        foreach (var pool in X2SceneMemory.Pools.Where(p => p.Start >= 0x0D18))
        {
            var first = new Actor { CameraEventSlotAddress = (ushort)pool.Start };
            var middle = new Actor { CameraEventSlotAddress = (ushort)(pool.Start + pool.Stride) };
            var last = new Actor { CameraEventSlotAddress = (ushort)(pool.End - pool.Stride) };
            Assert.Equal(-1, first.GetSpawnPriority([last, middle]));
            Assert.Equal(1, middle.GetSpawnPriority([last, first]));
            Assert.Equal(0, last.GetSpawnPriority([middle, first]));
            Assert.Equal(0, new Actor(6) { CameraEventSlotAddress = first.CameraEventSlotAddress }.GetSpawnPriority([last]));
            Assert.Equal(-1, new Actor(2) { CameraEventSlotAddress = last.CameraEventSlotAddress }.GetSpawnPriority([first]));
            var explicitFirst = new Actor(submission: 4) { CameraEventSlotAddress = first.CameraEventSlotAddress };
            var explicitLast = new Actor(submission: 2) { CameraEventSlotAddress = last.CameraEventSlotAddress };
            Assert.Equal(0, explicitFirst.GetSpawnPriority([explicitLast]));
        }
        // Do not compare raw addresses across dispatchers or for a custom actor.
        var enemy = new Actor { CameraEventSlotAddress = 0x0D18 };
        Assert.Equal(0, enemy.GetSpawnPriority([new Actor { CameraEventSlotAddress = 0x1818 }]));
        Assert.Equal(0, enemy.GetSpawnPriority([new Actor { CameraEventSlotAddress = 0x0D19 }]));
        Assert.Equal(0, new Actor().GetSpawnPriority([enemy]));
    }
}
