using System.Text.Json;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class PalettePreviewTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-palette-" + Guid.NewGuid().ToString("N"));
    private MapDocument Create()
    {
        string path = Path.Combine(root, "palette.xproject");
        ProjectTemplate.Create(path, "Preview", 64, 32);
        var document = MapDocument.Open(path);
        document.Project.Entities.Add(new ProjectEntity
        {
            ClassName = "env_palette_animation",
            Properties = new()
            {
                ["Program"] = "animations/test.json",
                ["ActivationBounds"] = LevelSettingsEditor.Box(new(200, 80, 32, 64)),
                ["AffectBackground"] = false
            }
        });
        document.Assets["animations/test.json"] = JsonSerializer.SerializeToUtf8Bytes(new PaletteAnimationData
        {
            FirstColor = 0, LoopFrame = 0,
            Frames = [new() { Duration = 2, Colors = [31, 0, 31] },
                      new() { Duration = 1, Colors = [31, 0, 0x7C00] }]
        });
        return document;
    }

    private const uint Red = 0xFFF80000u, Green = 0xFF00F800u, Blue = 0xFF0000F8u;

    private void CheckHorizontalSteps(params (double Offset, int DirtyBanks, uint? Color)[] steps)
    {
        var doc = Create();
        var actor = doc.Project.Entities.Last();
        actor.X = 200;
        actor.Y = 90;
        actor.Properties.Remove("ActivationBounds");
        actor.Properties["HorizontalStep"] = 128;
        doc.Assets["animations/test.json"] = JsonSerializer.SerializeToUtf8Bytes(new PaletteAnimationData
        {
            FirstColor = 2, LoopFrame = -1,
            Frames = [new() { Duration = 1, Colors = [31] },
                      new() { Duration = 1, Colors = [0x03E0] },
                      new() { Duration = 1, Colors = [0x7C00] }]
        });
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        var preview = new PalettePreview(doc);
        foreach (var (offset, dirtyBanks, color) in steps)
        {
            camera.MoveTarget(doc.Project, actor.X + offset, actor.Y);
            Assert.Equal(dirtyBanks, preview.Advance(camera));
            Assert.Equal(color, preview.Foreground[2]);
            Assert.Null(preview.Background[2]);
        }
    }

    [Theory]
    [InlineData(-64)]
    [InlineData(0)]
    [InlineData(0.75)]
    public void HorizontalStepUsesWholeTargetPixelsAndHoldsEachColorUntilTheNextThreshold(double initialOffset)
    {
        CheckHorizontalSteps(
            (initialOffset, 0, null), (127.75, 0, null), (127.75, 0, null),
            (128, 1, Red), (128, 0, Red), (-16, 0, Red), (255.75, 0, Red),
            (256, 1, Green), (256, 0, Green), (128, 0, Green), (383.75, 0, Green),
            (384, 1, Blue), (0, 0, Blue), (512, 0, Blue));
    }

    [Fact]
    public void HorizontalStepCatchesUpAtMostOneFramePerAdvanceAfterAJump()
    {
        CheckHorizontalSteps(
            (0, 0, null), (400, 1, Red), (400, 1, Green), (400, 1, Blue), (400, 0, Blue));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(384)]
    public void HorizontalStepDiscardsALateFirstObservationEvenAfterReturningLeft(int initialOffset)
    {
        CheckHorizontalSteps(
            (initialOffset, 0, null), (-1, 0, null), (0, 0, null), (128, 0, null), (384, 0, null));
    }

    [Fact]
    public void PresenceDoesNotConsumeAProgramStillWaitingForActivation()
    {
        var doc = Create();
        var properties = doc.Project.Entities.Last().Properties;
        properties["PresenceBounds"] = LevelSettingsEditor.Box(new(180, 80, 80, 64));
        properties["InitialDelay"] = 1;
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        var preview = new PalettePreview(doc);
        camera.MoveTarget(doc.Project, 160, 90);
        Assert.Equal(0, preview.Advance(camera));
        camera.MoveTarget(doc.Project, 200, 90);
        Assert.Equal(0, preview.Advance(camera));
        Assert.Equal(1, preview.Advance(camera));
        camera.MoveTarget(doc.Project, 260, 90);
        Assert.Equal(0, preview.Advance(camera));
        camera.MoveTarget(doc.Project, 200, 90);
        for (int i = 0; i < 4; i++) Assert.Equal(0, preview.Advance(camera));
        Assert.Equal(0xFFF80000u, preview.Foreground[2]);
    }

    [Fact]
    public void ImmediateProgramWritesOnceBeforeRetiringToTheLeft()
    {
        var doc = Create();
        var properties = doc.Project.Entities.Last().Properties;
        properties["InitializeImmediately"] = true;
        properties["RetireBeforeLeftBoundary"] = true;
        properties["SpawnOnNear"] = true;
        properties["SpawnOnCameraColumn"] = true;
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        camera.MoveTarget(doc.Project, 128, 90);
        var preview = new PalettePreview(doc);
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(0xFFF80000u, preview.Foreground[2]);
        Assert.Equal(0, preview.Advance(camera));
        for (int i = 0; i < 4; i++) Assert.Equal(0, preview.Advance(camera));
    }

    [Fact]
    public void RebindingRevealsHeldFrameUnderRetiredOverrideWithoutTicking()
    {
        var doc = Create();
        doc.Assets["animations/override.json"] = doc.Assets["animations/test.json"];
        doc.Project.Entities.Add(new ProjectEntity
        {
            ClassName = "env_palette_animation",
            Properties = new()
            {
                ["Program"] = "animations/override.json", ["StartFrame"] = 1,
                ["PresenceBounds"] = LevelSettingsEditor.Box(new(200, 80, 16, 64))
            }
        });
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        camera.MoveTarget(doc.Project, 200, 90);
        var preview = new PalettePreview(doc);
        preview.Advance(camera);
        Assert.Equal(0xFF0000F8u, preview.Foreground[2]);
        camera.MoveTarget(doc.Project, 216, 90);
        preview.Advance(camera);
        Assert.Equal(0xFF0000F8u, preview.Background[2]);
        preview.RebindPalettes();
        Assert.Null(preview.Background[2]);
        Assert.Null(preview.Foreground[0]);
        Assert.Equal(0xFFF80000u, preview.Foreground[2]);
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(0xFF0000F8u, preview.Foreground[2]);
    }

    [Fact]
    public void ClockPausesOutsideTargetAndDoesNotEditTileAssets()
    {
        var doc = Create();
        var map = new TilemapPreview(doc.Assets, "ForegroundTilemap");
        var original = map.Pixels(1);
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        var preview = new PalettePreview(doc);
        camera.MoveTarget(doc.Project, 199, 90);
        Assert.Equal(0, preview.Advance(camera));
        camera.MoveTarget(doc.Project, 200, 90);
        Assert.Equal(1, preview.Advance(camera));
        Assert.Null(preview.Foreground[0]);
        Assert.Null(preview.Background[2]);
        Assert.Equal(0xFFF80000u, map.Pixels(1, overrides: preview.Foreground)[0]);
        camera.MoveTarget(doc.Project, 232, 90);
        for (int i = 0; i < 8; i++) Assert.Equal(0, preview.Advance(camera));
        camera.MoveTarget(doc.Project, 231, 90);
        Assert.Equal(0, preview.Advance(camera));
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(0xFF0000F8u, map.Pixels(1, overrides: preview.Foreground)[0]);
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(0xFFF80000u, preview.Foreground[2]);
        Assert.Equal(original, map.Pixels(1));
        Assert.False(doc.Dirty);
    }

    [Fact]
    public void BadAndUnavailableProgramsDoNotBlockOtherTracks()
    {
        var doc = Create();
        var p = doc.Project.Entities.Last().Properties;
        p["StartFrame"] = 1;
        p["InitialDelay"] = 1;
        p["HorizontalOnly"] = true;
        foreach (string path in new[] { "bad", "missing", "locked" })
            doc.Project.Entities.Add(new ProjectEntity { ClassName = "env_palette_animation",
                Properties = new() { ["Program"] = path, ["RequiredWeapon"] = path == "locked" ? "triad_thunder" : "" } });
        doc.Assets["bad"] = "{\"Frames\":[null]}"u8.ToArray();
        var errors = new List<ProjectDiagnostic>();
        var preview = new PalettePreview(doc, errors.Add);
        Assert.Equal(2, errors.Count);
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        camera.MoveTarget(doc.Project, 201, 200);
        Assert.Equal(0, preview.Advance(camera));
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(0xFF0000F8u, preview.Foreground[2]);
    }

    [Theory]
    [InlineData(0, 0xFFF80000u)]
    [InlineData(512, 0xFF0000F8u)]
    public void CameraColumnSelectsTheStartingFrameAndSuppressesDuplicates(int left, uint expected)
    {
        var doc = Create();
        doc.Project.Entities.Clear();
        foreach (int x in new[] { 128, 640 })
            doc.Project.Entities.Add(new ProjectEntity
            {
                ClassName = "env_palette_animation", X = x, Y = 100,
                Properties = new()
                {
                    ["Program"] = "animations/test.json", ["SpawnOnNear"] = true,
                    ["SpawnOnCameraColumn"] = true, ["StartFrame"] = x == 128 ? 0 : 1
                }
            });
        doc.Project.Checkpoints[0]!["camera"] = ProjectTemplate.Position(left, 0);
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        var preview = new PalettePreview(doc);
        preview.Advance(camera);
        Assert.Equal(expected, preview.Background[2]);
        doc.Project.Checkpoints[0]!["camera"] = ProjectTemplate.Position(512 - left, 0);
        camera.Reset(doc.Project);
        preview.Advance(camera);
        Assert.Equal(0xFFF80000u, preview.Background[2]);
    }

    [Theory]
    [InlineData("X2", true, false, 200, 2)]
    [InlineData("X2", null, false, 200, 2)]
    [InlineData("X2", true, false, 199, 2)]
    [InlineData("X2", true, true, 200, 1)]
    [InlineData("X2", false, false, 200, 1)]
    [InlineData("X1", true, false, 200, 1)]
    [InlineData("X3", true, false, 200, 1)]
    public void CameraAdmissionPrecedesTheSpatialGateForOrdinaryX2Programs(
        string game, bool? column, bool immediate, int initialX, int firstWrite)
    {
        var doc = Create();
        doc.Project.Metadata["game"] = game;
        var actor = doc.Project.Entities.Last();
        actor.X = 128;
        actor.Y = 100;
        var p = actor.Properties;
        p["SpawnOnNear"] = true;
        if (column.HasValue) p["SpawnOnCameraColumn"] = column.Value;
        p["InitializeImmediately"] = immediate;
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        camera.MoveTarget(doc.Project, initialX, 90);
        var preview = new PalettePreview(doc);
        if (firstWrite == 2)
        {
            Assert.Equal(0, preview.Advance(camera));
            Assert.Null(preview.Foreground[2]);
            camera.MoveTarget(doc.Project, 200, 90);
        }
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(0xFFF80000u, preview.Foreground[2]);
        Assert.Equal(0, preview.Advance(camera));
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(0xFF0000F8u, preview.Foreground[2]);
    }

    [Theory]
    [InlineData(true, 0x35, 128, 200, true)]
    [InlineData(null, 0x35, 128, 200, true)]
    [InlineData(true, 0x35, 128, 199, true)]
    [InlineData(false, 0x35, 128, 200, false)]
    [InlineData(true, 0x36, 128, 200, false)]
    [InlineData(true, 0x35, 129, 200, false)]
    [InlineData(true, null, 128, 200, false)]
    public void X3CameraPaletteDefersOnlyTheMatchingNativePlacement(
        bool? native, int? selector, int eventX, int playerX, bool defer)
    {
        var doc = Create();
        doc.Project.Metadata["game"] = "X3";
        if (native.HasValue) doc.Project.Metadata["nativeControllers"] = native.Value;
        else doc.Project.Metadata.Remove("nativeControllers");
        if (selector.HasValue)
            doc.Assets["events/native.json"] = JsonSerializer.SerializeToUtf8Bytes(new[]
            {
                new { type = 1, id = 0x33, subtype = selector.Value, x = eventX, y = 100 }
            });
        var actor = doc.Project.Entities.Last();
        actor.X = 128;
        actor.Y = 100;
        const string program = "animations/palette-35.json";
        doc.Assets[program] = doc.Assets["animations/test.json"];
        actor.Properties["Program"] = program;
        actor.Properties["SpawnOnNear"] = true;
        actor.Properties["SpawnOnCameraColumn"] = true;
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        camera.MoveTarget(doc.Project, playerX, 100);
        var preview = new PalettePreview(doc);
        if (defer)
        {
            Assert.Equal(0, preview.Advance(camera));
            Assert.Null(preview.Foreground[2]);
            camera.MoveTarget(doc.Project, 200, 100);
        }
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(0xFFF80000u, preview.Foreground[2]);
        Assert.Equal(0, preview.Advance(camera));
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(0xFF0000F8u, preview.Foreground[2]);
    }

    [Theory]
    [InlineData("X3", true, true)]
    [InlineData("X3", true, false)]
    [InlineData("X3", false, true)]
    [InlineData("X2", true, true)]
    [InlineData("X1", true, false)]
    public void RebindingSkipsPausedNativeX3ColorsEvenBeforeTheNextPreviewTick(string game, bool native, bool tickOutside)
    {
        var doc = Create();
        doc.Project.Metadata["game"] = game;
        doc.Project.Metadata["nativeControllers"] = native;
        doc.Assets["events/native.json"] = JsonSerializer.SerializeToUtf8Bytes(new[]
        {
            new { type = 1, id = 0x33, subtype = 4, x = 128, y = 100 }
        });
        var actor = doc.Project.Entities.Last();
        actor.X = 128;
        actor.Y = 100;
        const string program = "animations/palette-04.json";
        doc.Assets[program] = doc.Assets["animations/test.json"];
        actor.Properties["Program"] = program;
        actor.Properties["SpawnOnNear"] = true;
        actor.Properties["AffectBackground"] = true;
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        camera.MoveTarget(doc.Project, 200, 90);
        var preview = new PalettePreview(doc);
        bool gated = native && game == "X3";
        if (gated || game == "X2") Assert.Equal(0, preview.Advance(camera));
        Assert.Equal(1, preview.Advance(camera));
        preview.RebindPalettes();
        Assert.Equal(Red, preview.Foreground[2]);
        Assert.Equal(Red, preview.Background[2]);

        camera.MoveTarget(doc.Project, 232, 90);
        if (tickOutside) Assert.Equal(0, preview.Advance(camera));
        preview.RebindPalettes();
        uint? expected = gated ? null : Red;
        Assert.Equal(expected, preview.Foreground[2]);
        Assert.Equal(expected, preview.Background[2]);
        camera.MoveTarget(doc.Project, 231, 90);
        Assert.Equal(0, preview.Advance(camera));
        Assert.Equal(expected, preview.Foreground[2]);
        Assert.Equal(1, preview.Advance(camera));
        Assert.Equal(Blue, preview.Foreground[2]);
        Assert.Equal(Blue, preview.Background[2]);
    }

    [Fact]
    public void ImportedHornetPreviewKeepsTheWrittenPaletteOnTheReturnTrip()
    {
        static string Hornet([System.Runtime.CompilerServices.CallerFilePath] string source = "") =>
            Path.Combine(Path.GetDirectoryName(source)!, "..", "XSharp.LevelSandbox", "Assets", "Levels", "X3", "01.xlevel");
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, "hornet.xproject");
        ProjectStorage.Import(Hornet(), path);
        var doc = MapDocument.Open(path);
        var camera = new CameraPreview();
        camera.Reset(doc.Project, 1);
        Assert.Equal(new LevelResourceState(5, 0, 2), camera.Resources);
        var preview = new PalettePreview(doc);
        var masks = new List<byte>();
        var package = LevelPackage.Read(Hornet());
        var previous = new Dictionary<string, TilemapPreview>();
        foreach (string layer in new[] { "Foreground", "Background" })
        {
            var colors = package.ForResources(camera.Resources).Resources("palettes")
                .Single(p => p.GetProperty("name").GetString() == layer + "Palette").GetProperty("colors");
            var map = TilemapPreview.Empty(layer + "Tilemap");
            map.Palette["colors"] = System.Text.Json.Nodes.JsonNode.Parse(colors.GetRawText());
            previous[map.Name] = map;
        }
        void Step(int x) => preview.MoveTarget(camera, x, 1408, (_, rows) =>
        {
            if (rows is not byte mask) return;
            masks.Add(mask);
            preview.RetainRows(previous, mask);
        });
        Step(2944);
        Assert.Empty(masks);
        Step(2943);
        Assert.Equal(1, camera.Resources.Palette);
        var reverse = package.ForResources(camera.Resources);
        foreach (var (layer, live) in new[] { ("Foreground", preview.Foreground), ("Background", preview.Background) })
        {
            var selected = reverse.Resources("palettes").Single(p => p.GetProperty("name").GetString() == layer + "Palette")
                .GetProperty("colors");
            var incoming = previous[layer + "Tilemap"].Palette["colors"]!;
            int differences = 0;
            for (int i = 0; i < 128; i++)
            {
                string color = incoming[i]!.ToString();
                if (selected[i].GetString() != color) differences++;
                if (i / 16 is 5 or 7 || i % 16 == 0) Assert.Null(live[i]);
                else
                {
                    uint packed = Convert.ToUInt32(color[1..], 16);
                    Assert.Equal((packed & 0xFF00FF00u) | ((packed & 255) << 16) | ((packed >> 16) & 255), live[i]);
                }
            }
            Assert.Equal(30, differences);
        }
        Step(2879); // The object selector requests 5 again.
        Step(2944); // Cross both object and palette in a single movement.
        Assert.Equal(new byte[] { 0xA0, 0, 0, 0xFE }, masks);
        Assert.Equal(2, camera.Resources.Palette);
        Assert.Null(preview.Foreground[65]);
        Assert.Null(preview.Background[65]);
        Assert.False(doc.Dirty);
    }

    [Fact]
    public void RepeatedNativeSelectorOverwritesOnlyItsRowsUntilTheNextAnimationFrame()
    {
        var doc = Create();
        var project = doc.Project;
        project.Metadata["game"] = "X3";
        project.Metadata["stageId"] = 1;
        project.Metadata["id"] = "X3/01";
        project.Metadata["sourceSha1"] = "B226F7EC59283B05C1E276E2F433893F45027CAC";
        project.Metadata["nativeControllers"] = true;
        doc.Assets["events/native.json"] = "[]"u8.ToArray();
        project.Checkpoints[0]!["palette"] = 1;
        project.Entities.Add(new()
        {
            ClassName = "trigger_change_dynamic_property", X = 201, Y = 90,
            Properties = new() { ["prop"] = "palette", ["forward"] = 1, ["backward"] = 1 }
        });
        doc.Assets["animations/test.json"] = JsonSerializer.SerializeToUtf8Bytes(new PaletteAnimationData
        {
            FirstColor = 79, LoopFrame = 0,
            Frames = [new() { Duration = 2, Colors = [31, 0, 31] },
                      new() { Duration = 1, Colors = [0x7C00, 0, 0x7C00] }]
        });
        var previous = new Dictionary<string, TilemapPreview> { ["ForegroundTilemap"] = new(doc.Assets, "ForegroundTilemap") };
        var camera = new CameraPreview();
        camera.Reset(project);
        camera.MoveTarget(project, 200, 90);
        var preview = new PalettePreview(doc);
        preview.Advance(camera);
        Assert.Equal(Red, preview.Foreground[81]);
        preview.MoveTarget(camera, 201, 90, (_, rows) =>
        {
            if (rows is byte mask) preview.RetainRows(previous, mask);
        });
        Assert.Equal(Red, preview.Foreground[79]);
        Assert.Null(preview.Foreground[81]);
        Assert.Equal(0, preview.Advance(camera));
        Assert.Null(preview.Foreground[81]);
        Assert.Equal(0x30, preview.Advance(camera));
        Assert.Equal(Blue, preview.Foreground[79]);
        Assert.Equal(Blue, preview.Foreground[81]);
        Assert.Null(preview.Background[81]);
    }

    [Fact]
    public void ImportedGatorPaletteWaitsOneDispatchThenHoldsTheFirstFrameForFourUpdates()
    {
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, "gator.xproject");
        ProjectStorage.Import(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Gator.xlevel"), path);
        var doc = MapDocument.Open(path);
        doc.Project.Checkpoints[0]!["camera"] = ProjectTemplate.Position(0, 544);
        var camera = new CameraPreview();
        camera.Reset(doc.Project);
        var preview = new PalettePreview(doc);
        // The initial camera scan admits program $22 at (128, 512).
        Assert.Equal(0, preview.Advance(camera));
        Assert.Null(preview.Background[55]);
        for (int i = 0; i < 4; i++)
        {
            preview.Advance(camera);
            Assert.Equal(0xFF282028u, preview.Background[55]);
        }
        preview.Advance(camera);
        Assert.Equal(0xFF801000u, preview.Background[55]);
    }

    [Fact]
    public void ImportedGatorSunsetUsesTheCameraPlacementAndNativeCountdown()
    {
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, "gator.xproject");
        ProjectStorage.Import(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Gator.xlevel"), path);
        var doc = MapDocument.Open(path);
        var camera = new CameraPreview();
        foreach (var (x, y, first) in new[] { (128, 656, 0x5674), (3712, 1392, 0x490C) })
        {
            doc.Project.Checkpoints[0]!["camera"] = ProjectTemplate.Position(x - 128, y - 112);
            camera.Reset(doc.Project);
            var preview = new PalettePreview(doc);
            Assert.True(camera.RepeatsBackground(doc.Project));
            var initial = camera.BackgroundSource(doc.Project);
            Assert.Equal((y - 112) / 2, initial.Y);
            Assert.Equal(LevelSettingsEditor.Number(doc.Project.Checkpoints[0]!["background"]?["x"]), initial.X);
            Assert.True(camera.AdvanceScroll(60));
            Assert.Equal((initial.X + 60) % 8192, camera.BackgroundSource(doc.Project).X);
            camera.AdvanceScroll(8192 - 60);
            Assert.Equal(initial, camera.BackgroundSource(doc.Project));
            for (int i = 0; i < 4800; i++) preview.Advance(camera);
            Assert.Null(preview.Background[81]);
            preview.Advance(camera);
            uint color = 0xFF000000u | (uint)((first & 31) << 19 | (first >> 5 & 31) << 11 | (first >> 10 & 31) << 3);
            Assert.Equal(color, preview.Background[81]);
            Assert.Null(preview.Background[80]);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BackgroundMotionSamplesTheConfiguredCameraPhaseAndWrapsNegativeSpeed(bool before)
    {
        var doc = Create();
        var project = doc.Project;
        project.Entities.Add(new ProjectEntity
        {
            ClassName = "env_background_scroll",
            Properties = new()
            {
                ["Speed"] = ProjectTemplate.Position(-1, 0),
                ["WrapSize"] = ProjectTemplate.Position(512, 0),
                ["SampleBeforeCameraUpdate"] = before,
                ["RepeatHorizontally"] = false
            }
        });
        var camera = new CameraPreview();
        camera.Reset(project);
        double start = camera.View.Y;
        camera.MoveTarget(project, 400, 330);
        Assert.NotEqual(start, camera.View.Y);
        Assert.True(camera.AdvanceScroll(1));
        var first = camera.BackgroundSource(project);
        Assert.Equal(511, first.X);
        Assert.Equal(System.Math.Floor((before ? start : camera.View.Y) / 2), first.Y);
        camera.AdvanceScroll(1);
        Assert.Equal(System.Math.Floor(camera.View.Y / 2), camera.BackgroundSource(project).Y);
        Assert.False(camera.RepeatsBackground(project));
        camera.Reset(project);
        Assert.Equal(0, camera.BackgroundSource(project).X);
    }

    public void Dispose() => Directory.Delete(root, true);
}
