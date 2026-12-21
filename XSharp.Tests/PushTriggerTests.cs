using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void PushTriggerCountsAndSignalsOnlyActualPushesIncludingFirstContact()
    {
        var (player, field) = LoadVolume<TriggerPush>("trigger_push", new { OnlyMoving = true, Push = new { x = -2, y = 0 } });
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "volume", "OnTrigger", "exit", "Increment", "1")]);
        io.Bind();
        void Step(int x, int speed, int displacement, uint count)
        {
            player.ResetExternalVelocity();
            player.Velocity = (speed, 0);
            StepVolume(field, player, x);
            io.Drain();
            Assert.Equal(new Vector(displacement, 0), player.ExternalVelocity);
            Assert.Equal(count, field.Triggers);
            Assert.Equal((int)count, engine.Entities.OfType<LogicalTimer>().Single().TickCounter);
        }
        Step(90, 0, 0, 0);
        Step(90, 0, 0, 0);
        Step(90, 1, -2, 1);
        Step(90, 1, -2, 2);
        Step(200, 1, 0, 2);
        Step(90, 1, -2, 3);
        field.Push = default;
        Step(90, 1, 0, 3);
        field.Push = (-2, 0);
        player.Health = 0;
        Step(90, 1, 0, 3);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void PushTriggerAddsOneExternalStepAtSharedEdgesOnlyWhileMoving(bool direct, bool reverse)
    {
        PrepareEventSpawning();
        var player = Target();
        player.CheckTouchingEntities = true;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(TriggerPush).AssemblyQualifiedName!] =
            new(typeof(TriggerPush)) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        foreach (int x in new[] { 64, 128 })
        {
            var origin = new { x, y = 64 };
            fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
            {
                ClassName = "trigger_push",
                Properties = new
                {
                    origin, OnlyMoving = true, DisplaceAfterCamera = direct, Push = new { x = x == 64 ? -0.25 : -2, y = 0 },
                    Hitbox = new { origin, mins = new { x = 0, y = 0 }, maxs = new { x = 64, y = 64 } }
                }
            }));
        }
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var fields = engine.Entities.OfType<TriggerPush>().OrderBy(t => t.Origin.X.Floor()).ToArray();
        Assert.Equal(2, fields.Length);
        foreach (var field in fields)
        {
            FinishSpawn(field);
            Assert.Equal(direct, field.UpdateAfterCamera);
            Assert.Equal(!direct, field.UpdateBeforePlayerMotion);
        }
        void Step(int x, int y, int subpixels)
        {
            player.ResetExternalVelocity();
            player.Origin = (x, y);
            player.UpdatePartition(true);
            var velocity = player.Velocity;
            var start = player.Origin;
            var order = reverse ? fields.Reverse() : fields;
            foreach (var field in order)
            {
                field.PreThink();
                field.DoFrame();
            }
            // Even if the stronger strip runs first, a leftward push at 128
            // must not make this same sample eligible for the strip at 126.
            Assert.Equal(start, player.Origin);
            foreach (var field in order) field.PostThink();
            var delta = new Vector(FixedSingle.FromSubpixels(subpixels), 0);
            Assert.Equal(direct ? start + delta : start, player.Origin);
            Assert.Equal(direct ? Vector.NULL_VECTOR : delta, player.ExternalVelocity);
            Assert.Equal(velocity, player.Velocity);
        }
        player.Velocity = default;
        Step(100, 100, 0);
        player.Velocity = (0, 1);
        Step(100, 100, -64);
        Step(127, 64, -64);
        Step(128, 64, -512);
        fields[1].Disable();
        Step(128, 100, 0);
        fields[1].Enable();
        Step(128, 100, -512);
        Step(192, 100, 0);
        Step(128, 128, 0);
    }
}

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void PushTriggerAppliesStateExclusionsOnEveryContactWithoutRequiringReentry()
    {
        var player = PrepareEquippedX3Arms();
        player.CheckTouchingEntities = true;
        var field = OutputEntity<TriggerPush>("current");
        field.Hitbox = new Box(64, 64, 64, 64);
        field.Push = (-2, 0);
        field.OnlyMoving = true;
        void Step(bool allowed)
        {
            player.ResetExternalVelocity();
            player.Origin = (90, 90);
            player.Velocity = (0, 1);
            player.UpdatePartition(true);
            field.PreThink();
            field.DoFrame();
            Assert.Equal(new Vector(allowed ? -2 : 0, 0), player.ExternalVelocity);
            Assert.Equal(new Vector(0, 1), player.Velocity);
        }
        player.SetFiringPose(PlayerState.WALL_JUMP, Direction.LEFT, 0);
        Step(true);
        field.ExcludedStates = PushExclusions.WallJump | PushExclusions.WallSlide | PushExclusions.GroundArmFiring;
        Step(false);
        player.Slide(Direction.LEFT);
        Step(false);
        player.ClingToLadder();
        Step(true);
        field.ExcludedStates |= PushExclusions.Ladder;
        Step(false);
        player.Walk(Direction.RIGHT);
        Step(true);
        var control = new X3ArmFiringControl();
        foreach (bool second in new[] { false, true })
        {
            control.Begin(second, false);
            player.RestoreNativeArmFiring(control.Snapshot);
            Step(false);
            control.Begin(second, true);
            player.RestoreNativeArmFiring(control.Snapshot);
            Step(true);
        }
    }

    [Fact]
    public void PushTriggerKeepsConfiguredFiltersAfterRestore()
    {
        var field = OutputEntity<TriggerPush>("current");
        int index = field.Index;
        const PushExclusions expected = PushExclusions.GroundArmFiring | PushExclusions.WallJump;
        field.ExcludedStates = expected;
        field.DisplaceAfterCamera = true;
        using var state = new MemoryStream();
        using (var writer = new EngineBinarySerializer(state)) engine.Entities.Serialize(writer);
        using var copy = new MemoryStream(state.ToArray());
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        var restored = Assert.IsType<TriggerPush>(engine.Entities[index]);
        Assert.Equal(expected, restored.ExcludedStates);
        Assert.True(restored.UpdateAfterCamera);
        restored.PushOnce = true;
        Assert.False(restored.UpdateAfterCamera);
        Assert.True(restored.UpdateBeforePlayerMotion);
    }
}
