using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Player Player, X2CrabShutter? Gate) PrepareCrabShutter(bool native = true, int stage = 3, int type = 0, int id = 15)
    {
        engine.UseOriginalObjectSlots = false;
        var level = new Moq.Mock<IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)OriginalGame.X2);
        Set("mmx", level.Object);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) stage);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin((192, 240), false);
        var layout = engine.World.ForegroundLayout;
        for (int i = 0; i <= 10; i++)
            if (layout.GetMapByID(i) == null)
                layout.AddMap(i == 3 ? CollisionData.SOLID : CollisionData.NONE);
        foreach (int y in new[] { 120, 136, 152 })
            layout.SetMap((168, y), layout.GetMapByID(3));

        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = stage;
        fixture["level.json"]["nativeControllers"] = native;
        fixture["events/native.json"] = new JsonArray(new JsonObject
        {
            ["type"] = type, ["id"] = id, ["subtype"] = 0, ["x"] = 168, ["y"] = 136
        });
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        return (player, engine.Entities.OfType<X2CrabShutter>().SingleOrDefault());
    }

    [Theory]
    [InlineData(false, 3, 0, 15)]
    [InlineData(true, 2, 0, 15)]
    [InlineData(true, 3, 1, 15)]
    [InlineData(true, 3, 0, 14)]
    public void CrabShutterRequiresItsOwnNativePlacement(bool native, int stage, int family, int id) =>
        Assert.Null(PrepareCrabShutter(native, stage, family, id).Gate);

    [Theory]
    [InlineData(-14, 0, true)]
    [InlineData(-15, 0, false)]
    [InlineData(14, 0, true)]
    [InlineData(15, 0, false)]
    [InlineData(0, -34, true)]
    [InlineData(0, -35, false)]
    [InlineData(0, 34, true)]
    [InlineData(0, 35, false)]
    public void CrabShutterOpensFromTheBottomAndWaitsForTheExitZone(int dx, int dy, bool hit)
    {
        var (player, gate) = PrepareCrabShutter();
        Assert.NotNull(gate);
        if (!gate.Spawning) gate.Spawn();
        gate.NotifySpawn();
        gate.PostSpawn();
        void Visit(int x, int y)
        {
            player.Origin = (x, y);
            gate.PreThink();
            gate.DoFrame();
            gate.PostThink();
        }
        void Check(int open)
        {
            for (int i = 0; i < 3; i++)
            {
                var map = engine.World.ForegroundLayout.GetMapFrom((168, 152 - i * 16));
                Assert.Equal(i < open ? 10 : 3, map.ID);
                Assert.Equal(i < open ? CollisionData.NONE : CollisionData.SOLID, map.CollisionData);
            }
        }

        // The standing descriptor has a vertical offset of -1. Both
        // receivers use inclusive contact even on a single matching visit.
        Visit(152 + dx, 137 + dy);
        Check(0);
        for (int i = 1; i <= 32; i++)
        {
            Visit(233, 137);
            Check(hit ? i < 2 ? 0 : i < 10 ? 1 : i < 18 ? 2 : 3 : 0);
            Assert.False(gate.MarkedToRemove);
        }
        if (!hit) return;
        Visit(234, 137);
        for (int i = 1; i <= 18; i++)
        {
            Visit(300, 137);
            Check(i < 2 ? 3 : i < 10 ? 2 : i < 18 ? 1 : 0);
            Assert.False(gate.MarkedToRemove);
        }
        Visit(300, 137);
        Assert.True(gate.MarkedToRemove);
    }
}
