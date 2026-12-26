using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2WaterCrabPackagedRematchRequiresTheLiveActorAndItsExactRoom()
    {
        var player = SolidPlayer("x2");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var loader = new JsonLevelLoader(ReadWaterPackage("X2", 12));
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)12);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine,
            new LevelResourceState(0, 0, 0));
        engine.Camera.Size = (256, 224);
        player.Origin = (304, 1088);
        var crab = new BubbleCrab();
        var alive = typeof(Entity).GetProperty(nameof(Entity.Alive))!;
        Set("boss", new WaterBossReference(crab));

        // $06:AC44 names the page. Neither its camera nor the dormant
        // event is a water source before the $1C/04 line is installed.
        CheckDry(256, 1024);
        alive.SetValue(crab, true);
        CheckDry(256, 1024);
        var water = BubbleCrabWater.Start(1024);
        typeof(BubbleCrab).GetField("water", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(crab, water);
        for (int i = 0; i < 128; i++) water.Advance(1024);
        CheckDry(255, 1024);
        CheckDry(256, 1023);

        VisitRoom();
        CheckDry(0, 768);
        VisitRoom();
        alive.SetValue(crab, false);
        CheckDry(256, 1024);

        void VisitRoom()
        {
            engine.Camera.SetOrigin((384, 1152), false);
            engine.AdvanceX2WaterGate();
            engine.SubmitWaterScroll();
            Assert.Equal(0, engine.ObjectTile);
            Assert.Equal(1136, engine.CurrentWaterSurface);
            Assert.Equal(new WaterScroll(256, -112), player.SubmittedWaterScroll);
        }

        void CheckDry(int left, int top)
        {
            engine.Camera.SetOrigin((left + 128, top + 128), false);
            engine.AdvanceX2WaterGate();
            Assert.Null(engine.CurrentWaterSurface);
            Assert.Null(player.SubmittedWaterScroll);
            Assert.Null(player.DisplayedWaterScroll);
            Assert.Equal(0, player.WaterReference);
        }
    }
}
