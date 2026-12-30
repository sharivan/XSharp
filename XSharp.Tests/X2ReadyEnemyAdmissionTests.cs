using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(2, true, false, true)]
    [InlineData(8, true, false, true)]
    [InlineData(2, false, false, true)]
    [InlineData(2, true, true, false)]
    [InlineData(0, true, false, false)]
    public void X2ReadyDefersCameraEnemiesUntilPlayerActivation(int stage, bool limited, bool dead, bool defer)
    {
        PrepareX2CameraPool(limited);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) stage);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(128, 112, false);
        var player = Target();
        player.Alive = false;
        player.Dead = dead;
        var data = Prepare(typeof(CroakerHopper));
        var body = Assert.IsType<CroakerHopper>(ContentEnemyRegistration.Create(engine, data, 1, (160, 116)));
        engine.CompleteGameplaySpawns();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.True(body.Spawning);
        Assert.Equal(limited, body.UseX2CameraEventSlot);
        int births = 0;
        body.SpawnEvent += _ => births++;
        var timer = engine.Entities.Create<LogicalTimer>().Target;
        timer.Spawn();
        engine.CompleteGameplaySpawns();
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(timer.Alive);
        if (defer)
            Assert.True(engine.spawnedEntities.Contains(body));
        Assert.Equal(defer, body.Spawning);
        Assert.Equal(!defer, body.Alive);
        Assert.Equal(defer ? 0 : 1, births);

        player.Dead = false;
        player.Alive = true;
        engine.CompleteGameplaySpawns();
        engine.CompleteGameplaySpawns();
        Assert.False(body.Spawning);
        Assert.True(body.Alive);
        Assert.Equal(1, births);
        Assert.False(engine.spawnedEntities.Contains(body));
        TickCroaker(body);
        Assert.Equal(limited && defer, body.UsesCameraDispatch);
        if (body.UsesCameraDispatch)
        {
            // Camera admission retains the $07:A65E initializer. It returns
            // before action zero can reserve the companion on the next pass.
            Assert.Equal(CroakerHopperAction.Allocate, body.Action);
            Assert.Empty(engine.Entities.OfType<CroakerHopperCompanion>());
            TickCroaker(body);
        }
        Assert.Single(engine.Entities.OfType<CroakerHopperCompanion>());
    }
}
