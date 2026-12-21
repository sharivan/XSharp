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
    public void FrameWorkMapCellsMatchWorldLookupAcrossBlockAndSceneBoundaries()
    {
        StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        var layout = engine.World.ForegroundLayout;
        foreach (int row in new[] { 0, 1, 2, 15, 16, 17, layout.MapRowCount - 1 })
        foreach (int col in new[] { 0, 1, 2, 15, 16, 17, layout.MapColCount - 1 })
            if (row < layout.MapRowCount && col < layout.MapColCount)
                layout.AddMap(Functions.GetMapLeftTop(row, col), CollisionData.SOLID);

        for (int row = 0; row < layout.MapRowCount; row++)
        for (int col = 0; col < layout.MapColCount; col++)
            Assert.Same(layout.GetMapFrom(Functions.GetMapLeftTop(row, col)), layout.GetMapAtCell(row, col));

        Assert.Null(layout.GetMapAtCell(-1, 0));
        Assert.Null(layout.GetMapAtCell(0, layout.MapColCount));
        var corner = Functions.GetMapLeftTop(1, 0);
        Assert.NotNull(layout.GetMapAtCell(1, 0));
        layout.SetMapLocal(corner, null);
        Assert.Null(layout.GetMapAtCell(1, 0));
    }

    [Fact]
    public void FrameWorkWallAndWaterQueriesLeaveFloorPlacementsUntouched()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        var box = new Box(64, 320 + Consts.WORLD_OFFSET.Y - 16, 16, 16);
        var collider = new SpriteCollider(player, box, useCollisionPlacements: true);
        var floor = (LanderCollisionChecker)typeof(SpriteCollider)
            .GetField("downCollisionChecker", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(collider)!;
        _ = collider.BlockedRight;
        _ = collider.BlockedUp;
        _ = collider.Underwater;
        Assert.Empty(floor.Placements);
        Assert.Equal(RightTriangle.EMPTY, collider.LandedSlope);
        Assert.True(collider.Landed);
        int count = floor.Placements.Count();
        Assert.True(count > 0);
        Assert.True(collider.LandedOnBlock);
        Assert.Equal(count, floor.Placements.Count());
        collider.Box = box + new Vector(0, -32);
        Assert.Empty(floor.Placements);
        Assert.False(collider.Landed);
        collider.Box = box;
        Assert.True(collider.Landed);
        Assert.Equal(count, floor.Placements.Count());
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
