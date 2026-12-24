using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OffscreenRemovalReleasesTransientShotAndReusesFactoryIndex(bool originalSlots)
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        Floor();
        engine.UseOriginalObjectSlots = originalSlots;
        var pool = originalSlots ? SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool : null;
        int baseline = engine.Entities.Count;
        int? firstIndex = null;

        // Cross the display boundary during motion, then reuse the same index
        // for a shot that starts outside the display window.
        foreach (int x in new[] { 284, 288 })
        {
            Assert.True(RoadAttackerShot.Emit(engine.Camera.LeftTop + (x - 24, 112), Direction.RIGHT));
            var shot = Assert.Single(engine.Entities.OfType<RoadAttackerShot>());
            firstIndex ??= shot.Index;
            Assert.Equal(firstIndex.Value, shot.Index);
            Assert.False(shot.SpawnOnNear || shot.Respawnable);
            if (pool != null) Assert.Equal(7, pool.FreeCount);
            engine.CompleteGameplaySpawns();
            if (x == 284)
            {
                Assert.True(shot.Alive && !shot.MarkedToRemove);
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
                shot.PreThink();
                shot.DoFrame();
            }
            Assert.Equal(engine.Camera.LeftTop + (288, 100), shot.Origin);
            Assert.True(shot.MarkedToRemove && shot.KilledOnOffscreen);
            if (pool != null) Assert.Equal(8, pool.FreeCount);
            DrainCancelledSpawns();
            Assert.DoesNotContain(shot, Get<List<Sprite>[]>("sprites")[shot.Layer]);
            Assert.Equal(baseline, engine.Entities.Count);
            Assert.Equal(-1, shot.Index);
            Assert.Empty(engine.Entities.OfType<RoadAttackerShot>());
        }
    }

    private ColumnPlacementProbe CreateOffscreenProbe(Vector home)
    {
        return engine.Entities.Create<ColumnPlacementProbe>(new
        {
            Origin = home,
            KillOnOffscreen = true,
            MinimumIntervalToKillOnOffScreen = 0
        }).Target;
    }

    private void RetireOffscreenProbe(ColumnPlacementProbe actor)
    {
        engine.CompleteGameplaySpawns();
        Assert.True(actor.Alive);
        actor.Origin = (1000, 128);
        actor.PreThink();
        actor.DoFrame();
        Assert.True(actor.MarkedToRemove && actor.KilledOnOffscreen);
        DrainCancelledSpawns();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OffscreenRemovalDiscardsExplicitOriginWithoutAnActivePlacement(bool unplace)
    {
        PrepareEventSpawning();
        var actor = CreateOffscreenProbe((200, 128));
        if (unplace)
        {
            actor.Place();
            actor.Unplace();
        }
        int index = actor.Index;
        int count = engine.Entities.Count;
        Assert.False(actor.SpawnOnNear || actor.Respawnable);
        actor.Spawn();
        RetireOffscreenProbe(actor);
        Assert.Equal(count - 1, engine.Entities.Count);
        Assert.Equal(-1, actor.Index);
        Assert.Null(engine.Entities[index]);
        Assert.Equal(index, CreateOffscreenProbe((220, 128)).Index);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OffscreenRemovalPreservesPlacedAndExplicitlyRespawnableEntities(bool placed)
    {
        PrepareEventSpawning();
        var home = new Vector(200, 128);
        var actor = CreateOffscreenProbe(home);
        int index = actor.Index;
        if (placed)
        {
            actor.Place(respawnable: false);
            Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        }
        else
        {
            actor.Respawnable = true;
            actor.Spawn();
        }
        RetireOffscreenProbe(actor);
        Assert.Same(actor, engine.Entities[index]);
        Assert.True(actor.Dead);
        if (placed)
        {
            Assert.Equal(home, actor.Origin);
            var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
            scanner.OnCameraUpdated();
            Assert.False(actor.Spawning);
            engine.Camera.SetOrigin(640, 128, false);
            scanner.OnCameraUpdated();
            engine.Camera.SetOrigin(320, 128, false);
            scanner.OnCameraUpdated();
        }
        else
            actor.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.True(actor.Alive);
        Assert.False(actor.Dead || actor.KilledOnOffscreen);
        Assert.Equal(home, actor.Origin);
    }
}
