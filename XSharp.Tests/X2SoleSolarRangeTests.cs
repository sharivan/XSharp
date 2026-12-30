using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SoleSolar AdmitSolarForRange()
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(SoleSolar));
        Target().Origin = (164, 36);
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort)SoleSolar.Data.Art.EventId,
            engine, 0, (100, 100), out var actor));
        PrepareSlidameDestruction();
        var camera = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        camera.OnCameraUpdated();
        var body = Assert.IsType<SoleSolar>(actor);
        Assert.True(body.Spawning);
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        for (int visit = 1; visit <= 142; visit++)
            RunSolarVisit(body);
        Assert.True(body.KillOnOffscreen);
        Assert.Equal(SoleSolarPhase.Charging, body.Phase);
        Assert.Equal(new Vector(100, 36), body.Origin);
        Assert.Equal(2, engine.Entities.OfType<SoleSolarLink>().Count(c => !c.MarkedToRemove));
        engine.RNG.UpdateSeed(0x0D37);
        return body;
    }

    [Theory]
    [InlineData(-65, 0, true)]
    [InlineData(-64, 0, false)]
    [InlineData(319, 0, false)]
    [InlineData(320, 0, true)]
    [InlineData(0, -65, true)]
    [InlineData(0, -64, false)]
    [InlineData(0, 287, false)]
    [InlineData(0, 288, true)]
    public void SoleSolarUsesTheOuterCameraEdgesBeforeRetiringOnTheFollowingVisit(int x, int y, bool outside)
    {
        var body = AdmitSolarForRange();
        var origin = body.Origin;
        var links = engine.Entities.OfType<SoleSolarLink>().ToArray();
        var offset = engine.Camera.Origin - engine.Camera.LeftTop;
        engine.Camera.SetOrigin(origin - (x, y) + offset, false);
        Assert.Equal(origin - (x, y), engine.Camera.LeftTop);
        RunSolarVisit(body);
        Assert.False(body.Broke || body.MarkedToRemove);
        Assert.Equal(outside, body.IgnoreShots);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var control = X2MovieActor(body, dispatcher).GetProperty("controller");
        Assert.Equal(outside ? 4 : 2, control.GetProperty("routine").GetInt32());
        Assert.Equal(0x0D37, engine.RNG.Value);
        Assert.All(links, link => Assert.False(link.MarkedToRemove));
        Assert.Equal((FixedSingle)8, body.Health);
        Assert.Equal(100, body.ControllerPriority);
        if (outside)
        {
            Assert.False(body.Visible);
            Assert.Equal(origin, body.Origin);
            Assert.False(body.CheckTouchingEntities);
        }

        // Returning into the live window cannot undo an accepted departure.
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        RunSolarVisit(body);
        Assert.Equal(outside, body.MarkedToRemove);
        Assert.Equal(outside, body.KilledOnOffscreen);
        Assert.Equal(outside ? 0 : 100, body.ControllerPriority);
        Assert.Equal(outside ? 0x275E : 0x0D37, engine.RNG.Value);
        Assert.All(links, link => Assert.Equal(outside, link.MarkedToRemove));
        Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Empty(engine.Entities.OfType<Item>());
    }

    [Theory]
    [InlineData(217, 0x02DB, 0, false)]
    [InlineData(218, 0x02DC, 3, false)]
    [InlineData(241, 0x02F3, 3, false)]
    [InlineData(242, 0x02F4, 4, false)]
    [InlineData(253, 0x02FF, 4, false)]
    [InlineData(253, 0x02FF, 0, true)]
    public void SoleSolarRangeExitReleasesTheLinksAndDrawsAtTheCurrentHeight(int seed, int expected, int kind, bool full)
    {
        var body = AdmitSolarForRange();
        var origin = body.Origin;
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var items = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        if (kind == 3) PrepareDropSheet(typeof(SmallAmmoRecover));
        if (kind == 4) PrepareDropSheet(typeof(BigAmmoRecover));
        if (full)
            for (int i = 0; i < 16; i++)
                Assert.True(items.TryAllocate(4000 + i, out _));
        engine.Camera.LeftTop = origin + (65, 0);
        RunSolarVisit(body);
        engine.RNG.UpdateSeed((ushort)seed);
        int draws = 0;
        engine.RNG.Advanced += (_, _) =>
        {
            draws++;
            Assert.Equal(40, small.FreeCount);
            Assert.False(body.MarkedToRemove);
        };
        RunSolarVisit(body);
        Assert.Equal(1, draws);
        Assert.Equal(expected, engine.RNG.Value);
        Assert.True(body.KilledOnOffscreen);
        if (kind == 0)
            Assert.Empty(engine.Entities.OfType<Item>());
        else
        {
            var item = Assert.Single(engine.Entities.OfType<Item>());
            Assert.Equal(kind == 3 ? typeof(SmallAmmoRecover) : typeof(BigAmmoRecover), item.GetType());
            Assert.Equal(origin, item.Origin);
        }
    }

    [Fact]
    public void SoleSolarCanIgnoreCameraDistanceWhileTheOwnerDisablesRetirement()
    {
        var body = AdmitSolarForRange();
        body.KillOnOffscreen = false;
        engine.Camera.LeftTop = body.Origin + (65, 0);
        RunSolarVisit(body);
        RunSolarVisit(body);
        Assert.False(body.MarkedToRemove || body.KilledOnOffscreen);
        Assert.True(body.AcceptShots);
        Assert.Equal(0x0D37, engine.RNG.Value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SoleSolarReopensOnlyALinkedPlacementForTheNextCrossing(bool linked)
    {
        var body = AdmitSolarForRange();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(300, 128, false);
        scanner.OnCameraUpdated();
        RunSolarVisit(body);
        Assert.Equal(SoleSolarPhase.LeavingRange, body.Phase);
        body.SpawnOnNear = linked;
        RunSolarVisit(body);
        Assert.Equal(0x275E, engine.RNG.Value);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(linked, body.KilledOnOffscreen);
        FinishRemoval(body);
        scanner.OnCameraUpdated();
        Assert.False(body.Spawning);

        // Crossing left into the band containing the placement can now
        // reclaim the first enemy slot. A detached copy stays retired.
        engine.Camera.SetOrigin(255, 128, false);
        scanner.OnCameraUpdated();
        Assert.Equal(linked, body.Spawning);
        if (!linked) return;
        Assert.Equal(new Vector(100, 100), body.Origin);
        FinishSpawn(body);
        Assert.True(body.AcceptShots && body.CheckTouchingEntities);
        Assert.False(body.KilledOnOffscreen);
        Assert.Equal(SoleSolarPhase.Initializing, body.Phase);
        Assert.Equal(100, body.ControllerPriority);
    }
}
