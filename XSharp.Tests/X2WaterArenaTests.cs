using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(114, false)]
    [InlineData(116, true)]
    public void X2WaterGravityKeepsItsPreviousSideAtExactEquality(int previousY, bool wet)
    {
        var player = SolidPlayer("x2");
        Set("customLevel", new JsonLevelLoader(ReadWaterPackage("X2", 3)));
        PrepareCrabWater(); // Stationary line at integer Y 115, no liquid cells.
        Visit(previousY, wet);
        Visit(115, wet);
        Visit(115, wet);
        Visit(wet ? 114 : 116, !wet);
        Visit(115, !wet);

        void Visit(int y, bool waterGravity)
        {
            player.Origin = (40, y);
            player.Velocity = default;
            player.Tick(Keys.NONE);
            Assert.Equal(y > 115, player.Underwater);
            Assert.Equal(FixedSingle.FromSubpixels(waterGravity ? 32 : 64), player.Velocity.Y);
        }
    }

    [Theory]
    [InlineData("x1-strict")]
    [InlineData("x3")]
    [InlineData("common")]
    public void X2WaterGravityLeavesOtherPhysicsProfilesIntact(string profile)
    {
        var player = SolidPlayer(profile);
        Set("customLevel", new JsonLevelLoader(ReadWaterPackage("X2", 3)));
        PrepareCrabWater();
        player.Origin = (40, 116);
        player.Velocity = default;
        player.Tick(Keys.NONE);
        Assert.Equal(player.Physics.WaterGravity, player.Velocity.Y);
        player.Origin = (40, 115);
        Assert.Equal(player.Physics.Gravity, player.Gravity);
    }

    [Theory]
    [InlineData(3, 5038, 83)]
    [InlineData(10, 566, 26)]
    [InlineData(12, 0, 0)]
    public void X2WaterStageCountsPhysicalWaterSeparatelyFromTheDisplay(int stage, int submerged, int edges)
    {
        new JsonLevelLoader(ReadWaterPackage("X2", stage)).ApplyGeometry(engine);
        var layout = engine.World.ForegroundLayout;
        int water = 0, markers = 0;
        for (int row = 0; row < layout.MapRowCount; row++)
            for (int col = 0; col < layout.MapColCount; col++)
                switch (layout.GetMapAtCell(row, col)?.CollisionData)
                {
                    case CollisionData.WATER: water++; break;
                    case CollisionData.WATER_SURFACE: markers++; break;
                }
        Assert.Equal(submerged, water);
        Assert.Equal(edges, markers);
    }

    [Theory]
    [InlineData(3, 6, 3584, 3840, 512)]
    [InlineData(12, 4, 256, 256, 1024)]
    public void X2WaterCrabActorDrivesTheDisplayAndContactOverDryRoomGeometry(
        int stage, int objects, int admissionLeft, int left, ushort top)
    {
        var player = SolidPlayer("x2");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var loader = new JsonLevelLoader(ReadWaterPackage("X2", stage));
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine,
            new LevelResourceState(objects, 0, 0));
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin((admissionLeft + 128, top + 128), false);
        player.Origin = (admissionLeft + 128, top + 64);
        engine.AdvanceX2WaterGate();

        var layout = engine.World.ForegroundLayout;
        for (int row = top / 16; row < (top + 224) / 16; row++)
            for (int col = left / 16; col < (left + 256) / 16; col++)
                Assert.False(layout.GetMapAtCell(row, col)?.CollisionData is
                    CollisionData.WATER or CollisionData.WATER_SURFACE);

        // Inject an already allocated $1C/$04 actor. This exercises both
        // physical arenas without requiring a running boss or teleporter.
        engine.Camera.SetOrigin((left + 128, top + 128), false);
        player.Origin = (left + 128, top + 128);
        var boss = new BubbleCrab();
        var water = BubbleCrabWater.Start(top);
        typeof(BubbleCrab).GetField("water", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(boss, water);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(boss, true);
        Set("boss", new WaterBossReference(boss));

        // $04:DA2D publishes after motion. VOFS -225 has no opaque
        // sample in 224 lines. At -224 the last scanline reaches BG3.
        for (int move = 1; move <= 128; move++)
        {
            water.Advance(top);
            if (move is not (15 or 16 or 128)) continue;
            engine.AdvanceX2WaterGate();
            engine.SubmitWaterScroll();
            Assert.Equal(top + 240 - move, engine.CurrentWaterSurface);
            Assert.Equal(new WaterScroll(left, move - 240), player.SubmittedWaterScroll);
        }

        int line = top + 112;
        player.Origin = (left + 128, line);
        Assert.False(player.Underwater);
        player.Origin = (left + 128, line + 1);
        Assert.True(player.Underwater);
        water.Advance(top, defeated: true);
        Assert.True(water.Retired);
        engine.AdvanceX2WaterGate();
        engine.SubmitWaterScroll();
        Assert.Equal(line, engine.CurrentWaterSurfaceAt(left + 128));
        Assert.Equal(new WaterScroll(left, -112), player.SubmittedWaterScroll);
    }
}
