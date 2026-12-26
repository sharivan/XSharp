using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static JsonElement ReadHornetEntry(ZipArchive zip, string path)
    {
        using var input = zip.GetEntry(path)!.Open();
        using var document = JsonDocument.Parse(input);
        return document.RootElement.Clone();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3HornetCheckpointUsesIndependentBackgroundAndRespawnThresholds(bool limited)
    {
        PrepareEventSpawning();
        var player = Target();
        engine.UseOriginalObjectSlots = limited;
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        foreach (var type in new[] { typeof(Checkpoint), typeof(CheckpointTriggerOnce), typeof(BackgroundFollow),
            typeof(BackgroundScrollTrigger), typeof(X3CameraBoundsController) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        using var zip = OpenCameraPackage("01");
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        foreach (string path in new[] { "events/native.json", "checkpoints/checkpoints.json" })
            fixture[path] = JsonSerializer.SerializeToNode(ReadHornetEntry(zip, path));
        foreach (var row in ReadHornetEntry(zip, "entities/entities.json").EnumerateArray())
        {
            string name = row.GetProperty("ClassName").GetString();
            if (name == "env_background_follow" ||
                name is "trigger_background_scroll" or "trigger_checkpoint" &&
                JsonLevelLoader.Position(row.GetProperty("Properties").GetProperty("origin")).X <= 2944)
                fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(row));
        }
        using var archive = LevelPackageTests.Archive(fixture);
        var loader = new JsonLevelLoader(LevelPackage.Read(archive));
        Set("customLevel", loader);
        loader.ApplyEntities(engine);
        foreach (var checkpoint in engine.Entities.OfType<Checkpoint>().ToArray()) FinishSpawn(checkpoint);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[0]);
        var follow = Assert.Single(engine.Entities.OfType<BackgroundFollow>());
        var background = Assert.Single(engine.Entities.OfType<BackgroundScrollTrigger>());
        var marker = Assert.Single(engine.Entities.OfType<CheckpointTriggerOnce>());
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        FinishSpawn(follow);
        engine.Camera.SetOrigin(2688, 1408, false);
        scanner.OnCameraUpdated();
        Assert.True(background.Spawning);
        Assert.False(marker.Spawning);
        FinishSpawn(background);
        void Step(Entity trigger, double x)
        {
            player.Origin = new Vector(x, 1440);
            trigger.PreThink();
            trigger.DoFrame();
        }
        Step(background, 2815.75);
        Assert.Equal(new Vector(-640, 0), follow.Offset);
        Step(background, 2816);
        Assert.Equal(new Vector(-512, -32), follow.Offset);
        Step(background, 2815.75);
        Assert.Equal(new Vector(-640, 0), follow.Offset);
        Step(background, 2816);
        engine.Camera.SetOrigin(2816, 1408, false);
        scanner.OnCameraUpdated();
        Assert.True(marker.Spawning);
        FinishSpawn(marker);
        Assert.Equal(CheckpointActivation.PastX, marker.Activation);
        var limits = engine.CameraConstraintsBox;
        Step(marker, 2944 + 255 / 256d);
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        Step(marker, 2945);
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Assert.Equal(limits, engine.CameraConstraintsBox);
        Assert.Equal(follow.Offset, engine.CurrentCheckpoint.ForceBackground);
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
    }

    [Theory]
    [InlineData(3, 28)]
    [InlineData(4, 65)]
    [InlineData(5, 108)]
    public void X3HornetCheckpointDoesNotInheritFrozenEntranceColors(int selector, int first)
    {
        PrepareEventSpawning();
        foreach (var type in new[] { typeof(PaletteAnimation), typeof(X3CameraBoundsController) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        using var zip = OpenCameraPackage("01");
        string program = $"animations/palette-{selector:X2}.json";
        var placement = ReadHornetEntry(zip, "entities/entities.json").EnumerateArray().Single(row =>
            row.GetProperty("ClassName").GetString() == "env_palette_animation" &&
            row.GetProperty("Properties").GetProperty("Program").GetString() == program);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(ReadHornetEntry(zip, "events/native.json"));
        fixture[program] = JsonSerializer.SerializeToNode(ReadHornetEntry(zip, program));
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(placement));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var player = Target();
        player.Origin = (384, 1152);
        var actor = Assert.Single(engine.Entities.OfType<PaletteAnimation>());
        Assert.True(actor.DeferCameraAdmission);
        engine.Camera.SetOrigin(384, 1152, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(actor.Spawning);
        FinishSpawn(actor);
        using var entrance = new AnimationPalette("entrance");
        engine.ForegroundPalette = engine.BackgroundPalette = entrance;
        TickPalette(actor);
        TickPalette(actor);
        Assert.NotEqual(default, entrance.Pixels[first]);

        // $06:DBF9..DC10 gives all three programs the same exclusive right edge.
        player.Origin = (2942, 1440);
        TickPalette(actor);
        var remaining = actor.Remaining;
        player.Origin = (2943, 1440);
        TickPalette(actor);
        Assert.Equal(remaining, actor.Remaining);

        // The $17/12 splitter selects palette 2 one pixel beyond the gate.
        // Simulate two distinct bindings and a source reload of a cached one.
        using var front = new AnimationPalette("front");
        using var back = new AnimationPalette("back");
        var fresh = new Color(136, 136, 128, 255);
        front.Pixels[first] = back.Pixels[first] = fresh;
        engine.ForegroundPalette = front;
        engine.BackgroundPalette = back;
        player.Origin = (2944, 1440);
        TickPalette(actor);
        Assert.Equal(fresh, front.Pixels[first]);
        Assert.Equal(fresh, back.Pixels[first]);
        front.RestoreLevelColors(back.Pixels, 128);
        player.Origin = (2945, 1440);
        TickPalette(actor);
        Assert.Equal(fresh, front.Pixels[first]);
        Assert.Equal(remaining, actor.Remaining);
        Assert.False(actor.MarkedToRemove);

        player.Origin = (2942, 1440);
        TickPalette(actor);
        Assert.Equal(remaining - 1, actor.Remaining);
        Assert.Equal(fresh, front.Pixels[first]);
        Assert.Equal(fresh, back.Pixels[first]);
        for (int i = 1; i < remaining; i++) TickPalette(actor);
        Assert.Equal(1, actor.AnimationFrame);
        Assert.NotEqual(fresh, front.Pixels[first]);
        Assert.Equal(front.Pixels[first], back.Pixels[first]);
    }
}
