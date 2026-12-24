using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1ShaftPaletteWinsLastControllerSlotAndTransferRetriesOnlyOnColumnReentry()
    {
        const int x = 7936, y = 1712;
        using var zip = OpenCameraPackage("03", "X1");
        using var eventStream = zip.GetEntry("events/native.json")!.Open();
        using var events = JsonDocument.Parse(eventStream);
        using var entityStream = zip.GetEntry("entities/entities.json")!.Open();
        using var entities = JsonDocument.Parse(entityStream);
        var markers = events.RootElement.EnumerateArray().Where(row =>
            row.GetProperty("type").GetInt32() == 2 &&
            row.GetProperty("x").GetInt32() == x && row.GetProperty("y").GetInt32() == y).ToArray();
        Assert.Equal(new[] { (149, 0x1A), (150, 0x04) }, markers.Select(row =>
            (row.GetProperty("index").GetInt32(), row.GetProperty("id").GetInt32())));

        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        foreach (var type in new[] { typeof(ChangeDynamicPropertyTrigger), typeof(SceneTransferTrigger) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 3;
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(markers)!;
        fixture["entities/entities.json"] = JsonSerializer.SerializeToNode(entities.RootElement.EnumerateArray().Where(row =>
            (row.GetProperty("ClassName").GetString() is "trigger_change_dynamic_property" or "trigger_scene_transfer") &&
            JsonLevelLoader.Position(row.GetProperty("Properties").GetProperty("origin")) == new Vector(x, y)).ToArray())!;
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var palette = Assert.Single(engine.Entities.OfType<ChangeDynamicPropertyTrigger>());
        var transfer = Assert.Single(engine.Entities.OfType<SceneTransferTrigger>());
        Assert.Equal(DynamicProperty.PALETTE, palette.Property);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1D08, 16, 16, OriginalGame.X1).Pool;
        for (int i = 0; i < 15; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));

        void Scroll(int left)
        {
            engine.Camera.SetOrigin(left + 128, y, false);
            scanner.OnCameraUpdated();
        }

        Scroll(x - 257);
        Assert.False(palette.Spawning || transfer.Spawning);
        Scroll(x - 256);
        Assert.True(palette.Spawning);
        Assert.Equal(0x1DF8, palette.CameraEventSlotAddress);
        Assert.False(transfer.Spawning);
        Assert.Equal(0, transfer.CameraEventSlotAddress);
        Assert.Equal(0, pool.FreeCount);
        FinishSpawn(palette);

        // Free the first slot while the two markers are still in the same column.
        pool.Release(1000, Vector.NULL_VECTOR);
        Scroll(x - 256);
        Assert.False(transfer.Spawning);
        Scroll(x - 257);
        Assert.False(transfer.Spawning);
        Scroll(x - 256);
        Assert.True(transfer.Spawning);
        Assert.Equal(0x1D08, transfer.CameraEventSlotAddress);
        Assert.True(palette.Alive);
        Assert.Equal(0x1DF8, palette.CameraEventSlotAddress);
        Assert.Equal(0, pool.FreeCount);
    }
}
