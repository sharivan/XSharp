using System.Text.Json;
using XSharp.Engine.Demos;
using XSharp.Engine.IO;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3FrostCameraMarkerTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Frost Shield")]
    public void UnassistedMarkerOwnersFollowThePublishedScroll(string title)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        using var observations = File.OpenRead(Path.Combine(root, "scene-memory.bin"));
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            var slots = SnesObjectPoolController.GetOrCreate(game, 0x1D18, 16, 16, game.CurrentGame).Pool;
            var ram = new byte[8192];
            var mismatches = new List<string>();
            for (int frame = 0; frame <= 733; frame++)
            {
                if (frame > 0) game.AdvanceMovieLogic();
                observations.ReadExactly(ram);
                Assert.Equal(frame, game.Demo.Position);
                for (ushort slot = 0x1D18; slot < 0x1E18; slot += 16)
                {
                    bool occupied = slots.TryGetOwner(slot, out int owner);
                    if ((ram[slot] != 0) != occupied)
                    {
                        mismatches.Add($"{frame} / ${slot:X4}");
                        continue;
                    }
                    if (!occupied) continue;
                    var marker = game.Entities[owner];
                    Assert.Equal(slot, marker.CameraEventSlotAddress);
                    if (ram[slot + 10] == 4)
                        Assert.IsType<BackgroundScrollTrigger>(marker);
                    else
                        Assert.IsType<ChangeDynamicPropertyTrigger>(marker);
                }
            }
            Assert.Empty(mismatches);
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3CameraMarkersUseTheSameHalfOpenNearEdgeOnlyWithOriginalSlots(bool limited)
    {
        using var zip = OpenCameraPackage("05");
        using var stream = zip.GetEntry("entities/entities.json")!.Open();
        using var entries = JsonDocument.Parse(stream);
        using var events = zip.GetEntry("events/native.json")!.Open();
        using var native = JsonDocument.Parse(events);
        PrepareCameraLocks(entries.RootElement.EnumerateArray().Where(row =>
            (row.GetProperty("ClassName").GetString() is "trigger_background_scroll" or "trigger_change_dynamic_property") &&
            JsonLevelLoader.Position(row.GetProperty("Properties").GetProperty("origin")).X == 1408),
            native.RootElement, limited: limited);
        var markers = engine.Entities.OfType<SplitterTrigger>().ToArray();
        Assert.Equal(2, markers.Length);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(1408, 1152, false);
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.All(markers, marker => Assert.True(marker.Alive));

        engine.Camera.SetOrigin(1472 + 128, 1152, false);
        engine.NotifyCameraUpdated();
        Assert.All(markers, marker => Assert.True(marker.Alive));
        engine.Camera.SetOrigin(1473 + 128, 1152, false);
        engine.NotifyCameraUpdated();
        foreach (var marker in markers)
        {
            Assert.Equal(limited, marker.KilledOnOffscreen);
            Assert.Equal(!limited, marker.Alive);
            Assert.False(marker.MarkedToRemove);
            Assert.Equal(0, marker.CameraEventSlotAddress);
        }
    }
}
