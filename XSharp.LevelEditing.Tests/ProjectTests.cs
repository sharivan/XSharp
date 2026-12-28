using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using XSharp.Exporter;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class ProjectTests : IDisposable
{
    [Theory]
    [InlineData(0, SpriteLayerMode.BehindHighTiles)]
    [InlineData(1, SpriteLayerMode.AboveHighTiles)]
    public void SpriteLayerPlacementOverridesOriginalClassEvenWhenItsKeyIsLowercase(int plane, SpriteLayerMode choice)
    {
        var doc = New();
        var definition = new EntityClassDefinition
        {
            Name = "enemy_scriver", RuntimeClass = "original_object",
            Defaults = new() { ["game"] = "X2", ["id"] = 9, ["subid"] = 0, ["layer"] = 1 - plane }
        };
        var placement = new ProjectEntity { ClassName = definition.Name, X = 96, Y = 96 };
        doc.AddEntity(placement, definition);
        Assert.Equal(SpriteLayerMode.Automatic, SpriteLayerEditor.Read(doc.Project.Entities.Single()));
        SpriteLayerEditor.Set(doc, placement.Id, choice);
        Assert.Equal(choice, SpriteLayerEditor.Read(doc.Project.Entities.Single()));
        var path = PathFor("layer-placement.xlevel");
        doc.Build(path);
        using var input = File.OpenRead(path);
        var props = LevelPackage.Read(input).Entries["entities/entities.json"][0].GetProperty("Properties");
        Assert.Equal(plane, Assert.Single(props.EnumerateObject(),
            entry => entry.Name.Equals("layer", StringComparison.OrdinalIgnoreCase)).Value.GetInt32());
        var imported = ProjectStorage.Import(path, PathFor("layer-placement.xproject"));
        Assert.Equal(choice, SpriteLayerEditor.Read(imported.Entities.Single()));
        SpriteLayerEditor.Set(doc, placement.Id, SpriteLayerMode.Automatic);
        Assert.Empty(doc.Project.Entities.Single().Properties);
        Assert.Equal(1 - plane, doc.Project.EntityClasses.Single().Defaults["layer"]!.GetValue<int>());
        doc.Undo();
        Assert.Equal(choice, SpriteLayerEditor.Read(doc.Project.Entities.Single()));
        doc.Redo();
        Assert.Equal(SpriteLayerMode.Automatic, SpriteLayerEditor.Read(doc.Project.Entities.Single()));
    }

    [Theory]
    [InlineData("Automatic", null, null, false)]
    [InlineData("AboveHighTiles", null, null, true)]
    [InlineData("BehindHighTiles", 1, null, true)]
    [InlineData("AboveHighTiles", 0, null, false)]
    [InlineData("AboveHighTiles", 1, 0, false)]
    [InlineData("BehindHighTiles", 0, 1, true)]
    public void SpriteLayerPreviewUsesPlacementThenClassThenMap(string map, int? preset, int? placed, bool high)
    {
        var project = New().Project;
        project.Metadata["actorLayer"] = map;
        var definition = new EntityClassDefinition { Name = "lamp", RuntimeClass = "prop_sprite" };
        if (preset.HasValue) definition.Defaults["layer"] = preset.Value;
        project.EntityClasses.Add(definition);
        var entity = new ProjectEntity { ClassName = definition.Name };
        if (placed.HasValue) entity.Properties["Layer"] = placed.Value;
        Assert.True(SpriteLayerEditor.Supports(entity, definition, null));
        Assert.False(SpriteLayerEditor.Supports(new ProjectEntity { ClassName = "trigger_once" }, null, null));
        Assert.Equal(high, SpriteLayerEditor.PreviewAboveHighTiles(project, entity));
    }

    [Fact]
    public void SpriteLayersRoundTripThroughUndoSourceArchiveAndImport()
    {
        var document = New();
        int point = LevelSettingsEditor.AddCheckpoint(document);
        LevelSettingsEditor.Edit(document, "Set sprite layers", project =>
        {
            project.Metadata["playerLayer"] = "AboveHighTiles";
            project.Metadata["actorLayer"] = "BehindHighTiles";
            project.Checkpoints[point]!["playerLayer"] = "BehindHighTiles";
        });
        document.Undo();
        Assert.False(document.Project.Metadata.ContainsKey("actorLayer"));
        Assert.Null(document.Project.Checkpoints[point]!["playerLayer"]);
        document.Redo();
        document.Save();
        var archive = PathFor("layers.xlevel");
        document.Build(archive);
        var imported = ProjectStorage.Import(archive, PathFor("layers.xproject"));
        foreach (var project in new[] { document.Project, ProjectStorage.Load(document.FilePath), imported })
        {
            Assert.Equal("AboveHighTiles", project.Metadata["playerLayer"]!.GetValue<string>());
            Assert.Equal("BehindHighTiles", project.Metadata["actorLayer"]!.GetValue<string>());
            Assert.Equal("BehindHighTiles", project.Checkpoints[point]!["playerLayer"]!.GetValue<string>());
        }
    }

    [Theory]
    [InlineData("playerLayer", false)]
    [InlineData("actorLayer", false)]
    [InlineData("playerLayer", true)]
    public void SpriteLayerRejectsUnknownPlanesBeforeSavingHistory(string key, bool checkpoint)
    {
        var document = New();
        int point = LevelSettingsEditor.AddCheckpoint(document);
        Assert.Throws<InvalidDataException>(() => LevelSettingsEditor.Edit(document, "Invalid layer",
            project => (checkpoint ? project.Checkpoints[point]! : project.Metadata)[key] = "not a plane"));
        Assert.Null(document.Project.Metadata[key]);
        Assert.Null(document.Project.Checkpoints[point]![key]);
    }

    [Theory]
    [InlineData("trigger_splitter", 256, 224)]
    [InlineData("trigger_checkpoint_splitter", 256, 224)]
    [InlineData("trigger_change_dynamic_property", 256, 224)]
    [InlineData("trigger_once", 32, 32)]
    [InlineData("trigger_multiple", 32, 32)]
    [InlineData("trigger_teleport", 32, 32)]
    [InlineData("trigger", 32, 32)]
    public void TriggerPreviewMatchesUnconfiguredRuntimeVolume(string name, int width, int height)
    {
        var entity = new ProjectEntity { ClassName = name, X = 311, Y = 200 };
        Assert.Equal(new CameraRegion(311 - width / 2, 200 - height / 2, width, height), CameraPreview.TriggerBounds(entity));
        Assert.Empty(entity.Properties);
    }

    [Theory]
    [InlineData("trigger_once", "Hitbox")]
    [InlineData("trigger_splitter", "hitbox")]
    [InlineData("trigger_camera_lock", "boundingBox")]
    [InlineData("trigger_camera_lock", "boudingBox")]
    public void MovingTriggerPreservesLocalExtentsAndUndo(string name, string key)
    {
        var doc = New();
        var entity = new ProjectEntity { ClassName = name, X = 55, Y = 78 };
        entity.Properties[key] = new JsonObject {
            ["origin"] = ProjectTemplate.Position(55, 78),
            ["mins"] = ProjectTemplate.Position(-8, -4),
            ["maxs"] = ProjectTemplate.Position(14, 7)
        };
        if (name == "trigger_camera_lock") entity.Properties["extensions"] = new JsonArray();
        doc.AddEntity(entity);
        doc.UpdateEntity(entity.Id, e => e.MoveTo(103.5, 128));
        var next = doc.Project.Entities.Single();
        Assert.Equal(new CameraRegion(95.5, 124, 22, 11), CameraPreview.TriggerBounds(next));
        Assert.Equal(-8, LevelSettingsEditor.Number(next.Properties[key]!["mins"]!["x"]));
        doc.Undo();
        Assert.Equal(new CameraRegion(47, 74, 22, 11), CameraPreview.TriggerBounds(doc.Project.Entities.Single()));
        doc.Redo();
        var entries = ProjectCompiler.Compile(doc.Project, doc.Assets);
        var props = JsonNode.Parse(entries["entities/entities.json"])![0]!["Properties"]!;
        Assert.Equal(new CameraRegion(95.5, 124, 22, 11), LevelSettingsEditor.Bounds(props[key]));
    }

    [Fact]
    public void CameraPreviewSkipsInitiallyDisabledLocksAndDynamicCrossings()
    {
        var project = New().Project;
        var gate = new ProjectEntity { ClassName = "trigger_change_dynamic_property", X = 100, Y = 80,
            Properties = new() { ["orientation"] = "VERTICAL", ["prop"] = "palette", ["forward"] = 3, ["backward"] = 1, ["StartDisabled"] = true } };
        var region = new ProjectEntity { ClassName = "trigger_camera_lock", X = 90, Y = 0, Properties = new()
            { ["boundingBox"] = LevelSettingsEditor.Box(new(90, 0, 100, 160)), ["MinimumX"] = 96, ["startdisabled"] = true } };
        project.Entities.Add(gate);
        project.Entities.Add(region);
        var preview = new CameraPreview();
        preview.Reset(project);
        var original = preview.Resources;
        var bounds = preview.Bounds;
        preview.MoveTarget(project, 80, 80);
        preview.MoveTarget(project, 120, 80);
        Assert.Equal(original, preview.Resources);
        Assert.Equal(bounds, preview.Bounds);
        Assert.Null(preview.LastTrigger);
        Assert.Null(preview.LastDynamicTrigger);
    }

    [Theory]
    [InlineData(null, 32)]
    [InlineData(true, 32)]
    [InlineData(false, 96)]
    public void CameraPreviewRestoresOuterLockAfterLeavingAnOverlappingRegion(bool? reapply, int expected)
    {
        var project = New().Project;
        var outer = new ProjectEntity { ClassName = "trigger_camera_lock", Properties = new()
            { ["boundingBox"] = LevelSettingsEditor.Box(new(100, 100, 300, 80)), ["MinimumX"] = 32 } };
        if (reapply.HasValue) outer.Properties["ReapplyWhileTouching"] = reapply.Value;
        project.Entities.Add(outer);
        project.Entities.Add(new ProjectEntity { ClassName = "trigger_camera_lock", Properties = new()
            { ["boundingBox"] = LevelSettingsEditor.Box(new(200, 100, 40, 80)), ["MinimumX"] = 96 } });
        var preview = new CameraPreview();
        preview.Reset(project);
        preview.MoveTarget(project, 150, 120);
        preview.MoveTarget(project, 210, 120);
        Assert.Equal(96, preview.Bounds.X);
        preview.MoveTarget(project, 240, 120);
        Assert.Equal(expected, preview.Bounds.X);
    }

    [Fact]
    public void CameraPreviewExcludesBottomAndRightEdgesButKeepsThinCrossings()
    {
        var project = New().Project;
        var gate = new ProjectEntity { ClassName = "trigger_camera_lock", Properties = new()
            { ["boundingBox"] = LevelSettingsEditor.Box(new(100, 100, 4, 80)), ["MinimumX"] = 16 } };
        project.Entities.Add(gate);
        project.Entities.Add(new ProjectEntity { ClassName = "trigger_change_dynamic_property", X = 100, Y = 68,
            Properties = new() { ["prop"] = "palette", ["orientation"] = "vertical", ["forward"] = 5 } });
        var preview = new CameraPreview();
        preview.Reset(project);
        preview.MoveTarget(project, 90, 180);
        preview.MoveTarget(project, 110, 180);
        Assert.Null(preview.LastTrigger);
        Assert.Null(preview.LastDynamicTrigger);
        preview.MoveTarget(project, 104, 100);
        Assert.Null(preview.LastTrigger);
        preview.MoveTarget(project, 90, 100);
        Assert.Equal(gate.Id, preview.LastTrigger);
        preview.MoveTarget(project, 110, 100);
        Assert.Equal(5, preview.Resources.Palette);
    }

    [Fact]
    public void CameraLimitsCanLieEntirelyBeyondTheActivationCenterAndRoundTrip()
    {
        var document = New();
        var trigger = new ProjectEntity
        {
            ClassName = "trigger_camera_lock", X = 2680, Y = 512,
            Properties = new() { ["boundingBox"] = LevelSettingsEditor.Box(new(2680, 512, 32, 32)) }
        };
        document.AddEntity(trigger);
        var desired = new CameraRegion(0, 768, 2560, 224);
        LevelSettingsEditor.SetCameraLimits(document, trigger.Id, desired);
        Assert.Equal(desired, CameraPreview.ApplyLock(new(0, 0, 4096, 2048), document.Project.Entities.Single()));
        document.Build(PathFor("explicit-camera.xlevel"));
        var imported = ProjectStorage.Import(PathFor("explicit-camera.xlevel"), PathFor("explicit-camera.xproject"));
        Assert.Equal(desired, CameraPreview.ApplyLock(new(0, 0, 4096, 2048), imported.Entities.Single()));
        document.Undo();
        Assert.False(document.Project.Entities.Single().Properties.ContainsKey("MinimumY"));
    }

    [Fact]
    public void ReimportingTheSameRuntimePackageKeepsUnassignedIdentitiesAndTilePathsStable()
    {
        var doc = New();
        var entries = ProjectCompiler.Compile(doc.Project, doc.Assets);
        foreach (var name in entries.Keys.Where(k => k.EndsWith(TileDefinitions.Extension)).ToArray())
            entries.Remove(name);
        entries.Remove("authoring/compositions.json");
        Guid explicitId = Guid.NewGuid();
        entries["entities/entities.json"] = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new object[]
        {
            new { ClassName = "logic_relay", Properties = new { targetname = "start" }, EditorId = explicitId },
            new { ClassName = "logic_relay", Properties = new { } },
            new { ClassName = "logic_relay", Properties = new { } }
        });
        using var package = new MemoryStream();
        ProjectCompiler.WriteArchive(entries, package);
        string one = PathFor("one/stage.xproject"), two = PathFor("two/stage.xproject");
        package.Position = 0;
        var first = ProjectStorage.Import(package, one);
        package.Position = 0;
        var second = ProjectStorage.Import(package, two);
        Assert.Equal(explicitId, first.Entities[0].Id);
        Assert.Equal(3, first.Entities.Select(e => e.Id).Distinct().Count());
        Assert.NotEmpty(first.Compositions);
        Assert.Equal(first.Compositions.Count, first.Compositions.Select(c => c.Id).Distinct().Count());
        Assert.Equal(first.Entities.Select(e => e.Id), second.Entities.Select(e => e.Id));
        Assert.Equal(first.Compositions.Select(c => c.Id), second.Compositions.Select(c => c.Id));
        Assert.Equal(first.Assets.Select(a => a.Entry), second.Assets.Select(a => a.Entry));
        Assert.Equal(File.ReadAllBytes(one), File.ReadAllBytes(two));
    }

    [Theory]
    [InlineData("Origin")]
    [InlineData("origin")]
    [InlineData("oRiGiN")]
    public void ImportedEntityWithoutEditorMetadataKeepsOneOriginAcrossRebuildAndMove(string key)
    {
        var source = New();
        var entries = ProjectCompiler.Compile(source.Project, source.Assets);
        var properties = new JsonObject
        {
            ["targetname"] = "tick", ["Interval"] = 23, ["Enabled"] = false,
            [key] = ProjectTemplate.Position(64, 48)
        };
        entries["entities/entities.json"] = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(
            new[] { new { ClassName = "logic_timer", Properties = properties } });
        using var package = new MemoryStream();
        ProjectCompiler.WriteArchive(entries, package);
        package.Position = 0;
        string path = PathFor("timer.xproject");
        ProjectStorage.Import(package, path);
        var document = MapDocument.Open(path);
        var timer = Assert.Single(document.Project.Entities);
        Assert.Equal((64d, 48d), (timer.X, timer.Y));

        void AssertCompiledOrigin(double x, double y)
        {
            var rebuilt = ProjectCompiler.Compile(document.Project, document.Assets);
            using var json = System.Text.Json.JsonDocument.Parse(rebuilt["entities/entities.json"]);
            var props = json.RootElement[0].GetProperty("Properties");
            var origin = Assert.Single(props.EnumerateObject(),
                p => p.Name.Equals("origin", StringComparison.OrdinalIgnoreCase)).Value;
            Assert.Equal(x, origin.GetProperty("x").GetDouble());
            Assert.Equal(y, origin.GetProperty("y").GetDouble());
        }

        AssertCompiledOrigin(64, 48);
        // Earlier editable projects can still contain a mixed-case spelling.
        document.UpdateEntity(timer.Id, entity =>
        {
            entity.Properties.Remove("origin");
            entity.Properties[key] = ProjectTemplate.Position(64, 48);
            entity.MoveTo(103.5, 128);
        });
        AssertCompiledOrigin(103.5, 128);
    }

    [Fact]
    public void LocalizedDialogueFilesAndImagesSurviveEditableImportAndRebuild()
    {
        var document = New();
        var entries = ProjectCompiler.Compile(document.Project, document.Assets);
        entries["Dialogs/Test.md"] = System.Text.Encoding.UTF8.GetBytes(
            ":::language en-US\nEnter!\n![X](Dialogs/portrait.png)\n:::language pt-BR\nEntre!");
        entries["Dialogs/portrait.png"] = [1, 2, 3];
        using var package = new MemoryStream();
        ProjectCompiler.WriteArchive(entries, package); package.Position = 0;
        string path = PathFor("dialogue.xproject");
        var imported = ProjectStorage.Import(package, path);
        var rebuilt = ProjectCompiler.Compile(imported, ProjectStorage.ReadAssets(imported, path));
        Assert.Equal(entries["Dialogs/Test.md"], rebuilt["Dialogs/Test.md"]);
        Assert.Equal(entries["Dialogs/portrait.png"], rebuilt["Dialogs/portrait.png"]);
        using var runtime = new MemoryStream(); ProjectCompiler.WriteArchive(rebuilt, runtime); runtime.Position = 0;
        var ready = LevelPackage.Read(runtime);
        Assert.Equal("pt-BR", XSharp.Dialogs.LocalizedDialogue.Parse(ready.DialogueSources["Dialogs/Test.md"]).Resolve("pt-BR").Language);
    }
    [Fact]
    public void AdapterDefinitionsRejectOverlappingAndUnrepresentableChoices()
    {
        var d = New();
        var definition = new EntityClassDefinition
        {
            Name = "enemy_example",
            RuntimeClass = "original_object",
            KeyValues = [new() { Name = "pattern", Mask = 14, Shift = 1, Choices = new() { ["A"] = 0, ["B"] = 7 } }]
        };
        d.Project.EntityClasses.Add(definition);
        d.Project.Validate();
        definition.KeyValues[0].Choices["Out of range"] = 8;
        Assert.Throws<InvalidDataException>(d.Project.Validate);
        definition.KeyValues[0].Choices.Remove("Out of range");
        definition.KeyValues.Add(new()
        {
            Name = "overlap",
            Type = "bool",
            Mask = 2,
            Nonzero = true
        });
        Assert.Throws<InvalidDataException>(d.Project.Validate);
        definition.KeyValues.RemoveAt(1);
        definition.KeyValues[0].Choices.Clear();
        Assert.Throws<InvalidDataException>(d.Project.Validate);
    }
    [Fact]
    public void NamedEditorClassesCompileThroughAdaptersAndPreserveTheirKeyvaluesOnReimport()
    {
        var d = New();
        var definition = new EntityClassDefinition
        {
            Name = "enemy_scriver",
            RuntimeClass = "original_object",
            Defaults = new() { ["game"] = "X2", ["id"] = 9, ["subid"] = 0 },
            KeyValues = [new() { Name = "facing", Mask = 64, Nonzero = true, Choices = new() { ["Left"] = 0, ["Right"] = 1 } }, new() { Name = "behavior", Mask = 15, Nonzero = true, Choices = new() { ["Jumping"] = 0, ["Proximity drilling"] = 1 } }]
        };
        var entity = new ProjectEntity { ClassName = "enemy_scriver", X = 80, Y = 96, RuntimeProperties = new() { ["subid"] = 0xA0 }, Properties = new() { ["facing"] = "Right", ["behavior"] = "Proximity drilling" } };
        d.AddEntity(entity, definition);
        d.Build(PathFor("named.xlevel"));
        using var input = File.OpenRead(PathFor("named.xlevel"));
        var package = LevelPackage.Read(input);
        var runtime = package.Entries["entities/entities.json"][0];
        Assert.Equal("original_object", runtime.GetProperty("ClassName").GetString());
        Assert.Equal("enemy_scriver", runtime.GetProperty("EditorClassName").GetString());
        Assert.Equal(0xE1, runtime.GetProperty("Properties").GetProperty("subid").GetInt32());
        Assert.False(runtime.GetProperty("Properties").TryGetProperty("behavior", out _));
        var imported = ProjectStorage.Import(PathFor("named.xlevel"), PathFor("named.xproject"));
        Assert.Equal("enemy_scriver", imported.Entities.Single().ClassName);
        Assert.Equal("Right", imported.Entities.Single().Properties["facing"]!.GetValue<string>());
        Assert.Equal(0xA0, imported.Entities.Single().RuntimeProperties["subid"]!.GetValue<int>());
        Assert.Single(imported.EntityClasses);
        var roundtrip = ProjectCompiler.Compile(imported, ProjectStorage.ReadAssets(imported, PathFor("named.xproject")));
        Assert.NotEmpty(roundtrip);
        d.Undo();
        Assert.Empty(d.Project.Entities);
        Assert.Empty(d.Project.EntityClasses);
        d.Redo();
        Assert.Single(d.Project.EntityClasses);
    }
    [Fact]
    public void AdapterKeyvalueDecodingPreservesUnknownNativeBitsUntilAnExplicitEdit()
    {
        var definition = new EntityClassDefinition
        {
            Name = "example",
            RuntimeClass = "original_object",
            Defaults = new() { ["game"] = "X1", ["id"] = 1, ["subid"] = 0 },
            KeyValues = [new() { Name = "upside_down", Type = "bool", Mask = 128, Nonzero = true }]
        };
        var entity = new ProjectEntity { ClassName = "example", RuntimeProperties = new() { ["subid"] = 0x95 } };
        Assert.Equal(true, EntityClassKeyValues.Value(entity, definition, definition.KeyValues[0]));
        Assert.Equal(0x95, EntityClassKeyValues.RuntimeProperties(entity, definition)["subid"]!.GetValue<int>());
        entity.Properties["upside_down"] = false;
        Assert.Equal(0x15, EntityClassKeyValues.RuntimeProperties(entity, definition)["subid"]!.GetValue<int>());
        definition.KeyValues = [new() { Name = "pattern", Type = "integer", Mask = 14, Shift = 1 }];
        entity.Properties.Clear();
        entity.Properties["pattern"] = int.MaxValue;
        Assert.Throws<InvalidDataException>(() => EntityClassKeyValues.RuntimeProperties(entity, definition));
        entity.Properties["pattern"] = -1;
        Assert.Throws<InvalidDataException>(() => EntityClassKeyValues.RuntimeProperties(entity, definition));
    }
    [Fact]
    public void EditorSpriteCompositionPreservesPivotsTransparencyAndLayerOffsets()
    {
        var a = new EntitySpriteFrame(2, 1, 1, 0, [0xFFFF0000, 0]);
        var b = new EntitySpriteFrame(1, 1, 0, 0, [0xFF00FF00]);
        var combined = EntitySpriteFrame.Compose(new[] { (a, 0d, 0d), (b, 2d, -1d) });
        Assert.Equal(4, combined.Width);
        Assert.Equal(2, combined.Height);
        Assert.Equal(1, combined.PivotX);
        Assert.Equal(1, combined.PivotY);
        Assert.Equal(0xFF00FF00u, combined.Pixels[3]);
        Assert.Equal(0xFFFF0000u, combined.Pixels[4]);
        Assert.Equal(0u, combined.Pixels[5]);
    }
    [Fact]
    public void EntityAudioSelectionUpdatesAmbientCacheIdentityWithoutChangingLevelMusicOrRouting()
    {
        var d = New();
        d.Project.Metadata["music"] = new JsonObject { ["file"] = "OST/level.mp3" };
        var entity = new ProjectEntity
        {
            ClassName = "ambient_generic",
            Properties = new()
            {
                ["file"] = "X1/old.wav",
                ["name"] = "old-cache",
                ["SoundName"] = "old-override",
                ["StopTime"] = 10,
                ["LoopTime"] = 3,
                ["channel"] = 4,
                ["startSilent"] = true,
                ["targetname"] = "speaker"
            },
            Outputs = [new() { Output = "OnSpawn", Target = "!self", Input = "PlaySound" }]
        };
        d.AddEntity(entity);
        var before = LevelProject.Clone(d.Project.Entities.Single());
        EntityAudioAssets.Apply(d, entity.Id, "file", "Native\\X2\\Sfx\\Common\\shot.flac");
        var changed = d.Project.Entities.Single();
        Assert.Equal("Native/X2/Sfx/Common/shot.flac", changed.Properties["file"]!.GetValue<string>());
        Assert.False(changed.Properties.ContainsKey("SoundName"));
        Assert.Equal(-1, changed.Properties["stopTime"]!.GetValue<int>());
        Assert.Equal(-1, changed.Properties["loopTime"]!.GetValue<int>());
        Assert.Equal(4, changed.Properties["channel"]!.GetValue<int>());
        Assert.Equal("speaker", changed.TargetName);
        Assert.Equal(before.Outputs[0].Id, changed.Outputs[0].Id);
        Assert.Equal("OST/level.mp3", d.Project.Metadata["music"]!["file"]!.GetValue<string>());
        ProjectCompiler.Compile(d.Project, d.Assets);
        d.Save();
        var restored = MapDocument.Open(d.FilePath);
        Assert.Equal(changed.Properties.ToJsonString(), restored.Project.Entities.Single().Properties.ToJsonString());
        d.Undo();
        Assert.Equal(before.Properties.ToJsonString(), d.Project.Entities.Single().Properties.ToJsonString());
        d.Redo();
        var saved = d.Project.Entities.Single().Properties.ToJsonString();
        EntityAudioAssets.Apply(d, entity.Id, "file", "Native/X2/Sfx/Common/shot.flac");
        d.Undo();
        Assert.Equal(before.Properties.ToJsonString(), d.Project.Entities.Single().Properties.ToJsonString());
        d.Redo();
        Assert.Equal(saved, d.Project.Entities.Single().Properties.ToJsonString());
    }
    [Fact]
    public void AudioAssetHintsAreExplicitAndInvalidEntityPathsDoNotModifyHistory()
    {
        Assert.True(EntityAudioAssets.IsAudioProperty("ambient_generic", "file"));
        Assert.False(EntityAudioAssets.IsAudioProperty("ambient_generic", "SoundName"));
        Assert.True(EntityAudioAssets.IsAudioProperty("custom", "Clip", typeof(AudioPropertyProbe).GetProperty(nameof(AudioPropertyProbe.Clip))));
        Assert.False(EntityAudioAssets.IsAudioProperty("custom", "SoundName", typeof(AudioPropertyProbe).GetProperty(nameof(AudioPropertyProbe.SoundName))));
        var d = New();
        var entity = new ProjectEntity { ClassName = "point_console", Properties = new() { ["message"] = "Unchanged" } };
        d.AddEntity(entity);
        d.Save();
        Assert.Throws<InvalidDataException>(() => EntityAudioAssets.Apply(d, entity.Id, "Clip", "../escape.wav"));
        Assert.False(d.Dirty);
        Assert.Throws<InvalidDataException>(() => EntityAudioAssets.Apply(d, entity.Id, "Clip", "tiles/image.png"));
        Assert.False(d.Dirty);
        EntityAudioAssets.Apply(d, entity.Id, "Clip", "Custom/sample.mp3");
        Assert.Equal("Custom/sample.mp3", d.Project.Entities.Single().Properties["Clip"]!.GetValue<string>());
        d.Undo();
        Assert.False(d.Dirty);
        Assert.Equal("Unchanged", d.Project.Entities.Single().Properties["message"]!.GetValue<string>());
    }
    private sealed class AudioPropertyProbe
    {
        [XSharp.Engine.Entities.AudioAsset] public string Clip { get; set; } = "";
        public string SoundName { get; set; } = "";
    }
    [Fact]
    public void AudioLibraryFindsFormatsGroupsAssetsAndDeduplicatesManifestAliasesWithoutDecoding()
    {
        string library = PathFor("Sounds"), music = Path.Combine(library, "Native/X1/Music");
        Directory.CreateDirectory(music);
        File.WriteAllBytes(Path.Combine(music, "theme.flac"), [1]);
        Directory.CreateDirectory(Path.Combine(library, "OST/X2"));
        File.WriteAllBytes(Path.Combine(library, "OST/X2/Track.MP3"), [1]);
        Directory.CreateDirectory(Path.Combine(library, "Native/X1/Sfx"));
        File.WriteAllBytes(Path.Combine(library, "Native/X1/Sfx/hit.wav"), [1]);
        var entry = new JsonObject
        {
            ["id"] = 1,
            ["file"] = "theme.flac",
            ["sampleRate"] = 32000,
            ["audioFrames"] = 64000,
            ["lossless"] = true,
            ["sha256"] = "fixture",
            ["pcmSha256"] = "fixture",
            ["loop"] = new JsonObject { ["startFrame"] = 16000, ["endFrameExclusive"] = 64000 }
        };
        var alias = entry.DeepClone();
        alias["id"] = 2;
        File.WriteAllText(Path.Combine(music, "manifest.json"), new JsonObject { ["schema"] = 3, ["entries"] = new JsonArray(entry, alias) }.ToJsonString());
        var result = AudioLibrary.Scan(library);
        Assert.Empty(result.Warnings);
        Assert.Equal(3, result.Entries.Count);
        Assert.Equal(2, result.Entries.Count(e => e.Kind == "Music"));
        var native = result.Entries.Single(e => e.Format == "FLAC");
        Assert.Equal(2, native.Seconds);
        Assert.Equal(16000, native.Metadata!.Loop.StartFrame);
        File.WriteAllText(Path.Combine(library, "Native/X1/Sfx/manifest.json"), "{}");
        Assert.Single(AudioLibrary.Scan(library).Warnings);
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        Assert.Throws<OperationCanceledException>(() => AudioLibrary.Scan(library, cancelled.Token));
    }
    [Fact]
    public void ChoosingMusicWritesRelativePathAndManifestDefaultsAsOneUndoablePersistentChange()
    {
        var d = New();
        var old = new JsonObject { ["file"] = "OST/old.mp3", ["name"] = "Old", ["stopTime"] = 83, ["loopTime"] = 50, ["custom"] = "Preserved" };
        d.Project.Metadata["music"] = old.DeepClone();
        AudioLibrary.ApplyMusic(d, new("OST/old.mp3", "unused", "Music", null));
        Assert.False(d.CanUndo);
        Assert.True(JsonNode.DeepEquals(old, d.Project.Metadata["music"]));
        AudioLibrary.ApplyMusic(d, new("Native/X2/Music/theme.flac", "unused-for-authoring", "Music", null));
        Assert.Equal("Native/X2/Music/theme.flac", d.Project.Metadata["music"]!["file"]!.GetValue<string>());
        Assert.Equal(-1, d.Project.Metadata["music"]!["stopTime"]!.GetValue<int>());
        Assert.Equal(-1, d.Project.Metadata["music"]!["loopTime"]!.GetValue<int>());
        Assert.Equal("Preserved", d.Project.Metadata["music"]!["custom"]!.GetValue<string>());
        d.Undo();
        Assert.True(JsonNode.DeepEquals(old, d.Project.Metadata["music"]));
        d.Redo();
        d.Save();
        var loaded = MapDocument.Open(d.FilePath);
        Assert.True(JsonNode.DeepEquals(d.Project.Metadata["music"], loaded.Project.Metadata["music"]));
        ProjectCompiler.Compile(loaded.Project, loaded.Assets);
    }
    [Fact]
    public void SettingsCommandsPreserveImportedFieldsAndAreAtomicUndoableAndPersistent()
    {
        var d = New();
        d.Project.Metadata["custom"] = new JsonObject { ["author"] = "Preserved" };
        d.Project.Checkpoints[0]!["nativeRecord"] = "AABB";
        LevelSettingsEditor.Edit(d, "Metadata", p => { p.Name = "Visual map"; p.Metadata["music"] = new JsonObject { ["file"] = "OST/theme.flac", ["stopTime"] = 20, ["loopTime"] = 5 }; });
        Assert.Equal("Visual map", d.Project.Name);
        Assert.Equal("Preserved", d.Project.Metadata["custom"]!["author"]!.GetValue<string>());
        d.Undo();
        Assert.Equal("Test", d.Project.Name);
        Assert.False(d.Project.Metadata.ContainsKey("music"));
        d.Redo();
        LevelSettingsEditor.SetBounds(d, 0, null, new(32, 48, 300, 224));
        Assert.Equal(new CameraRegion(32, 48, 300, 224), LevelSettingsEditor.Bounds(d.Project.Checkpoints[0]!["boundingBox"]));
        Assert.Equal("AABB", d.Project.Checkpoints[0]!["nativeRecord"]!.GetValue<string>());
        d.Save();
        var copy = MapDocument.Open(d.FilePath);
        Assert.Equal(d.Project.Checkpoints.ToJsonString(), copy.Project.Checkpoints.ToJsonString());
        using var stream = new MemoryStream();
        ProjectCompiler.WriteArchive(ProjectCompiler.Compile(d.Project, d.Assets), stream);
        stream.Position = 0;
        var package = LevelPackage.Read(stream);
        package.ValidateForRuntime();
        Assert.Equal(5, package.Entries["level.json"].GetProperty("music").GetProperty("loopTime").GetInt32());
    }
    [Fact]
    public void CheckpointManagementRenumbersTriggerReferencesInTheSameUndoStep()
    {
        var d = New();
        Assert.Equal(1, LevelSettingsEditor.AddCheckpoint(d, 0));
        Assert.Equal(2, LevelSettingsEditor.AddCheckpoint(d));
        var trigger = new ProjectEntity { ClassName = "trigger_checkpoint", X = 120, Y = 80, Properties = new() { ["id"] = 2 } };
        d.AddEntity(trigger);
        LevelSettingsEditor.RemoveCheckpoint(d, 1);
        Assert.Equal(2, d.Project.Checkpoints.Count);
        Assert.Equal(1, d.Project.Entities.Single().Properties["id"]!.GetValue<int>());
        d.Undo();
        Assert.Equal(3, d.Project.Checkpoints.Count);
        Assert.Equal(2, d.Project.Entities.Single().Properties["id"]!.GetValue<int>());
        var before = d.Project.Checkpoints.ToJsonString();
        Assert.Throws<InvalidDataException>(() => LevelSettingsEditor.RemoveCheckpoint(d, 2));
        Assert.Equal(before, d.Project.Checkpoints.ToJsonString());
    }
    [Theory]
    [InlineData("trigger_checkpoint_once", "Checkpoint")]
    [InlineData("trigger_checkpoint_splitter", "checkpoint")]
    public void CheckpointReferenceFollowsRenumberingAndNamedTargetsArePreserved(string name, string key)
    {
        var d = New();
        LevelSettingsEditor.AddCheckpoint(d);
        LevelSettingsEditor.AddCheckpoint(d);
        d.AddEntity(new ProjectEntity { ClassName = name, Properties = new() { [key] = "2" } });
        d.AddEntity(new ProjectEntity { ClassName = name, Properties = new() { [key] = "next_room" } });
        LevelSettingsEditor.RemoveCheckpoint(d, 1);
        Assert.Equal("1", d.Project.Entities[0].Properties[key]!.ToString());
        Assert.Equal("next_room", d.Project.Entities[1].Properties[key]!.ToString());
        Assert.Throws<InvalidDataException>(() => LevelSettingsEditor.RemoveCheckpoint(d, 1));
        d.Undo();
        Assert.Equal("2", d.Project.Entities[0].Properties[key]!.ToString());
        Assert.Equal(3, d.Project.Checkpoints.Count);
    }

    [Fact]
    public void CameraTriggerBoundsKeepLegacyKeyExtensionsAndAuthoredPositionAligned()
    {
        var d = New();
        var trigger = new ProjectEntity
        {
            ClassName = "trigger_camera_lock",
            X = 16,
            Y = 32,
            Properties = new()
            {
                ["boudingBox"] = LevelSettingsEditor.Box(new(16, 32, 256, 224)),
                ["extensions"] = new JsonArray(ProjectTemplate.Position(500, 300))
            }
        };
        d.AddEntity(trigger);
        LevelSettingsEditor.SetBounds(d, null, trigger.Id, new(40, 56, 400, 300));
        var changed = d.Project.Entities.Single();
        Assert.Equal(40, changed.X);
        Assert.True(changed.Properties.ContainsKey("boudingBox"));
        Assert.Equal(500, LevelSettingsEditor.Number(changed.Properties["extensions"]![0]!["x"]));
        d.Undo();
        Assert.Equal(16, d.Project.Entities.Single().X);
        d.Redo();
        var entries = ProjectCompiler.Compile(d.Project, d.Assets);
        using var json = System.Text.Json.JsonDocument.Parse(entries["entities/entities.json"]);
        Assert.Equal(40, json.RootElement[0].GetProperty("Properties").GetProperty("boudingBox").GetProperty("origin").GetProperty("x").GetDouble());
    }
    [Fact]
    public void InvalidSettingsAndInvalidMusicNeverChangeTheDocumentOrHistory()
    {
        var d = New();
        Assert.False(d.Dirty);
        Assert.Throws<InvalidDataException>(() => LevelSettingsEditor.SetBounds(d, 0, null, new(0, 0, 0, 224)));
        Assert.Throws<InvalidDataException>(() => LevelSettingsEditor.Edit(d, "Bad music", p => p.Metadata["music"] = new JsonObject { ["file"] = "music.wav", ["stopTime"] = 10, ["loopTime"] = 20 }));
        Assert.False(d.Dirty);
        Assert.False(d.CanUndo);
        Assert.False(d.Project.Metadata.ContainsKey("music"));
        var region = LevelSettingsEditor.Bounds(new JsonObject { ["origin"] = ProjectTemplate.Position(100, 200), ["mins"] = ProjectTemplate.Position(-10, -20), ["maxs"] = ProjectTemplate.Position(300, 400) });
        Assert.Equal(new CameraRegion(90, 180, 310, 420), region);
    }
    [Fact]
    public void IndexedSheetImportRoundTripsColorsBanksAndMirroringWithoutDevices()
    {
        var pixels = new uint[32 * 16];
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 32; x++)
                pixels[y * 32 + x] = x % 8 == 0 ? 0 : 0xFF000000 | (uint) (x * 7 / 8 * 40) << 16 | 0x003355;
        var imported = IndexedTilesheet.Import(pixels, 32, 16, "TestArt");
        var preview = new TilemapPreview(imported.Assets, imported.Tilemap);
        Assert.Equal(2, preview.Count);
        for (int map = 0; map < 2; map++)
        {
            var actual = preview.Pixels(map);
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                    Assert.Equal(pixels[y * 32 + map * 16 + x], actual[y * 16 + x]);
        }
        var d = New();
        foreach (var item in imported.Assets)
            d.Assets[item.Key] = item.Value;
        d.Project.Layers[0].Tilemap = imported.Tilemap;
        d.Project.Layers[0].Cells = Enumerable.Repeat(0, d.Project.Width * d.Project.Height).ToArray();
        Assert.NotEmpty(ProjectCompiler.Compile(d.Project, d.Assets));
        preview.Maps[0]!["cells"]![0]![0]!["mirrored"] = true;
        var mirrored = preview.Pixels(0);
        Assert.Equal(pixels[7], mirrored[0]);
        Assert.Equal(pixels[0], mirrored[7]);
    }
    [Fact]
    public void IndexedSheetReportsUnsupportedColorCountsAndIndependentLayerRectanglesUndo()
    {
        Assert.Throws<InvalidDataException>(() => IndexedTilesheet.Import(new uint[256], 17, 16, "bad"));
        var colors = Enumerable.Range(0, 256).Select(i => 0xFF000000u | (uint) i).ToArray();
        Assert.Throws<InvalidDataException>(() => IndexedTilesheet.Import(colors, 16, 16, "too_many_colors"));
        var d = New(16, 16);
        var background = d.Project.Layers[1];
        background.Width = 32;
        background.Height = 16;
        background.Cells = Enumerable.Repeat(-1, 512).ToArray();
        d.Rectangle(background.Name, 22, 2, 25, 3, 1);
        Assert.Equal(1, background.Cells[2 * 32 + 25]);
        d.Undo();
        Assert.Equal(-1, background.Cells[2 * 32 + 25]);
    }
    [Fact]
    public void TerrainPatternEditsRebuildExistingCellsAndUndoRestoresTheirOriginalVariation()
    {
        var d = New();
        var terrain = new TerrainSet { Tiles = Enumerable.Range(0, 16).ToDictionary(i => i, _ => 1) };
        d.Project.Terrains.Add(terrain);
        d.PaintTerrain("ForegroundLayout", 2, 3, terrain.Id);
        d.PaintTerrain("ForegroundLayout", 3, 3, terrain.Id);
        d.Project.Layers[0].Cells[3 * 32 + 2] = 3; // An imported variation need not be the old pattern's canonical tile.
        var next = LevelProject.Clone(terrain);
        next.Tiles[2] = 4;
        d.UpdateTerrain(next);
        Assert.Equal(4, d.Project.Layers[0].Cells[3 * 32 + 2]);
        d.Undo();
        Assert.Equal(3, d.Project.Layers[0].Cells[3 * 32 + 2]);
        d.Redo();
        Assert.Equal(4, d.Project.Layers[0].Cells[3 * 32 + 2]);
    }
    [Fact]
    public void TileDefinitionFilesExportReferencedGraphicsAndPreserveCategoriesAndNames()
    {
        var d = New();
        var definitions = TileDefinitions.FromTilemap(d.Assets, d.Project.Layers[0].Tilemap);
        definitions.Name = "Reusable snow";
        definitions.Names[1] = "Snow floor";
        definitions.Categories.Add(new()
        {
            Name = "My terrain/Snow",
            Tiles = [1]
        });
        string library = PathFor("Snow.xtileset.json");
        definitions.Export(library, d.Assets);
        var loaded = TileDefinitions.Load(library);
        Assert.Equal("Snow floor", loaded.Names[1]);
        Assert.Contains(loaded.Categories, c => c.Name == "My terrain/Snow" && c.Tiles.SequenceEqual(new[] { 1 }));
        var resources = loaded.ReadResources(library);
        Assert.Equal(3, resources.Count);
        Assert.Equal(new TilemapPreview(d.Assets, definitions.Tilemap).Pixels(1), new TilemapPreview(resources, loaded.Tilemap).Pixels(1));
        Assert.Contains(d.Project.Assets, a => a.Entry.EndsWith(TileDefinitions.Extension));
        Assert.Equal("Hazards", TileDefinitions.Category(0x3F));
        Assert.Equal("Environment/Mud", TileDefinitions.Category(0x11));
        loaded.Categories[0].Tiles = [1024];
        Assert.Throws<InvalidDataException>(() => loaded.Validate(5));
    }
    [Fact]
    public void UnchangedInspectorEditsStayCleanAndInvalidTileDefinitionsCannotReplaceABuild()
    {
        var d = New();
        var entity = new ProjectEntity();
        d.AddEntity(entity);
        d.Save();
        int changes = 0;
        d.Changed += () => changes++;
        d.UpdateEntity(entity.Id, _ => { });
        Assert.False(d.Dirty);
        Assert.Equal(0, changes);
        string output = PathFor("protected.xlevel");
        d.Build(output);
        byte[] before = File.ReadAllBytes(output);
        string entry = d.Assets.Keys.Single(k => k.EndsWith(TileDefinitions.Extension));
        var definitions = TileDefinitions.Read(d.Assets[entry]);
        definitions.Categories[0].Tiles = [999];
        d.Assets[entry] = definitions.Bytes();
        Assert.Throws<InvalidDataException>(() => d.Build(output));
        Assert.Equal(before, File.ReadAllBytes(output));
    }
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-level-editing-" + Guid.NewGuid().ToString("N"));
    private string PathFor(string name)
    {
        return Path.Combine(root, name);
    }

    private MapDocument New(int width = 32, int height = 16)
    {
        string path = PathFor(Guid.NewGuid().ToString("N") + ".xproject");
        return new(ProjectTemplate.Create(path, "Test", width, height), path);
    }

    [Fact]
    public void NewProjectHasExternalAssetsAndBuildsADeterministicPlayableRuntimePackage()
    {
        var document = New();
        string one = PathFor("one.xlevel"), two = PathFor("two.xlevel");
        document.Build(one);
        document.Build(two);
        Assert.Equal(File.ReadAllBytes(one), File.ReadAllBytes(two));
        var json = File.ReadAllText(document.FilePath);
        Assert.Contains("xsharp.level-project", json);
        Assert.DoesNotContain("\"pixels\"", json);
        Assert.All(document.Project.Assets, a => Assert.True(File.Exists(ProjectStorage.AssetPath(document.FilePath, a))));
        using var input = File.OpenRead(one);
        var package = LevelPackage.Read(input);
        package.ValidateForRuntime();
        Assert.Equal(0x3B, package.Resources("tilemaps").Single().GetProperty("maps")[1].GetProperty("collision").GetInt32());
        Assert.Equal(1, package.Entries["checkpoints/checkpoints.json"].GetArrayLength());
    }
    [Fact]
    public void ImportBuildPreservesAtlasPixelsAndCellGeometryAndRetainsSeparateScriptSources()
    {
        var original = New(35, 19);
        original.Paint("ForegroundLayout", 2, 2, 4);
        original.Project.Assets.Add(new()
        {
            Entry = "scripts/helper.lua",
            File = Path.GetFileNameWithoutExtension(original.FilePath) + ".assets/scripts/helper.lua"
        });
        original.Assets.Add("scripts/helper.lua", System.Text.Encoding.UTF8.GetBytes("function Value() return 7 end"));
        original.Save();
        original.Build(PathFor("source.xlevel"));
        string importedPath = PathFor("imported.xproject");
        var imported = ProjectStorage.Import(PathFor("source.xlevel"), importedPath);
        var document = new MapDocument(imported, importedPath);
        document.Build(PathFor("rebuilt.xlevel"));
        Assert.Equal(4, imported.Layers[0].Cells[2 * imported.Width + 2]);
        Assert.Contains(imported.Assets, a => a.Entry == "scripts/helper.lua" && File.ReadAllText(ProjectStorage.AssetPath(importedPath, a)).Contains("return 7"));
        using var before = File.OpenRead(PathFor("source.xlevel"));
        using var after = File.OpenRead(PathFor("rebuilt.xlevel"));
        Assert.Equal(new LevelAtlas(LevelPackage.Read(before), ["ForegroundTilemap"]).Pixels, new LevelAtlas(LevelPackage.Read(after), ["ForegroundTilemap"]).Pixels);
    }
    [Fact]
    public void SparseStrokeUndoRedoKeepsSavedDirtyStateAndBranchesHistory()
    {
        var d = New();
        Assert.False(d.Dirty);
        var layer = d.Project.Layers[0];
        d.BeginStroke();
        d.Line(layer.Name, 1, 1, 8, 1, 2);
        d.Paint(layer.Name, 8, 1, 3);
        d.EndStroke();
        Assert.True(d.Dirty);
        Assert.Equal(3, layer.Cells[40]);
        d.Undo();
        Assert.False(d.Dirty);
        Assert.Equal(-1, layer.Cells[40]);
        d.Redo();
        d.Save();
        Assert.False(d.Dirty);
        d.Undo();
        Assert.True(d.Dirty);
        d.Paint(layer.Name, 0, 0, 1);
        Assert.False(d.CanRedo);
    }
    [Fact]
    public void TerrainBrushReflowsNeighborsAndUndoRestoresBothMapsAndTerrainMembership()
    {
        var d = New();
        var terrain = new TerrainSet { Tiles = Enumerable.Range(0, 16).ToDictionary(i => i, i => i) };
        d.Project.Terrains.Add(terrain);
        d.BeginStroke();
        d.PaintTerrain("ForegroundLayout", 4, 4, terrain.Id);
        d.PaintTerrain("ForegroundLayout", 5, 4, terrain.Id);
        d.EndStroke();
        var l = d.Project.Layers[0];
        Assert.Equal(2, l.Cells[4 * 32 + 4]);
        Assert.Equal(8, l.Cells[4 * 32 + 5]);
        d.Paint(l.Name, 5, 4, -1);
        Assert.Equal(0, l.Cells[4 * 32 + 4]);
        d.Undo();
        Assert.Equal(2, l.Cells[4 * 32 + 4]);
        d.Undo();
        Assert.Empty(l.TerrainCells);
        Assert.Equal(-1, l.Cells[4 * 32 + 4]);
    }
    [Fact]
    public void RectangleFloodFillAndStampRespectBoundsAndUndoAsSingleEdits()
    {
        var d = New();
        var layer = d.Project.Layers[0];
        d.Rectangle(layer.Name, 2, 2, 6, 6, 2);
        d.Fill(layer.Name, 3, 3, 4);
        Assert.Equal(25, layer.Cells.Count(i => i == 4));
        d.Undo();
        Assert.Equal(25, layer.Cells.Count(i => i == 2));
        var stamp = d.Copy(layer.Name, 2, 2, 5, 5);
        d.Paste(layer.Name, 31, 0, stamp);
        Assert.Equal(2, layer.Cells[31]);
        d.Undo();
        Assert.Equal(-1, layer.Cells[31]);
        layer.Locked = true;
        Assert.Throws<InvalidOperationException>(() => d.Paint(layer.Name, 0, 0, 2));
    }
    [Fact]
    public void EntityPropertiesAndOutputsPersistAndParticipateInUndoRedo()
    {
        var d = New();
        var e = new ProjectEntity { Properties = new() { ["targetname"] = "log", ["message"] = "hello" } };
        d.AddEntity(e);
        d.UpdateEntity(e.Id, item => { item.X = 80; item.Outputs.Add(new() { Output = "OnLogged", Target = "log", Input = "Log", Parameter = "done", Delay = 0.5, Once = true }); });
        d.Undo();
        Assert.Empty(d.Project.Entities.Single().Outputs);
        d.Redo();
        d.Save();
        var loaded = MapDocument.Open(d.FilePath);
        Assert.Equal(80, loaded.Project.Entities.Single().X);
        Assert.True(loaded.Project.Entities.Single().Outputs.Single().Once);
        d.RemoveEntity(e.Id);
        Assert.Empty(d.Project.Entities);
        d.Undo();
        Assert.Single(d.Project.Entities);
    }
    [Fact]
    public void SourceAssetEditsUndoAndSaveAsCopiesAssetsWithoutChangingOriginalFiles()
    {
        var d = New();
        string source = d.Project.Assets.First(a => a.Entry.StartsWith("tilemaps/")).Entry;
        d.UpdateJsonAsset(source, node => node["maps"]![1]!["collision"] = 0x53);
        d.Undo();
        d.Redo();
        string original = d.FilePath;
        d.Save(PathFor("copy.xproject"));
        Assert.NotEqual(original, d.FilePath);
        Assert.False(d.Dirty);
        Assert.Equal(0x53, JsonNode.Parse(d.Assets[source])!["maps"]![1]!["collision"]!.GetValue<int>());
        var old = MapDocument.Open(original);
        Assert.Equal(0x3B, JsonNode.Parse(old.Assets[source])!["maps"]![1]!["collision"]!.GetValue<int>());
    }
    [Fact]
    public void BrokenBuildNeverReplacesThePreviousRuntimePackageOrSourceProject()
    {
        var d = New();
        string target = PathFor("game.xlevel");
        d.Build(target);
        byte[] old = File.ReadAllBytes(target);
        d.Paint("ForegroundLayout", 0, 0, 10000);
        Assert.ThrowsAny<Exception>(() => d.Build(target));
        Assert.Equal(old, File.ReadAllBytes(target));
        Assert.Throws<IOException>(() => d.Build(d.FilePath));
    }
    [Fact]
    public void ImportAndEditingRetainIndependentBackgroundDimensionsAndNativeStageIdentity()
    {
        var d = New();
        var background = d.Project.Layers[1];
        background.Width = 16;
        background.Height = 16;
        background.Cells = Enumerable.Repeat(-1, 256).ToArray();
        d.Paint(background.Name, 15, 15, 1);
        d.Paint(background.Name, 16, 15, 1);
        d.Build(PathFor("sizes.xlevel"));
        using (var input = File.OpenRead(PathFor("sizes.xlevel")))
        {
            var package = LevelPackage.Read(input);
            Assert.Equal(8, package.Stage);
            Assert.False(package.NativeControllersEnabled);
        }
        var imported = ProjectStorage.Import(PathFor("sizes.xlevel"), PathFor("sizes.xproject"));
        Assert.Equal(16, imported.Layers[1].Width);
        Assert.Equal(256, imported.Layers[1].Cells.Length);
        Assert.Equal(1, imported.Layers[1].Cells[^1]);
    }
    [Theory]
    [InlineData(LevelExportFormat.Runtime)]
    [InlineData(LevelExportFormat.Editable)]
    [InlineData(LevelExportFormat.Both)]
    public void ExportToolSupportsRuntimeEditableAndBothFormatsWithoutChangingTheInput(LevelExportFormat format)
    {
        var d = New();
        string original = PathFor("original.xlevel");
        d.Build(original);
        byte[] bytes = File.ReadAllBytes(original);
        using var input = File.OpenRead(original);
        var result = LevelExport.Convert(input, PathFor("converted.xlevel"), format);
        Assert.True(input.CanRead);
        Assert.Equal(bytes, File.ReadAllBytes(original));
        Assert.Equal(format != LevelExportFormat.Editable, result.RuntimeFile != null);
        Assert.Equal(format != LevelExportFormat.Runtime, result.ProjectFile != null);
        if (result.RuntimeFile != null)
            Assert.Equal(bytes, File.ReadAllBytes(result.RuntimeFile));
        if (result.ProjectFile != null)
        {
            var project = MapDocument.Open(result.ProjectFile);
            project.Build(PathFor("recompiled.xlevel"));
            Assert.NotEmpty(project.Project.Assets);
        }
    }
    [Fact]
    public void BomPrefixedNativeAssetsRemainEditableAndExamplesShareAssets()
    {
        var d = New();
        string tilemap = d.Project.Assets.First(a => a.Entry.StartsWith("tilemaps/")).Entry;
        d.Assets[tilemap] = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(d.Assets[tilemap]).ToArray();
        d.UpdateJsonAsset(tilemap, node => node["maps"]![1]!["collision"] = 0x53);
        d.Undo();
        d.Save();
        d.Build(PathFor("template.xlevel"));
        var examples = ProjectExamples.CreatePenguin(PathFor("template.xlevel"), PathFor("examples"));
        var full = MapDocument.Open(examples.Full);
        var practice = MapDocument.Open(examples.Practice);
        Assert.Equal(64, practice.Project.Width);
        Assert.Equal(2, practice.Project.Entities.Count);
        Assert.Equal(2, practice.Project.Entities.Single(e => e.ClassName == "logic_timer").Outputs.Count);
        foreach (var asset in practice.Project.Assets)
            Assert.Equal(ProjectStorage.AssetPath(examples.Full, full.Project.Assets.Single(a => a.Entry == asset.Entry)), ProjectStorage.AssetPath(examples.Practice, asset));
        practice.Build(PathFor("practice.xlevel"));
    }
    [Fact]
    public void ImportedCameraTriggersUseTheirBoundsOriginAndMovingThemPreservesTheirShape()
    {
        var d = New();
        d.AddEntity(new()
        {
            ClassName = "trigger_camera_lock",
            X = 32,
            Y = 48,
            Properties = new()
            {
                ["boudingBox"] = new JsonObject { ["origin"] = ProjectTemplate.Position(32, 48), ["mins"] = ProjectTemplate.Position(0, 0), ["maxs"] = ProjectTemplate.Position(31, 64) },
                ["extensions"] = new JsonArray(ProjectTemplate.Position(0, 128))
            }
        });
        d.Build(PathFor("camera.xlevel"));
        var imported = ProjectStorage.Import(PathFor("camera.xlevel"), PathFor("camera.xproject"));
        Assert.Equal(32, imported.Entities.Single().X);
        Assert.Equal(48, imported.Entities.Single().Y);
        imported.Entities.Single().X = 80;
        new MapDocument(imported, PathFor("camera.xproject")).Build(PathFor("moved.xlevel"));
        using var stream = File.OpenRead(PathFor("moved.xlevel"));
        var props = LevelPackage.Read(stream).Entries["entities/entities.json"][0].GetProperty("Properties");
        Assert.False(props.TryGetProperty("origin", out _));
        Assert.Equal(80, props.GetProperty("boudingBox").GetProperty("origin").GetProperty("x").GetDouble());
    }
    [Theory]
    [InlineData(0, 16)]
    [InlineData(4097, 16)]
    [InlineData(4096, 4096)]
    public void RejectsInvalidDimensionsBeforeSaving(int width, int height)
    {
        var p = new LevelProject { Width = width, Height = height };
        Assert.Throws<InvalidDataException>(p.Validate);
    }
    public void Dispose()
    {
        if (Directory.Exists(root))
            Directory.Delete(root, true);
    }
}
