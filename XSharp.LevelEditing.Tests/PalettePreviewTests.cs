using System.Text.Json;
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
            for (int i = 0; i < 4800; i++) preview.Advance(camera);
            Assert.Null(preview.Background[81]);
            preview.Advance(camera);
            uint color = 0xFF000000u | (uint)((first & 31) << 19 | (first >> 5 & 31) << 11 | (first >> 10 & 31) << 3);
            Assert.Equal(color, preview.Background[81]);
            Assert.Null(preview.Background[80]);
        }
    }

    public void Dispose() => Directory.Delete(root, true);
}
