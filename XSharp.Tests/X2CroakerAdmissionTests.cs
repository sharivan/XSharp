using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private CroakerHopper AdmitCroaker(byte[] ram = null)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(CroakerHopper));
        Target().Origin = (50, 100);
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort)CroakerHopper.Data.Art.EventId,
            engine, 1, (100, 100), out var actor));
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        if (ram != null)
            dispatcher.ImportInitialEnemyPool(ram);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        var body = Assert.IsType<CroakerHopper>(actor);
        Assert.True(body.Spawning);
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.Condition = CroakerHopperCondition.FireOnly;
        Assert.Equal(100, body.ControllerPriority);
        return body;
    }

    [Fact]
    public void CroakerCameraAdmissionInitializesBeforeAllocatingAndLaunchingItsVolley()
    {
        var body = AdmitCroaker();
        // Basic Movements 1847. $07:A6A2 clears action zero and returns.
        TickCroaker(body);
        Assert.Equal(CroakerHopperAction.Allocate, body.Action);
        Assert.Empty(engine.Entities.OfType<CroakerHopperCompanion>());
        Assert.Equal(20, body.Pose.Frame);

        TickCroaker(body);
        var child = Assert.Single(engine.Entities.OfType<CroakerHopperCompanion>());
        Assert.Equal(101, child.ControllerPriority);
        Assert.True(child.InitializeInCurrentUpdate);
        FinishSpawn(child);
        Assert.Equal(CroakerHopperAction.Decide, body.Action);
        TickCroaker(body);
        Assert.Equal(CroakerHopperAction.Volley, body.Action);
        TickCroaker(body, 83);
        Assert.True(body.Pose.Marker);
        TickCroaker(body);
        Assert.Empty(engine.Entities.OfType<CroakerHopperProjectile>());
        TickCroaker(body); // 1934
        Assert.Equal(3, engine.Entities.OfType<CroakerHopperProjectile>().Count());
    }

    [Fact]
    public void CroakerCameraExitKeepsBothSlotsUntilTheirOwnRemovalDispatch()
    {
        var body = AdmitCroaker();
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (113, 784);
        body.Origin = (432, 948);
        TickCroaker(body, 2);
        var child = Assert.Single(engine.Entities.OfType<CroakerHopperCompanion>());
        FinishSpawn(child);
        TickCroaker(body);
        Assert.False(body.MarkedToRemove);
        engine.Camera.LeftTop = (112, 784);
        ushort seed = engine.RNG.Value;

        // 1105. The unsigned lifetime boundary selects phase four.
        TickCroaker(body);
        Assert.False(body.MarkedToRemove);
        Assert.False(body.Visible);
        Assert.False(child.Orphaned);
        Assert.Equal(100, body.ControllerPriority);
        Assert.Equal(101, child.ControllerPriority);

        // 1106. The parent releases and the orphan sees camera loss.
        TickCroaker(body);
        Assert.True(body.MarkedToRemove);
        Assert.True(body.KilledOnOffscreen);
        Assert.Equal(0, body.ControllerPriority);
        child.PreThink();
        child.DoFrame();
        child.PostThink();
        Assert.False(child.MarkedToRemove);
        Assert.Equal(101, child.ControllerPriority);
        Assert.False(child.Visible);

        child.PreThink();
        child.DoFrame();
        child.PostThink();
        Assert.True(child.MarkedToRemove);
        Assert.Equal(0, child.ControllerPriority);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(seed, engine.RNG.Value);
    }
}
