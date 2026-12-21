using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void FrameWorkBindsNamedSourcesOnceAndSeesRenamesOnNextPass()
    {
        var sources = Enumerable.Range(0, 14).Select(i => OutputEntity<LogicalTimer>($"timer{i}")).ToArray();
        var target = OutputEntity<LogicalTimer>("counter");
        int checks = 0;
        var outputs = new EntityOutputSystem(engine, () => 0, _ => { checks++; return true; });
        outputs.Configure(sources.Select((_, i) => new LevelOutputConnection(Guid.NewGuid(),
            $"TIMER{i}", "OnTimer", "counter", "Increment", "1")));
        outputs.Bind();
        checks = 0;
        outputs.Bind();
        Assert.InRange(checks, 0, 3 * engine.Entities.Count);

        sources[0].TargetName = "removed";
        var replacement = OutputEntity<LogicalTimer>("Timer0");
        var duplicate = OutputEntity<LogicalTimer>("TIMER0");
        outputs.Bind();
        sources[0].FireTimer();
        replacement.FireTimer();
        duplicate.FireTimer();
        outputs.Drain();
        Assert.Equal(2, target.TickCounter);
        outputs.Unbind();
    }

    [Fact]
    public void FrameWorkFloorQueriesDoNotScanWallsOrWaterUntilRequested()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        var collider = player.WorldCollider;
        bool Computed(string direction) => (bool)typeof(SpriteCollider)
            .GetField(direction + "MaskComputed", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(collider)!;
        Assert.True(collider.Landed);
        foreach (string direction in new[] { "left", "right", "up", "inner" })
            Assert.False(Computed(direction));
        Assert.False(collider.BlockedLeft);
        Assert.True(Computed("left"));
        Assert.False(collider.Underwater);
        Assert.True(Computed("inner"));
        collider.Box = new Box(64, 320, 16, 16);
        Assert.False(Computed("inner"));
        Assert.NotEqual(CollisionFlags.NONE, collider.InnerMaskFlags);
        collider.Box = new Box(64, 320 + Consts.WORLD_OFFSET.Y - 16, 16, 16);
        Assert.Equal(CollisionFlags.NONE, collider.InnerMaskFlags);
        Assert.True(collider.Landed);

        engine.World.ForegroundLayout.AddMap((128, 160), CollisionData.WATER);
        collider.Box = new Box(130, 161, 8, 8);
        Assert.True(collider.Underwater);
        collider.Box = new Box(130, 97, 8, 8);
        Assert.False(collider.Underwater);
    }
}
