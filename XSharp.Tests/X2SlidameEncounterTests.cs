using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<LevelPackage> SlidameIntroPackage = new(() => ReadSlidamePackage("00"));
    private static readonly Lazy<LevelPackage> SlidameFortressPackage = new(() => ReadSlidamePackage("09"));

    private static LevelPackage ReadSlidamePackage(string stage) => LevelPackage.Read(Path.Combine(
        NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels", "X2", $"{stage}.xlevel"));

    private (Slidame Body, LadderGapPhysicsTests.Probe Player) LoadSlidamePlacement(int index)
    {
        var package = index == 56 ? SlidameIntroPackage.Value : SlidameFortressPackage.Value;
        var record = package.Entries["events/native.json"][index];
        Assert.Equal(4, record.GetProperty("id").GetInt32());
        var start = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());

        PrepareX2EncounterPlayer();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        PrepareEventSpawning();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        var loader = new JsonLevelLoader(package);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        var layout = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(layout.BoundingBox, layout.SceneRowCount, layout.SceneColCount));
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = layout.BoundingBox;
        engine.Camera.NoConstraints = true;
        var body = SpawnSlidame(record.GetProperty("subtype").GetUInt16(), start);
        var player = NewX2EncounterPlayer();
        player.Origin = start - (73, 0);
        player.NoClip = true;
        engine.Camera.LeftTop = start - (128, 128);
        return (body, player);
    }

    private void StepSlidamePlayer(Slidame body, LadderGapPhysicsTests.Probe player, int frame, Keys input)
    {
        SetSlidameFrame(frame);
        player.RefreshSolidContacts();
        player.Tick(input, true);
        AdvanceSlidameEncounter(body);
    }

    [Theory]
    [InlineData(56, 181, false, 17, true)]
    [InlineData(56, 196, false, 17, true)]
    [InlineData(56, 196, true, 17, true)]
    [InlineData(56, 196, false, 18, false)]
    [InlineData(56, 232, true, 12, true)]
    [InlineData(21, 266, false, 17, true)]
    [InlineData(21, 266, true, 17, true)]
    public void SlidameMovingFieldPublishesOnlyAnOverlappingWall(
        int index, int visit, bool right, int distance, bool expected)
    {
        var (body, player) = LoadSlidamePlacement(index);
        for (int t = 0; t < visit; t++)
        {
            SetSlidameFrame(t + 51);
            AdvanceSlidameEncounter(body);
        }
        var field = engine.Entities.OfType<SlidameField>().Where(f => (f.StartOffset > 0) == right)
            .OrderBy(f => f.PixelOrigin.Y.Floor()).Skip(index == 56 ? 1 : 3).First();
        var side = right ? Direction.RIGHT : Direction.LEFT;
        var start = field.PixelOrigin + (right ? -distance : distance, 0);
        FallAtX2Encounter(player, start, side);
        StepSlidamePlayer(body, player, visit + 51, Keys.NONE);
        var contact = field.GetPlayerSolidContact(player);
        Assert.Equal(expected ? side : Direction.NONE, contact.WallJumpSide);
        if (distance == 17) Assert.Equal(start.X, player.Origin.X);
        StepSlidamePlayer(body, player, visit + 52, Keys.JUMP);
        Assert.Equal(expected, player.WallJumping);
        player.NoClip = true;
        SetSlidameFrame(visit + 53);
        AdvanceSlidameEncounter(body);
        Assert.Equal(default, field.GetPlayerSolidContact(player));
    }

    [Theory]
    [InlineData(56, 105, 0, 24, 6)]
    [InlineData(55, 154, 0, 0, 8)]
    [InlineData(40, 175, 0, 0, 10)]
    [InlineData(21, 175, 0, 0, 10)]
    [InlineData(82, 212, -8, -147, 11)]
    public void SlidameStoppedFieldsKeepServingTheFirstJumpAfterTheHeadParks(
        int index, int rise, int dx, int dy, int count)
    {
        var (body, player) = LoadSlidamePlacement(index);
        var start = body.PixelOrigin;
        int clock = index == 40 ? 115 : 51;
        for (int t = 0; t <= rise + 214; t++)
        {
            SetSlidameFrame(t + clock);
            AdvanceSlidameEncounter(body);
        }
        Assert.True(body.Alive && !body.Visible);
        var fields = engine.Entities.OfType<SlidameField>().ToArray();
        Assert.Equal(count, fields.Length);
        var positions = fields.Select(f => f.Origin).ToArray();
        var sides = engine.Entities.OfType<SlidameSideDevice>().ToArray();
        Assert.Equal(2, sides.Length);
        Assert.All(sides, side =>
        {
            Assert.True(side.Finished && !side.Visible);
            Assert.Equal(CollisionData.NONE, side.CollisionData);
        });
        FallAtX2Encounter(player, start + (dx, dy), Direction.LEFT);
        StepSlidamePlayer(body, player, rise + 215 + clock, Keys.NONE);
        Assert.Contains(fields, f => f.GetPlayerSolidContact(player).WallJumpSide != Direction.NONE);
        StepSlidamePlayer(body, player, rise + 216 + clock, Keys.JUMP);
        Assert.True(player.WallJumping);
        Assert.Equal(positions, fields.Select(f => f.Origin));
    }

    [Theory]
    [InlineData(56, 105, 423, 8)]
    [InlineData(21, 175, 1471, 24)]
    public void SlidameUpperGapAllowsAscentAtBothInnerEdgesAndLeavesTheCenterClear(
        int index, int rise, int y, int distance)
    {
        var (body, player) = LoadSlidamePlacement(index);
        int x = body.PixelOrigin.X.Floor();
        int frame = 51;
        for (int t = 0; t <= rise + 214; t++)
        {
            SetSlidameFrame(frame++);
            AdvanceSlidameEncounter(body);
        }
        engine.Camera.LeftTop = (x - 128, y - 112);
        foreach (int dx in new[] { -distance, distance, 0 })
        {
            // One draw request makes this row eligible for the next visit.
            player.NoClip = true;
            SetSlidameFrame(frame++);
            AdvanceSlidameEncounter(body);
            player = NewX2EncounterPlayer();
            FallAtX2Encounter(player, (x + dx, y), dx > 0 ? Direction.RIGHT : Direction.LEFT);
            StepSlidamePlayer(body, player, frame++, Keys.NONE);
            Assert.Equal(x + dx - System.Math.Sign(dx), player.PixelOrigin.X.Floor());
            StepSlidamePlayer(body, player, frame++, Keys.JUMP);
            Assert.Equal(dx != 0, player.WallJumping);
            for (int t = 0; t < 6; t++)
                StepSlidamePlayer(body, player, frame++, Keys.JUMP);
            Assert.Equal(y + (dx != 0 ? -5 : 9), player.PixelOrigin.Y.Floor());
            if (dx == 0) continue;
            for (int t = 0; t < 3; t++)
                StepSlidamePlayer(body, player, frame++, Keys.JUMP);
            Assert.Equal(y - 19, player.PixelOrigin.Y.Floor());
            Assert.Equal(x + dx + (dx < 0 ? 6 : -7), player.PixelOrigin.X.Floor());
        }
    }
}
