using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void InterruptContact(BaseTrigger field, Entity actor, string action)
    {
        switch (action)
        {
            case "disable": field.Disable(); break;
            case "restart": field.Disable(); field.Enable(); break;
            case "end": field.EndTouch(new(actor, actor, actor)); break;
            case "kill": field.Kill(); break;
            case "remove": actor.Kill(); break;
            default: throw new ArgumentOutOfRangeException(nameof(action));
        }
    }

    [Theory]
    [InlineData("disable", false)]
    [InlineData("restart", false)]
    [InlineData("end", true)]
    [InlineData("kill", true)]
    [InlineData("remove", false)]
    public void CameraTriggerInterruptedBeforeLimitWrite(string action, bool duringApply)
    {
        PrepareEventSpawning();
        var player = Target();
        player.CheckTouchingEntities = true;
        var field = SpawnTestController<CameraLockTrigger>();
        field.Origin = (100, 90);
        field.Hitbox = new Box(65, 55, 70, 70);
        field.UpdatePartition(true);
        Set("cameraConstraints", new List<Vector>());
        field.MinimumX = 32;
        engine.CameraConstraintsBox = new Box(0, 0, 1024, 1024);
        int applications = 0;
        if (!duringApply) field.StartTriggerEvent += (source, actor) => InterruptContact(source, actor, action);
        field.ApplyLimitsEvent += (source, actor) =>
        {
            applications++;
            if (duringApply) InterruptContact(source, actor, action);
        };
        StepVolume(field, player);
        Assert.Equal(duringApply ? 1 : 0, applications);
        Assert.Equal(0, engine.CameraConstraintsBox.Left.Floor());
    }

    private void RewindDuringTrigger<T>(T field, Player player, Action<TriggerEvent> subscribe, int x) where T : BaseTrigger
    {
        int fieldIndex = field.Index, playerIndex = player.Index;
        using var state = new MemoryStream();
        using (var writer = new EngineBinarySerializer(state)) engine.Entities.Serialize(writer);
        subscribe((source, actor) =>
        {
            Assert.Same(field, source);
            Assert.Same(player, actor);
            using var copy = new MemoryStream(state.ToArray());
            using var reader = new EngineBinarySerializer(copy);
            engine.Entities.Deserialize(reader);
            reader.Resolve();
        });
        StepVolume(field, player, x);
        Assert.NotSame(field, Assert.IsType<T>(engine.Entities[fieldIndex]));
        Assert.NotSame(player, Assert.IsType<Player>(engine.Entities[playerIndex]));
        Assert.Same(engine.Player, engine.Entities[playerIndex]);
    }

    [Fact]
    public void CameraTriggerRewoundDuringApplyLimitsCannotWriteOldBounds()
    {
        PrepareEventSpawning();
        var player = Target();
        player.CheckTouchingEntities = true;
        var field = SpawnTestController<CameraLockTrigger>();
        field.Origin = (100, 90);
        field.Hitbox = new Box(65, 55, 70, 70);
        field.UpdatePartition(true);
        Set("cameraConstraints", new List<Vector>());
        field.MinimumX = 32;
        engine.CameraConstraintsBox = new Box(0, 0, 1024, 1024);
        RewindDuringTrigger(field, player, handler => field.ApplyLimitsEvent += handler, 90);
        Assert.Equal(0, engine.CameraConstraintsBox.Left.Floor());
    }

    [Fact]
    public void StreamedSplitterRewoundDuringForwardCannotWriteOldPalette()
    {
        PrepareCheckpointTrigger(null, 0);
        var rom = new Mock<IRomLevelRuntime>();
        Set("mmx", rom.Object);
        var player = engine.Player;
        var line = SpawnTestController<ChangeDynamicPropertyTrigger>();
        line.Origin = (100, 90);
        line.SpawnOnNear = true;
        line.KillOnOffscreen = false;
        line.Property = DynamicProperty.PALETTE;
        line.Forward = 1;
        StepVolume(line, player, 95);
        RewindDuringTrigger(line, player, handler => line.OnForward += handler, 105);
        rom.Verify(r => r.SetLevel(It.IsAny<ushort>(), It.IsAny<ushort>(), It.IsAny<int>(), It.IsAny<int>(), 1), Times.Never());
    }

    [Theory]
    [InlineData("disable", false)]
    [InlineData("restart", true)]
    [InlineData("end", false)]
    [InlineData("kill", true)]
    [InlineData("remove", false)]
    public void SplitterTriggerInterruptedCrossingDoesNotAdvanceCheckpoint(string action, bool duringDirection)
    {
        PrepareCheckpointTrigger(null, 0);
        var player = engine.Player;
        player.CheckTouchingEntities = true;
        var field = SpawnTestController<CheckpointSplitterTrigger>();
        field.Checkpoint = engine.Checkpoints[1];
        field.Origin = (100, 90);
        field.Hitbox = new Box(65, 55, 70, 70);
        field.UpdatePartition(true);
        int crossings = 0, directions = 0;
        field.SplitterTriggerEvent += (source, actor, _) =>
        {
            crossings++;
            if (!duringDirection) InterruptContact(source, actor, action);
        };
        field.OnForward += (source, actor) =>
        {
            directions++;
            if (duringDirection) InterruptContact(source, actor, action);
        };
        StepVolume(field, player, 95);
        StepVolume(field, player, 105);
        Assert.Equal(1, crossings);
        Assert.Equal(duringDirection ? 1 : 0, directions);
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        if (action is "disable" or "restart" or "end")
        {
            Assert.Null(field.LastObservedSide(player));
            field.Enable();
            StepVolume(field, player, 105);
            Assert.Equal(SplitterTriggerDirection.FORWARD, field.LastObservedSide(player));
            Assert.Equal(1, crossings);
        }
    }

    [Fact]
    public void StreamedSplitterTriggerInterruptedByDirectionalCallbackKeepsExistingPalette()
    {
        PrepareEventSpawning();
        var player = Target();
        var line = SpawnTestController<ChangeDynamicPropertyTrigger>();
        line.Origin = (100, 90);
        line.SpawnOnNear = true;
        line.KillOnOffscreen = false;
        line.Property = DynamicProperty.PALETTE;
        int initial = engine.Palette;
        line.Forward = initial + 1;
        int crossings = 0;
        line.OnForward += (source, _) =>
        {
            crossings++;
            source.Disable();
            source.Enable();
        };
        StepVolume(line, player, 95);
        StepVolume(line, player, 105);
        Assert.Equal(1, crossings);
        Assert.Equal(initial, engine.Palette);
        Assert.Null(line.LastObservedSide(player));
        StepVolume(line, player, 105);
        Assert.Equal(1, crossings);
        Assert.Equal(SplitterTriggerDirection.FORWARD, line.LastObservedSide(player));
    }

    [Fact]
    public void VolumeTriggerSimulatedReentryCannotContinueInterruptedTeleport()
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport", new { Target = "exit" });
        int entries = 0;
        field.StartTriggerEvent += (source, actor) =>
        {
            if (++entries != 1) return;
            source.EndTouch(new(source, actor, actor));
            source.StartTouch(new(source, actor, actor));
        };
        StepVolume(field, player);
        Assert.True(field.IsSimulatedContact(player));
        Assert.Equal(0u, field.Triggers);
        Assert.Equal(90, player.Origin.X);
        StepVolume(field, player);
        Assert.False(field.IsSimulatedContact(player));
        Assert.Equal(1u, field.Triggers);
        Assert.Equal(210, player.Origin.X);
    }

    [Fact]
    public void SplitterTriggerDisablingDuringPulseCannotRecreateObservationOrAdmitNextActor()
    {
        PrepareEventSpawning();
        var player = Target();
        player.CheckTouchingEntities = true;
        var field = SpawnTestController<SplitterTrigger>();
        field.Origin = (100, 90);
        field.Hitbox = new Box(65, 55, 70, 70);
        field.UpdatePartition(true);
        StepVolume(field, player, 95);
        var visitor = CreateOccupant(91);
        field.TriggerEvent += (source, _) => source.Disable();
        StepVolume(field, player, 105);
        Assert.False(field.Enabled);
        Assert.Null(field.LastObservedSide(player));
        Assert.Empty(field.TouchingEntities);
        Assert.Null(field.LastObservedSide(visitor));
    }

    [Theory]
    [InlineData("kill")]
    [InlineData("remove")]
    public void VolumeTriggerRemovedDuringStartTouchDoesNotTeleportOrReportOccupancy(string action)
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport", new { Target = "exit" });
        int first = 0;
        field.StartTouchEvent += (_, actor) => InterruptContact(field, actor, action);
        field.OnStartTouchAll += (_, _) => first++;
        StepVolume(field, player);
        Assert.Equal(0, first);
        Assert.Equal(0u, field.Triggers);
        Assert.Equal(90, player.Origin.X);
    }
}
