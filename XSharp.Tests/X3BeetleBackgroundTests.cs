using System.Linq;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareBeetleSky(bool native = true, int stage = 3)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        using var zip = OpenCameraPackage("03");
        using var input = zip.GetEntry("events/native.json")!.Open();
        using var doc = JsonDocument.Parse(input);
        var events = doc.RootElement.EnumerateArray().Where(row => row.GetProperty("type").GetInt32() == 2 &&
            row.GetProperty("id").GetInt32() == 5).ToArray();
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["level.json"]["stageId"] = stage;
        fixture["level.json"]["nativeControllers"] = native;
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(events)!;
        fixture["entities/entities.json"].AsArray().Clear();
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
    }

    [Fact]
    public void X3BeetleSkyBindsBothTypeTwoEvents()
    {
        PrepareBeetleSky();
        var markers = engine.Entities.OfType<X3BeetleSky>().ToArray();
        Assert.Equal(new[] { new Vector(2560, 2944), new Vector(6560, 384) },
            markers.Select(marker => marker.ProximitySpawnOrigin));
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 3)]
    public void X3BeetleSkyDoesNotClaimOtherStagesOrCustomEvents(bool native, int stage)
    {
        PrepareBeetleSky(native, stage);
        Assert.Empty(engine.Entities.OfType<X3BeetleSky>());
    }

    private void AdvanceBeetleSky(X3BeetleSky marker, long frame)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, frame);
        marker.PreThink();
        marker.DoFrame();
    }

    [Theory]
    [InlineData(2560, 2944)]
    [InlineData(6560, 384)]
    public void X3BeetleSkyStagesBothScreensThenTracksCameraAndAlternatingGameClock(int x, int y)
    {
        PrepareBeetleSky();
        var player = Target();
        var marker = engine.Entities.OfType<X3BeetleSky>().Single(m => m.Origin.X == x);
        engine.Camera.SetOrigin(x, y, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(marker.Spawning);
        Assert.Equal(0x1D18, marker.CameraEventSlotAddress);
        FinishSpawn(marker);
        Assert.False(marker.KillOnOffscreen);
        player.Origin = new Vector(2559.75, y);
        AdvanceBeetleSky(marker, 184);
        Assert.False(marker.ControlsBackground);

        var hold = typeof(Player).GetProperty("DoorHoldsCameraTriggers",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        player.Origin = new Vector(2560, y);
        hold.SetValue(player, true);
        AdvanceBeetleSky(marker, 185);
        Assert.False(marker.ControlsBackground);
        hold.SetValue(player, false);
        AdvanceBeetleSky(marker, 186);
        Assert.Equal(X3BeetleSky.Phase.Request, marker.State);
        Assert.True(marker.ControlsBackground);
        Assert.Same(marker, XSharp.Engine.World.BackgroundLayout.FindScroll());
        for (int tick = 187; tick <= 200; tick++)
        {
            AdvanceBeetleSky(marker, tick);
            Assert.Equal(tick < 195 ? X3BeetleSky.Phase.Characters :
                tick < 200 ? X3BeetleSky.Phase.Pages : X3BeetleSky.Phase.Scrolling, marker.State);
            Assert.Equal(Vector.NULL_VECTOR, marker.BackgroundCameraPosition);
        }

        void Step(int tick, int delta, int expected)
        {
            engine.Camera.RestoreX2Scroll(engine.Camera.LeftTop - new Vector(delta, 0), Vector.NULL_VECTOR);
            AdvanceBeetleSky(marker, tick);
            Assert.Equal(new Vector(expected, 0), marker.BackgroundCameraPosition);
        }
        // Imported scenes can have opposite parity in $09CB and $09CC.
        player.AlignX3TaskClock(199);
        player.AlignX3LogicClock(200);
        Step(201, 0, 65535);
        Step(202, 0, 65535);
        Step(203, 4, 2);
        Step(204, -3, 65535);
        hold.SetValue(player, true);
        Step(205, 6, 65535);
        hold.SetValue(player, false);
        Step(206, 2, 1);

        var duplicate = engine.Entities.OfType<X3BeetleSky>().Single(m => m != marker);
        duplicate.Spawn();
        FinishSpawn(duplicate);
        AdvanceBeetleSky(duplicate, 207);
        Assert.True(duplicate.MarkedToRemove);
        Assert.False(marker.MarkedToRemove);
        Assert.Equal(X3BeetleSky.Phase.Scrolling, marker.State);
        Assert.Equal(new Vector(1, 0), marker.BackgroundCameraPosition);
    }
}
