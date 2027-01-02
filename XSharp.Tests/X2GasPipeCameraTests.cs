using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (GasPipe pipe, X2ActorDispatcher dispatcher) SpawnCameraGasPipe()
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(GasPipe));
        Target();
        engine.Camera.SetOrigin(128, 128, false);
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort) GasPipe.Data.Art.EventId,
            engine, 0x40, (100, 100), out var body));
        var pipe = Assert.IsType<GasPipe>(body);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(pipe.Spawning);
        pipe.CreateResources();
        pipe.NotifySpawn();
        pipe.PostSpawn();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 120L);
        dispatcher.AlignLogicClock(85);
        return (pipe, dispatcher);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void X2GasPipeStopsAtTheFirstEligibleEnemySlot(bool skipBlocker, bool blocked)
    {
        var (pipe, dispatcher) = SpawnCameraGasPipe();
        TickCameraPipe(pipe, 35);
        Assert.True(pipe.Presented);
        Prepare(typeof(Rightod));
        Prepare(typeof(Morgun));
        var tail = (Morgun) Spawn(typeof(Morgun));
        var blocker = Spawn(typeof(Rightod));
        blocker.Origin = pipe.Origin;
        blocker.Invincible = skipBlocker;
        StepMorgun(tail);
        StepMorgun(tail);
        tail.Direction = Direction.LEFT;
        tail.Origin = (70, 99); // Marker 9 centers the tail on the gas at (96, 100).
        Assert.True(tail.HasFlameContact(pipe.Hitbox));
        Assert.True(X2RightodLightning.Reaches(pipe.Hitbox, blocker));
        Assert.True(dispatcher.AllocateLinkedEnemy(blocker, out var first));
        Assert.True(dispatcher.AllocateLinkedEnemy(tail, out var last));
        Assert.True(first.Address < last.Address);
        TickCameraPipe(pipe);
        Assert.Equal(blocked ? "Emitting" : "Igniting", pipe.ActionName);
    }

    private void TickCameraPipe(GasPipe pipe, int visits = 1)
    {
        var counter = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int i = 0; i < visits; i++)
        {
            counter.SetValue(engine, engine.FrameCounter + 1);
            pipe.PreThink();
            pipe.DoFrame();
            pipe.PostThink();
        }
    }

    [Fact]
    public void X2GasPipeCameraCountsSetupOnceAndUsesTheLogicPhaseEvenOffTheDrawWindow()
    {
        var (pipe, dispatcher) = SpawnCameraGasPipe();
        JsonElement State() => X2MovieActor(pipe, dispatcher).GetProperty("controller");
        TickCameraPipe(pipe);
        Assert.Equal(30, State().GetProperty("remaining").GetInt32());
        Assert.Equal("Waiting", State().GetProperty("action").GetString());
        TickCameraPipe(pipe, 30);
        Assert.Equal(240, State().GetProperty("remaining").GetInt32());
        Assert.Equal("Emitting", State().GetProperty("action").GetString());
        TickCameraPipe(pipe); // Host frame 152, $09CC=117. No request.
        Assert.False(pipe.Visible);
        Assert.Equal(2, State().GetProperty("animationRemaining").GetInt32());
        TickCameraPipe(pipe, 3);
        Assert.True(pipe.Visible);
        Assert.Equal(1, State().GetProperty("animationRemaining").GetInt32());
        TickCameraPipe(pipe);
        Assert.False(pipe.Visible);
        Assert.True(State().GetProperty("presented").GetBoolean());
        engine.Camera.SetOrigin(133 + 128, 128, false);
        TickCameraPipe(pipe, 3); // X=-33. Advance to cell 1, clear +$0E.
        Assert.False(pipe.Visible);
        Assert.False(State().GetProperty("presented").GetBoolean());
        Assert.Equal(1, State().GetProperty("animationFrame").GetInt32());
        Assert.Equal(0xE44A, State().GetProperty("animationScript").GetInt32());
    }

    [Fact]
    public void X2GasPipeCameraDefersReleaseAndDoesNotAdvanceAnOutOfRangeTimer()
    {
        var (pipe, dispatcher) = SpawnCameraGasPipe();
        JsonElement State() => X2MovieActor(pipe, dispatcher).GetProperty("controller");
        TickCameraPipe(pipe);
        engine.Camera.SetOrigin(164 + 128, 128, false);
        TickCameraPipe(pipe); // X=-64 is included.
        Assert.Equal(29, State().GetProperty("remaining").GetInt32());
        Assert.False(State().GetProperty("releasing").GetBoolean());
        engine.Camera.SetOrigin(165 + 128, 128, false);
        TickCameraPipe(pipe);
        Assert.False(pipe.MarkedToRemove);
        Assert.True(State().GetProperty("releasing").GetBoolean());
        Assert.Equal(29, State().GetProperty("remaining").GetInt32());
        engine.Camera.SetOrigin(128, 128, false);
        TickCameraPipe(pipe);
        Assert.True(pipe.MarkedToRemove && pipe.KilledOnOffscreen);
    }

    [Fact]
    public void X2GasPipeCameraRequestsTheTerminalFireCellOnTheReturnToWaiting()
    {
        var (pipe, dispatcher) = SpawnCameraGasPipe();
        TickCameraPipe(pipe, 35);
        pipe.Ignite();
        TickCameraPipe(pipe, 1 + 90 + 15);
        Assert.True(pipe.Visible);
        Assert.Equal(0, (int) pipe.ContactDamage);
        Assert.Equal("Waiting", X2MovieActor(pipe, dispatcher).GetProperty("controller").GetProperty("action").GetString());
        TickCameraPipe(pipe);
        Assert.False(pipe.Visible);
    }
}
