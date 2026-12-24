using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void VolumeTriggerTeleportResolvesCallerAsTheActorForDestinationLookup()
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport", new { Target = "!caller" });
        StepVolume(field, player);
        Assert.Equal(new Vector(90, 90), player.Origin);
        Assert.Equal(1u, field.Triggers);
    }

    [Theory]
    [InlineData("Destination 240 120")]
    [InlineData("Destination 240 120 0")]
    [InlineData("Destination {\"x\":240,\"y\":120}")]
    public void VolumeTriggerTeleportAddOutputRetargetsRepeatedEntriesAndRejectsNonzeroZ(string update)
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport",
            new { Destination = new { x = 210, y = 110 } });
        StepVolume(field, player);
        Assert.Equal(new Vector(210, 110), player.Origin);
        Assert.Equal(1u, field.Triggers);

        StepVolume(field, player, 200);
        Assert.True(engine.EntityOutputs.AddOutput(field, update));
        var destination = new Vector(240, 120);
        Assert.Equal<Vector?>(destination, field.Destination);
        StepVolume(field, player);
        Assert.Equal(destination, player.Origin);
        Assert.Equal(2u, field.Triggers);

        StepVolume(field, player, 200);
        Assert.False(engine.EntityOutputs.AddOutput(field, "Destination 320 144 9"));
        Assert.Equal<Vector?>(destination, field.Destination);
        StepVolume(field, player);
        Assert.Equal(destination, player.Origin);
        Assert.Equal(3u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerTeleportLandmarkUsesLiveOffsetsAndPreservesMovement()
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport",
            new { Target = "exit", Landmark = "entrance" });
        var marker = SpawnTestController<TeleportDestination>();
        marker.TargetName = "entrance";
        marker.Origin = (69, 98);
        player.Velocity = (-3, 4);
        player.AddExternalVelocity((1, -2));
        var facing = player.Direction;
        StepVolume(field, player);
        Assert.Equal(new Vector(231, 102), player.Origin);
        Assert.Equal(player.Origin, player.LastOrigin);
        Assert.Equal(new Vector(-3, 4), player.Velocity);
        Assert.Equal(new Vector(1, -2), player.ExternalVelocity);
        Assert.Equal(facing, player.Direction);

        StepVolume(field, player, 190);
        marker.Origin = (101, 70);
        engine.Entities.OfType<LogicalTimer>().Single().Origin = (204, 164);
        StepVolume(field, player, 80);
        Assert.Equal(new Vector(183, 184), player.Origin);
        Assert.Equal(2u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerTeleportLandmarkAndRelativeOffsetAreAvailableToMapAuthors()
    {
        var schemas = EntitySchema.Classes();
        Assert.Contains(schemas, s => s.ClassName == "info_landmark");
        var teleport = Assert.Single(schemas, s => s.ClassName == "trigger_teleport");
        Assert.Contains(teleport.Properties, p => p.Name == "Landmark" && p.PropertyType == typeof(string));
        var relative = Assert.Single(schemas, s => s.ClassName == "trigger_teleport_relative");
        Assert.Contains(relative.Properties, p => p.Name == "TeleportOffset" && p.PropertyType == typeof(Vector));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("!unknown")]
    public void VolumeTriggerTeleportUnresolvedLandmarkFallsBackToOrdinaryDestination(string landmark)
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport",
            new { Target = "exit", Landmark = landmark });
        player.Velocity = (4, 2);
        StepVolume(field, player);
        Assert.Equal(new Vector(210, 110), player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(1u, field.Triggers);
        StepVolume(field, player, 200);
        field.Landmark = "!self";
        StepVolume(field, player);
        Assert.Equal(new Vector(236, 136), player.Origin);
        Assert.Equal(2u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerTeleportRelativeUsesVolumeCenterAndClearsAllMotion()
    {
        var (player, field) = LoadVolume<TriggerTeleportRelative>("trigger_teleport_relative",
            new { teleportoffset = new { x = 140, y = -48 } });
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "volume", "OnTrigger", "exit", "Increment", "1")]);
        io.Bind();
        player.Velocity = (2, -5);
        player.AddExternalVelocity((3, 1));
        StepVolume(field, player, 80);
        io.Drain();
        Assert.Equal(new Vector(236, 48), player.Origin);
        Assert.Equal(player.Origin, player.LastOrigin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, player.ExternalVelocity);
        Assert.Equal(1, engine.Entities.OfType<LogicalTimer>().Single().TickCounter);
        StepVolume(field, player, 190);
        field.Origin += (8, 2);
        StepVolume(field, player, 110);
        Assert.Equal(new Vector(244, 50), player.Origin);
        Assert.Equal(2u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerTeleportRelativeInsideSameVolumeRequiresExitBeforeAnotherUse()
    {
        var (player, field) = LoadVolume<TriggerTeleportRelative>("trigger_teleport_relative",
            new { TeleportOffset = new { x = 4, y = 8 } });
        StepVolume(field, player);
        Assert.Equal(new Vector(100, 104), player.Origin);
        StepVolume(field, player);
        Assert.Equal(new Vector(90, 90), player.Origin);
        Assert.Equal(1u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerTeleportLandmarkWithDirectExitKeepsFractionalPosition()
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport",
            new { Destination = new { x = 264, y = 180 }, Landmark = "anchor" });
        var marker = SpawnTestController<TeleportLandmark>();
        marker.TargetName = "anchor";
        marker.Origin = new Vector(82, 100) + new Vector(1, -1) / 2;
        Assert.False(marker.CheckTouchingEntities);
        StepVolume(field, player);
        Assert.Equal(new Vector(272, 170) + new Vector(-1, 1) / 2, player.Origin);
    }
}

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void VolumeTriggerTeleportRestoresMarkerAndOffsetAndCanResolveAfterLoad()
    {
        var marker = OutputEntity<TeleportLandmark>("anchor");
        marker.Origin = (18, 9);
        var teleport = OutputEntity<TriggerTeleport>("exit");
        teleport.Landmark = "anchor";
        var relative = OutputEntity<TriggerTeleportRelative>("relative");
        relative.TeleportOffset = (130, -25);
        int[] indices = [marker.Index, teleport.Index, relative.Index];
        using var state = new MemoryStream();
        using (var writer = new EngineBinarySerializer(state)) engine.Entities.Serialize(writer);
        using var copy = new MemoryStream(state.ToArray());
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        var restored = Assert.IsType<TriggerTeleport>(engine.Entities[indices[1]]);
        Assert.Equal("anchor", restored.Landmark);
        var anchor = Assert.IsType<TeleportLandmark>(engine.EntityOutputs.Selector.FindFirst(restored.Landmark));
        Assert.Equal(indices[0], anchor.Index);
        Assert.Equal(new Vector(18, 9), anchor.Origin);
        Assert.Equal(new Vector(130, -25), Assert.IsType<TriggerTeleportRelative>(engine.Entities[indices[2]]).TeleportOffset);
    }
}
