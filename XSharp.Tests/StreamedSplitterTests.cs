using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StreamedSplitterObservesBeyondTouchBoxUntilCameraRetirement(bool native)
    {
        PrepareEventSpawning();
        var player = Target();
        var type = typeof(ChangeDynamicPropertyTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(new[] {
            new { type = 2, id = native ? 0x15 : 0x18, x = 100, y = 100, subtype = 0 }
        });
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_change_dynamic_property",
            Properties = new { origin = new { x = 100, y = 100 }, prop = "objectTile",
                orientation = "vertical", forward = 0, backward = 0 }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var trigger = Assert.Single(engine.Entities.OfType<ChangeDynamicPropertyTrigger>());
        Assert.Equal(native, trigger.SpawnOnNear);
        if (native)
            Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(trigger.Spawning);
        FinishSpawn(trigger);
        var crossings = new List<SplitterTriggerDirection>();
        trigger.SplitterTriggerEvent += (_, _, side) => crossings.Add(side);
        void Step(int x)
        {
            player.Origin = (x, 232);
            trigger.PreThink();
            trigger.DoFrame();
        }
        Step(99);
        Assert.Empty(crossings);
        Step(100);
        if (!native)
        {
            Assert.Empty(crossings);
            return;
        }
        Assert.Equal(new[] { SplitterTriggerDirection.FORWARD }, crossings);
        engine.Camera.SetOrigin(292, 128, false);
        Step(100);
        Assert.False(trigger.MarkedToRemove);
        engine.Camera.SetOrigin(293, 128, false);
        Step(99);
        Assert.Equal(new[] { SplitterTriggerDirection.FORWARD, SplitterTriggerDirection.BACKWARD }, crossings);
        Assert.True(trigger.KilledOnOffscreen);
        FinishRemoval(trigger);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(224, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(trigger.Spawning);
        FinishSpawn(trigger);
        Step(101);
        Assert.Equal(2, crossings.Count);
        Step(99);
        Assert.Equal(3, crossings.Count);
    }
}
