using XSharp.Engine.Games;
using XSharp.Engine.Content;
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
    [InlineData(ArmorParts.Body)] [InlineData(ArmorParts.Helmet)]
    [InlineData(ArmorParts.Legs)]
    [InlineData(ArmorParts.Arms)]
    public void X2NamedCapsulePlacementUsesAuthoredPropertiesAndProximityBeforeCreatingResources(ArmorParts sequence)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<ArmorCapsule>(X2CapsulePresentation.BodyKey, "Original", 14);
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "func_capsule",
            Properties = new { Game = "X2", Part = sequence.ToString(), origin = new { x = 900, y = 900 },
                CameraTarget = new { x = 700, y = 700 }, Respawnable = false, SpawnOnlyOnDirection = "LEFT" }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var capsule = Assert.Single(engine.Entities.OfType<ArmorCapsule>());
        Assert.Equal(sequence, capsule.Part); Assert.Equal(OriginalGame.X2, capsule.Game);
        Assert.Equal(X2CapsulePresentation.BodyKey, capsule.SpriteSheetName);
        Assert.Equal(X2CapsulePresentation.BodyKey, capsule.PaletteName);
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
