using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PenguinCapsuleUsesEnteringCameraStripRegardlessOfSlotLimits(bool limited)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = limited;
        PrepareFacingSprite<ArmorCapsule>(X1CapsulePresentation.BodyKey, "Original", 14);
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "func_capsule",
            Properties = new { Game = "X1", Part = "Legs", origin = new { x = 2528, y = 624 },
                CameraTarget = new { x = 2480, y = 512 } }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var capsule = Assert.Single(engine.Entities.OfType<ArmorCapsule>());
        Assert.True(capsule.SpawnOnCameraColumn);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(2432, 786, false);
        scanner.OnCameraUpdated();
        Assert.False(capsule.Spawning);
        engine.Camera.SetOrigin(2432, 783, false);
        scanner.OnCameraUpdated();
        Assert.True(capsule.Spawning);
    }

    [Theory]
    [InlineData(X3CapsuleSequence.Legs, false)]
    [InlineData(X3CapsuleSequence.HelmetChip, true)]
    public void NamedCapsulePlacementUsesAuthoredPaletteAndProximityPolicyBeforeCreatingResources(X3CapsuleSequence sequence, bool enhanced)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<ArmorCapsule>(X3CapsulePresentation.BodyKey(false), "Original", 14);
        PrepareFacingSprite<ArmorCapsule>(X3CapsulePresentation.BodyKey(true), "Original", 14);
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "func_capsule_x3",
            Properties = new { Sequence = sequence.ToString(), origin = new { x = 900, y = 900 },
                CameraTarget = new { x = 700, y = 700 }, Respawnable = false, SpawnOnlyOnDirection = "LEFT" }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var capsule = Assert.Single(engine.Entities.OfType<ArmorCapsule>());
        Assert.Equal(sequence, capsule.Sequence); Assert.Equal(enhanced, capsule.Enhanced);
        Assert.Equal(X3CapsulePresentation.BodyKey(enhanced), capsule.SpriteSheetName);
        Assert.Equal(X3CapsulePresentation.BodyKey(enhanced), capsule.PaletteName);
        Assert.Equal(new Vector(900, 900), capsule.Origin);
        Assert.Equal(new Vector(700, 700), capsule.CameraTarget);
        Assert.True(capsule.ResourcesCreated); Assert.True(capsule.SpawnOnNear);
        Assert.False(capsule.Respawnable); Assert.Equal(Direction.LEFT, capsule.SpawnOnlyOnDirection);
        Assert.False(capsule.Alive); Assert.False(capsule.Spawning); Assert.Null(capsule.ControlState);
        var near = new EntitySet<XSharp.Engine.Entities.Entity>();
        Get<Partition<XSharp.Engine.Entities.Entity>>("partition").Query(near, capsule.Origin, aliveOnly: false);
        Assert.Contains(capsule, (IEnumerable<Entity>)near); // The camera must find dormant placements.
    }
}
