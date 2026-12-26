using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class X2WaterCheckpointReference : EntityReference<Checkpoint>
    {
        public X2WaterCheckpointReference(ushort point) => target = new Checkpoint { Point = point };
    }

    private Probe LoadX2WaterStage(int stage, ushort checkpoint, int objectTile)
    {
        var player = SolidPlayer("x2");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var loader = new JsonLevelLoader(ReadWaterPackage("X2", stage));
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        Set("currentCheckpoint", new X2WaterCheckpointReference(checkpoint));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine,
            new LevelResourceState(objectTile, 0, 0));
        engine.Camera.Size = (256, 224);
        return player;
    }

    private void VisitX2Water(int left, int top, Vector position)
    {
        engine.Camera.SetOrigin((left + 128, top + 128), false);
        Assert.Equal(new Vector(left, top), engine.Camera.LeftTop);
        engine.Player.Origin = position;
        engine.AdvanceX2WaterGate();
        engine.SubmitWaterScroll();
    }

    // These are controller visits after the loader has scanned the room.
    // They do not count the fade or the NMI that displays the submitted pair.
    [Theory]
    [InlineData(0, 0, 0, 256, 80, 256, 626, -256)]
    [InlineData(1, 2, 272, 992, 368, 992, 626, 8)]
    [InlineData(2, 6, 2976, 1280, 3102, 1280, 706, 8)]
    [InlineData(3, 6, 3584, 512, 3712, 512, 1504, -256)]
    public void X2WaterCrabCheckpointAdmissionsUseTheSpawnBeforeAnyDrainOrBoss(
        ushort point, int objects, int left, int top, int x, int y, int reference, int vertical)
    {
        var player = LoadX2WaterStage(3, point, objects);
        VisitX2Water(left, top, (x, y));
        Assert.Equal(reference, player.WaterReference);
        Assert.Equal(reference, engine.CurrentWaterSurface);
        Assert.Equal(new WaterScroll(left, vertical), player.SubmittedWaterScroll);
    }

    [Fact]
    public void X2WaterCrabKeepsTheLiveReferenceAcrossTheDoorAndCheckpointThree()
    {
        // Isolate 1/$20 with no publisher at $1F40. A new checkpoint index
        // must not reinitialize an already active controller at $02:E3D6.
        var player = LoadX2WaterStage(3, 2, 6);
        VisitX2Water(2976, 1280, (3102, 1280));
        Assert.Equal(706, player.WaterReference);
        VisitX2Water(3328, 512, (3568, 663));
        var held = new WaterScroll(3328, -194);
        Assert.Equal(held, player.SubmittedWaterScroll);
        player.StartBossDoorCrossing();
        Set("currentCheckpoint", new X2WaterCheckpointReference(3));
        VisitX2Water(3456, 512, (3592, 663));
        VisitX2Water(3584, 512, (3640, 663));
        Assert.Equal(held, player.SubmittedWaterScroll);
        Assert.Equal(706, engine.CurrentWaterSurface);
        player.StopBossDoorCrossing();
        VisitX2Water(3584, 512, (3712, 512));
        Assert.Equal(706, player.WaterReference);
        Assert.Equal(new WaterScroll(3584, -194), player.SubmittedWaterScroll);
    }

    [Fact]
    public void X2WaterFixedStageDelaysItsFirstWriteAndKeepsItsMarkerAcrossDoors()
    {
        var player = LoadX2WaterStage(10, 0, 2);
        VisitX2Water(0, 512, (80, 512));
        Assert.Equal(738, engine.CurrentWaterSurface);
        Assert.Null(player.SubmittedWaterScroll); // $02:E3C9
        VisitX2Water(0, 512, (80, 512));
        Assert.Equal(new WaterScroll(0, -226), player.SubmittedWaterScroll);
        VisitX2Water(0, 513, (80, 640));
        Assert.Equal(new WaterScroll(0, -225), player.SubmittedWaterScroll);
        VisitX2Water(0, 514, (80, 640));
        Assert.Equal(new WaterScroll(0, -224), player.SubmittedWaterScroll);
        VisitX2Water(768, 738, (832, 848));
        Assert.Equal(new WaterScroll(768, 8), player.SubmittedWaterScroll);
        VisitX2Water(2048, 256, (2288, 359));
        player.StartBossDoorCrossing();
        VisitX2Water(2304, 256, (2392, 359));
        Assert.Equal(new WaterScroll(2048, -256), player.SubmittedWaterScroll);
        player.StopBossDoorCrossing();
        VisitX2Water(2304, 256, (2432, 359));
        Assert.Equal(738, player.WaterReference);
        Assert.Equal(new WaterScroll(2304, -256), player.SubmittedWaterScroll);
    }

    [Fact]
    public void X2WaterFixedStageRestartByTheDoorsHasNoAdmittedMarker()
    {
        var player = LoadX2WaterStage(10, 1, 6);
        VisitX2Water(2304, 256, (2432, 240));
        VisitX2Water(2304, 256, (2432, 359));
        Assert.Null(engine.CurrentWaterSurface);
        Assert.Null(player.SubmittedWaterScroll);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(9)]
    public void X2WaterFortressRequiresTheCrabObjectSetAndTheRoomMarker(int objects)
    {
        var player = LoadX2WaterStage(12, 4, objects);
        VisitX2Water(384, 768, (512, 768)); // hub
        Assert.Null(engine.CurrentWaterSurface);
        VisitX2Water(256, 1024, (304, 1088)); // physical checkpoint 4
        if (objects != 4)
        {
            Assert.Null(engine.CurrentWaterSurface);
            Assert.Null(player.SubmittedWaterScroll);
            return;
        }
        Assert.Equal(626, player.WaterReference);
        Assert.Equal(new WaterScroll(256, 8), player.SubmittedWaterScroll);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine,
            new LevelResourceState(0, 0, 0));
        VisitX2Water(384, 768, (512, 768));
        Assert.Null(engine.CurrentWaterSurface);
        Assert.Null(player.SubmittedWaterScroll);
        Assert.Equal(0, player.WaterReference);
    }
}
