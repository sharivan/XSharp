using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // X2/12, linux-x2-rematch, advances 2317 onward. The reader at
    // $1818 runs before $1838 stores its new physical Y at $04:DA2D.
    [Theory]
    [InlineData(4)]
    [InlineData(0)]
    public void X2WaterRematchReadsThePriorSharedHeightBeforePublishingScroll(int objects)
    {
        var player = LoadX2WaterStage(12, 4, objects);
        VisitX2Water(256, 1024, (304, 1088));
        if (objects == 0) Assert.Null(player.SubmittedWaterScroll);
        else Assert.Equal(new WaterScroll(256, 8), player.SubmittedWaterScroll);

        var crab = new BubbleCrab { Rematch = true };
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(crab, true);
        typeof(BubbleCrab).GetProperty(nameof(BubbleCrab.Control))!
            .SetValue(crab, BubbleCrabControl.Start(rematch: true));
        Set("boss", new WaterBossReference(crab));
        ((BubbleCrabControl.IHost)crab).Notify(BubbleCrabControl.Event.EntryEffect);
        var writer = Assert.IsType<BubbleCrabWater>(CrabWriter.GetValue(crab));
        Assert.Equal(0, writer.SharedWaterline);
        Assert.Equal(1264, writer.Waterline);

        for (int visit = 1; visit <= 176; visit++)
        {
            engine.LatchWaterDisplay();
            if (visit > 1) writer.Advance(1024);
            if (visit == 3)
            {
                // A save between the actor and the late camera pass must
                // preserve the previous sample as well as the live contact.
                writer = BossSnapshot.Restore(writer);
                CrabWriter.SetValue(crab, writer);
            }
            engine.AdvanceX2WaterGate();
            engine.SubmitWaterScroll();

            int shared = visit == 1 ? 0 : System.Math.Max(1136, 1265 - visit);
            int read = visit <= 2 ? 626 : System.Math.Max(1136, 1266 - visit);
            int submitted = visit <= 2 ? 8 : 1024 - read;
            int displayed = visit <= 3 ? 8 : 1024 - System.Math.Max(1136, 1267 - visit);
            Assert.Equal(shared, writer.SharedWaterline);
            Assert.Equal(shared == 0 ? (int?)null : shared, crab.GetSurfaceY(player.Origin));
            if (shared != 0) Assert.Equal(shared, engine.CurrentWaterSurface);
            Assert.Equal(read, player.WaterReference);
            Assert.Equal(new WaterScroll(256, submitted), player.SubmittedWaterScroll);
            if (objects == 4 || visit > 1)
                Assert.Equal(new WaterScroll(256, displayed), player.DisplayedWaterScroll);
        }
    }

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
