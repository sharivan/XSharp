using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void TriggerLayoutTransferReleasesSimulatedOccupantsInTheOldOutputScope()
    {
        var (player, area) = LoadVolume<TriggerMultiple>("trigger_multiple", new { });
        var menu = engine.Stage.CreateLayout("settings");
        var io = engine.LevelOutputs;
        io.Configure([new(Guid.NewGuid(), "volume", "OnEndTouchAll", "exit", "Increment", "1")]);
        io.Bind();
        int exits = 0;
        area.EndTouchEvent += (_, actor) =>
        {
            Assert.Same(player, actor);
            Assert.Same(io, engine.EntityOutputs);
            Assert.Null(engine.EntityLayout(actor));
            exits++;
            area.StartTouch(new(area, area, actor));
        };
        area.StartTouch(new(area, player, player));
        Assert.True(area.IsTouching(player));
        engine.WithEntityOutputs(menu.Outputs, () => menu.Attach(player));
        Assert.Equal(1, exits);
        Assert.Empty(area.TouchingEntities);
        Assert.Empty(area.SimulatedContacts);
        Assert.Equal(-1, player.contactTriggers.FirstSetBit());
        Assert.Equal(0, menu.Outputs.PendingCount);
        io.Drain();
        Assert.Equal(1, engine.Entities.OfType<LogicalTimer>().Single().TickCounter);
        menu.Detach(player);
        StepVolume(area, player);
        Assert.Equal(1u, area.Triggers);
    }

    [Fact]
    public void TriggerLayoutTransferMovingVolumeEndsEachContactButKeepsItsRefireDeadline()
    {
        var (player, area) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Wait = 30, Activators = "AllSprites" });
        var remote = CreateOccupant(210);
        StepVolume(area, player);
        area.StartTouch(new(area, player, remote));
        var exits = new List<Entity>();
        int last = 0, stops = 0;
        area.EndTouchEvent += (_, actor) => exits.Add(actor);
        area.OnEndTouchAll += (_, _) => last++;
        area.StopTriggerEvent += (_, _) => stops++;
        var menu = engine.Stage.CreateLayout("settings");
        menu.Attach(area);
        Assert.Empty(area.TouchingEntities);
        Assert.Empty(area.SimulatedContacts);
        Assert.Contains(player, exits);
        Assert.Contains(remote, exits);
        Assert.Equal(2, exits.Count);
        Assert.Equal(1, last);
        Assert.Equal(1, stops);
        Assert.True(area.Enabled);
        menu.Detach(area);
        StepVolume(area, player);
        Assert.True(area.IsTouching(player));
        Assert.Equal(1u, area.Triggers);
    }

    [Fact]
    public void TriggerLayoutTransferDistinguishesChangingLayerFromChangingLayout()
    {
        var (player, area) = LoadVolume<TriggerMultiple>("trigger_multiple", new { });
        var first = engine.Stage.CreateLayout("first");
        var second = engine.Stage.CreateLayout("second");
        first.Attach(area);
        first.Attach(player);
        area.StartTouch(new(area, player, player));
        first.Attach(area, "background", 7);
        first.Attach(player, "hud", 2);
        Assert.True(area.IsTouching(player));
        int exits = 0;
        area.OnEndTouchAll += (_, _) =>
        {
            Assert.Same(first.Outputs, engine.EntityOutputs);
            exits++;
        };
        second.Attach(area);
        Assert.Equal(1, exits);
        Assert.False(area.IsTouching(player));
    }

    [Fact]
    public void TriggerLayoutTransferDuringEntryInvalidatesRemainingCandidates()
    {
        var (player, area) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = 2, Activators = "OtherSprites" });
        var first = CreateOccupant(91);
        var second = CreateOccupant(92);
        var menu = engine.Stage.CreateLayout("settings");
        area.StartTouchEvent += (_, actor) =>
        {
            if (actor == first) menu.Attach(second);
        };
        StepVolume(area, player);
        Assert.Equal(10, first.Health);
        Assert.Equal(12, second.Health);
        Assert.Same(first, Assert.Single(area.TouchingEntities));
    }

    [Fact]
    public void TriggerLayoutTransferCannotAdmitAnOldCandidateInTheNewLayout()
    {
        var (player, area) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Activators = "OtherSprites" });
        var first = CreateOccupant(91);
        var second = CreateOccupant(92);
        var menu = engine.Stage.CreateLayout("settings");
        var entries = new List<Entity>();
        area.StartTouchEvent += (_, actor) =>
        {
            entries.Add(actor);
            if (actor != first) return;
            menu.Attach(area);
            menu.Attach(second);
        };
        StepVolume(area, player);
        Assert.Same(first, Assert.Single(entries));
        Assert.Empty(area.TouchingEntities);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TriggerLayoutTransferDuringCameraEntryCannotApplyLimitsFromAnotherLayout(bool duringApply)
    {
        PrepareEventSpawning();
        var player = Target();
        player.CheckTouchingEntities = true;
        var menu = engine.Stage.CreateLayout("settings");
        var field = SpawnTestController<CameraLockTrigger>();
        field.Origin = (100, 90);
        field.Hitbox = new XSharp.Math.Fixed.Geometry.Box(65, 55, 70, 70);
        field.UpdatePartition(true);
        if (!duringApply) field.StartTriggerEvent += (_, actor) => menu.Attach(actor);
        var limits = engine.CameraConstraintsBox;
        int applications = 0;
        field.ApplyLimitsEvent += (_, actor) =>
        {
            applications++;
            if (duringApply) menu.Attach(actor);
        };
        StepVolume(field, player);
        Assert.Same(menu, engine.EntityLayout(player));
        Assert.Equal(duringApply ? 1 : 0, applications);
        Assert.Equal(limits, engine.CameraConstraintsBox);
    }

    [Fact]
    public void TriggerLayoutTransferDuringSplitterOutputCannotAdvanceCheckpoint()
    {
        PrepareCheckpointTrigger(null, 0);
        var player = engine.Player;
        player.CheckTouchingEntities = true;
        var menu = engine.Stage.CreateLayout("settings");
        var field = SpawnTestController<CheckpointSplitterTrigger>();
        field.Checkpoint = engine.Checkpoints[1];
        field.Origin = (100, 90);
        field.Hitbox = new XSharp.Math.Fixed.Geometry.Box(65, 55, 70, 70);
        field.UpdatePartition(true);
        field.OnForward += (_, actor) => menu.Attach(actor);
        StepVolume(field, player, 95);
        StepVolume(field, player, 105);
        Assert.Same(menu, engine.EntityLayout(player));
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        Assert.Null(field.LastObservedSide(player));
    }

    [Fact]
    public void TriggerLayoutTransferResetsDamageDeadlineOnlyForDepartingActor()
    {
        var (player, area) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = 2, DamageInterval = 10, Activators = "OtherSprites" });
        var visitor = CreateOccupant(91);
        var resident = CreateOccupant(92);
        StepVolume(area, player);
        var menu = engine.Stage.CreateLayout("settings");
        menu.Attach(visitor);
        menu.Detach(visitor);
        StepVolume(area, player);
        Assert.Equal(8, visitor.Health);
        Assert.Equal(10, resident.Health);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TriggerLayoutTransferDuringEntryCannotApplyAPhysicalEffectInAnotherLayout(bool moveTrigger)
    {
        var (player, area) = LoadVolume<TriggerTeleport>("trigger_teleport", new { Target = "exit" });
        var menu = engine.Stage.CreateLayout("settings");
        area.StartTouchEvent += (_, actor) => menu.Attach(moveTrigger ? area : actor);
        int entered = 0;
        area.OnStartTouchAll += (_, _) => entered++;
        StepVolume(area, player);
        Assert.Equal(90, player.Origin.X);
        Assert.Empty(area.TouchingEntities);
        Assert.Equal(0, entered);
        Assert.Equal(0u, area.Triggers);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TriggerLayoutTransferDoesNotInterpretAMenuPositionAsAStageCrossing(bool movePlayer)
    {
        PrepareCheckpointTrigger(null, 0);
        var player = engine.Player;
        var menu = engine.Stage.CreateLayout("settings");
        var line = SpawnTestController<PlayerCrossingTrigger>();
        line.Origin = (100, 100);
        line.KillOnOffscreen = false;
        var marker = SpawnTestController<CheckpointTriggerOnce>();
        marker.Checkpoint = engine.Checkpoints[1];
        marker.Activation = CheckpointActivation.PastX;
        marker.Origin = (100, 100);
        int crossings = 0;
        line.OnForward += (_, _) => crossings++;
        player.Origin = (90, 100);
        StepScenery(line);
        Assert.Equal(SplitterTriggerDirection.BACKWARD, line.LastObservedSide(player));
        Entity moved = movePlayer ? player : line;
        menu.Attach(moved);
        player.Origin = (110, 100);
        StepScenery(line);
        if (movePlayer) StepScenery(marker);
        Assert.False(marker.Triggered);
        Assert.Null(line.LastObservedSide(player));
        menu.Detach(moved);
        StepScenery(line);
        Assert.Equal(0, crossings);
        Assert.Equal(SplitterTriggerDirection.FORWARD, line.LastObservedSide(player));
        StepScenery(marker);
        Assert.True(marker.Triggered);
    }
}
