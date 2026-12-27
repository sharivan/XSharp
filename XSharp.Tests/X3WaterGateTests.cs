using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void LoadX3Water(int stage, bool enabled = true, int? row = null)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["level.json"]["stageId"] = stage;
        fixture["level.json"]["nativeControllers"] = enabled;
        var markers = new JsonArray();
        foreach (var e in ReadWaterPackage("X3", row == 3 ? 10 : stage).Entries["events/native.json"].EnumerateArray())
            if (e.GetProperty("type").GetInt32() == 2 && e.GetProperty("id").GetInt32() == 8 &&
                (row == null || e.GetProperty("subtype").GetInt32() == row))
                markers.Add(JsonNode.Parse(e.GetRawText()));
        Assert.NotEmpty(markers);
        fixture["events/native.json"] = markers;
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        engine.Camera.Size = (256, 224);
    }

    private int? X3WaterAt(int left, int top, Vector player)
    {
        engine.Camera.SetOrigin((left + 128, top + 128), false);
        engine.Player.Origin = player;
        engine.AdvanceX3WaterGate();
        return engine.CurrentX3WaterReference;
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 128)]
    [InlineData(true, 3)]
    public void X3WaterGateNeedsAnEnabledWaterMarker(bool enabled, int row)
    {
        var (_, motion, visit) = PrepareFrogSwim(2600, 976);
        LoadX3Water(4, enabled, row);
        Assert.Null(X3WaterAt(2432, 512, (2600, 640)));
        engine.Camera.SetOrigin((2600, 976), false);
        visit(Keys.NONE);
        Assert.False(motion.Submerged);
    }

    [Fact]
    public void X3WaterGateRetainsTheSeahorseMarkerAndSamplesIntegerYMinusSixteen()
    {
        var (armor, motion, visit) = PrepareFrogSwim(3750, 976);
        LoadX3Water(4);
        Assert.Null(X3WaterAt(256, 1792, (384, 1792)));
        Assert.Null(X3WaterAt(2304, 512, (2432, 512)));
        // A warp directly into the pool does not run the marker.
        Assert.Null(X3WaterAt(3622, 848, (3750, 976)));
        Assert.Null(engine.CurrentWaterSurfaceAt(3750));
        Assert.Equal(960, X3WaterAt(2432, 512, (2560, 640)));
        Assert.Null(engine.CurrentWaterSurfaceAt(2495));
        Assert.Equal(960, X3WaterAt(3622, 848, (3750, 976)));
        armor.Origin = (3750, 975.99609375);
        visit(Keys.NONE);
        Assert.False(motion.Submerged);
        armor.Origin = (3750, 976);
        visit(Keys.NONE);
        Assert.True(motion.Submerged);

        Assert.Equal(960, X3WaterAt(4095, 512, (4223, 703.75)));
        Assert.Null(X3WaterAt(4096, 512, (4224, 703.75)));
        Assert.Null(engine.CurrentWaterSurface);
        Assert.Equal(960, X3WaterAt(4096, 512, (4224, 704)));
        Assert.Equal(960, engine.CurrentWaterSurface);
        Assert.Null(X3WaterAt(5888, 1024, (6016, 1024)));
        Assert.Null(X3WaterAt(3622, 848, (3750, 976)));
    }

    [Fact]
    public void X3WaterGateHoldsTheCollisionLineUntilTheLastDoorUpdate()
    {
        var player = SolidPlayer("x3");
        var door = PrepareRoomCrossing(OriginalGame.X3, player, Vector.NULL_VECTOR, 255);
        LoadX3Water(4);
        Assert.Equal(960, X3WaterAt(2432, 512, (2560, 640)));
        Assert.Equal(960, X3WaterAt(4608, 1280, (4736, 1392)));
        door.OnEndClosing();
        for (int tick = 0; tick < 255; tick++)
        {
            Assert.Equal(tick == 0 ? 960 : 1280 + tick, engine.CurrentWaterSurface);
            Assert.Equal(960, engine.CurrentX3WaterReference);
            door.AdvanceHold();
        }
        Assert.Null(engine.CurrentWaterSurface);
        Assert.Null(engine.CurrentX3WaterReference);
    }

    [Fact]
    public void X3WaterGateOnlyReconstructsMissingLegacyStateInsideTheDoorHold()
    {
        var player = SolidPlayer("x3");
        var door = PrepareRoomCrossing(OriginalGame.X3, player, Vector.NULL_VECTOR, 255);
        LoadX3Water(4);
        Assert.Null(X3WaterAt(4608, 1280, (4736, 1392)));
        door.OnEndClosing();
        door.AdvanceHold();
        var listener = (IEntitySnapshotListener)player;
        Assert.Equal(0, player.X3WaterMarker);
        listener.OnSnapshotRestored();
        Assert.Null(engine.CurrentWaterSurface);

        player.X3WaterMarker = null;
        listener.OnSnapshotRestored();
        Assert.Equal(1281, engine.CurrentWaterSurface);
        Assert.Equal(960, engine.CurrentX3WaterReference);
        Assert.Equal(254, door.PostCloseHoldRemaining);
        for (int i = 0; i < 254; i++)
            door.AdvanceHold();
        player.X3WaterMarker = null;
        listener.OnSnapshotRestored();
        Assert.Null(engine.CurrentWaterSurface);
        Assert.Null(engine.CurrentX3WaterReference);
    }

    [Fact]
    public void X3WaterGateReleasesAtTheExtendedEdgeAndRearmsWhenTheMarkerReturns()
    {
        PrepareFrostShield();
        LoadX3Water(4);
        Assert.Null(X3WaterAt(2431, 512, (2560, 640)));
        Assert.Equal(960, X3WaterAt(2432, 512, (2560, 640)));
        Assert.Equal(960, X3WaterAt(2177, 1024, (2305, 1152)));
        Assert.Null(X3WaterAt(2176, 1024, (2304, 1152)));
        Assert.Null(X3WaterAt(2177, 1024, (2305, 1152)));
        Assert.Equal(960, X3WaterAt(2432, 512, (2560, 640)));
    }

    [Fact]
    public void X3WaterGateTracksBothFortressMarkersAndUsesScrollForTheComparison()
    {
        PrepareFrostShield();
        LoadX3Water(11);
        Assert.Null(X3WaterAt(256, 1536, (384, 1536)));
        Assert.Equal(2096, X3WaterAt(1408, 1792, (1536, 1920)));
        Assert.Equal(2096, engine.CurrentWaterSurfaceAt(1536));
        Assert.Equal(2560, engine.CurrentWaterBottom);
        Assert.Equal(2096, X3WaterAt(2304, 2064, (2558.75, 2192)));
        Assert.Null(X3WaterAt(2304, 2064, (2559, 2192)));
        Assert.Null(engine.CurrentWaterSurface);
        Assert.Null(X3WaterAt(3072, 1792, (3200, 1792)));
        // Parameter 2 is already in view at $0FFF. Its display rectangle
        // comes from $06:E003 while the collision service still uses $0830.
        Assert.Equal(2096, X3WaterAt(4095, 256, (4223, 384)));
        Assert.Null(engine.CurrentWaterSurfaceAt(1536));
        Assert.Null(engine.CurrentWaterSurfaceAt(4351));
        Assert.Equal(512, engine.CurrentWaterSurfaceAt(4352));
        Assert.Equal(512, engine.CurrentWaterSurfaceAt(4863));
        Assert.Null(engine.CurrentWaterSurfaceAt(4864));
        Assert.Equal(768, engine.CurrentWaterBottom);
        Assert.Equal(512, X3WaterAt(4096, 256, (4224, 384)));
        Assert.Equal(512, X3WaterAt(4608, 512, (4862, 640)));
        Assert.Null(X3WaterAt(4608, 512, (4863, 640)));
        Assert.Null(engine.CurrentWaterSurface);
        Assert.Null(engine.CurrentWaterBottom);
        LoadX3Water(11, row: 1);
        Assert.Null(X3WaterAt(4096, 256, (4224, 384)));
    }
}
