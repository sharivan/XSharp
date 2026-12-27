using System.Buffers.Binary;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.Demos;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Keep checkpoint metadata and isolate camera admission from enemy and
    // music loading. The opening pixel test below uses the complete package.
    private static LevelPackage X2BackgroundPoints(int stage, bool native = true, bool pinned = true, bool events = true)
    {
        using var zip = OpenCameraPackage(stage.ToString("00"), "X2");
        using var metadata = zip.GetEntry("level.json")!.Open();
        var source = JsonNode.Parse(metadata)!;
        var entries = LevelPackageTests.Fixture();
        var level = entries["level.json"];
        foreach (string key in new[] { "game", "stageId", "id" }) level[key] = source[key]!.DeepClone();
        level["nativeControllers"] = native;
        if (pinned) level["sourceSha1"] = source["sourceSha1"]!.DeepClone();
        if (events) entries["events/native.json"] = new JsonArray();
        using var points = zip.GetEntry("checkpoints/checkpoints.json")!.Open();
        entries["checkpoints/checkpoints.json"] = JsonNode.Parse(points)!;
        using var stream = LevelPackageTests.Archive(entries);
        return LevelPackage.Read(stream);
    }

    private void LoadX2BackgroundPoint(LevelPackage package, ushort point, bool authored = false)
    {
        var loader = new JsonLevelLoader(package);
        Set("customLevel", loader);
        Set("<CurrentStage>k__BackingField", package.Stage);
        Set("<CurrentLevelPackage>k__BackingField", package);
        Set("<CurrentResourceState>k__BackingField", loader.ResourcesFor(point));
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Checkpoint), typeof(BackgroundFollow) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };

        Set("loadingLevel", true);
        loader.ApplyCheckpoints(engine);
        if (authored)
            engine.Entities.Create<BackgroundFollow>(new { CheckpointModes = "Hold" }).Target.Spawn();
        engine.CurrentCheckpoint = engine.Checkpoints[point];
        Set("loadingLevel", false);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(engine.CurrentCheckpoint.CameraPos + new Vector(128, 128), false);
        Assert.Equal(engine.CurrentCheckpoint.CameraPos, engine.Camera.LeftTop);
        engine.CompleteGameplaySpawns();
    }

    private void AdvanceX2Background(BackgroundFollow follow, X2CameraTileQueue queue)
    {
        var camera = engine.Camera.LeftTop;
        var before = follow.BackgroundCameraPosition;
        var offset = engine.CurrentCheckpoint.ForceBackground;
        queue.Clear();
        var step = queue.AppendHalfSpeedBackground((ushort)before.X.Floor(), (ushort)before.Y.Floor(),
            (ushort)camera.X.Floor(), (ushort)camera.Y.Floor(), (short)offset.X.Floor(), (short)offset.Y.Floor());
        follow.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(new Vector(step.X, step.Y), follow.BackgroundCameraPosition);
    }

    [Fact]
    public void X2CentipedeOpeningFollowsTheReadyCameraAndFillsTheUpperBackground()
    {
        var package = PalettePackage("X2", 5);
        PrepareEventSpawning();
        LoadX2BackgroundPoint(package, 0);
        var follow = Assert.IsType<BackgroundFollow>(BackgroundLayout.FindScroll());
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.Equal(new Vector(0, 136), follow.BackgroundCameraPosition);
        Assert.Equal(new Vector(0, 128), follow.Offset);
        var queue = new X2CameraTileQueue();
        for (int i = 1; i <= 8; i++)
        {
            AdvanceX2Background(follow, queue);
            Assert.Equal(new Vector(0, 136 + 16 * i), follow.BackgroundCameraPosition);
        }
        engine.Camera.LeftTop = (0, 280);
        AdvanceX2Background(follow, queue);
        Assert.Equal(new Vector(0, 268), follow.BackgroundCameraPosition);

        // Probe real layout, map, tile and palette indices in both planes.
        // The foreground orb covers a different cell from the missing bands.
        int Index(string layer, int x, int y)
        {
            var data = package.Entries;
            var layout = data["layouts/layouts.json"].EnumerateArray().Single(l =>
                l.GetProperty("name").GetString() == layer + "Layout");
            int scene = layout.GetProperty("scenes")[y / 256][x / 256].GetInt32();
            int block = data["scenes/scenes.json"][scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = data["blocks/blocks.json"][block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            var cell = data[$"tilemaps/{layer}Tilemap.json"].GetProperty("maps")[map]
                .GetProperty("cells")[y / 8 % 2][x / 8 % 2];
            int tile = cell.GetProperty("tile").GetInt32();
            int u = cell.GetProperty("mirrored").GetBoolean() ? 7 - x % 8 : x % 8;
            int v = cell.GetProperty("flipped").GetBoolean() ? 7 - y % 8 : y % 8;
            int color = data[$"tilesets/{layer}Tileset.json"].GetProperty("tiles")[tile].GetProperty("data")[v][u].GetInt32();
            return color == 0 ? 0 : cell.GetProperty("palette").GetInt32() * 16 + color;
        }

        int bg = follow.BackgroundCameraPosition.Y.Floor();
        Assert.Equal(54, Index("Foreground", 104, 280 + 70));
        Assert.Equal(0, Index("Foreground", 16, 280 + 45));
        Assert.Equal(95, Index("Background", 16, bg + 45));
        Assert.Equal(0, Index("Background", 16, 140 + 115));
        Assert.Equal(95, Index("Background", 16, 140 + 116));
        engine.Camera.LeftTop = (9, 279);
        AdvanceX2Background(follow, queue);
        Assert.Equal(new Vector(4, 267), follow.BackgroundCameraPosition);
    }

    [Fact]
    public void X2CentipedeOpeningRunsTheOrbPaletteWhileBackgroundRowsCatchUp()
    {
        PrepareEventSpawning();
        LoadX2BackgroundPoint(X2BackgroundPoints(5), 0);
        var follow = Assert.IsType<BackgroundFollow>(BackgroundLayout.FindScroll());
        var palette = new AnimationPalette();
        engine.ForegroundPalette = engine.BackgroundPalette = palette;
        using var zip = OpenCameraPackage("05", "X2");
        const string program = "animations/palette-0D.json";
        using var stream = zip.GetEntry(program)!.Open();
        var data = JsonSerializer.Deserialize<PaletteAnimationData>(stream)!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var animation = engine.Entities.Create<PaletteAnimation>(new
        {
            Origin = new Vector(128, 384), Program = program, SpawnOnCameraColumn = true,
            ActivationBounds = new Box(0, 0, 511, 8191), RequireLivingPlayer = false
        }).Target;
        animation.Prepare(data);
        animation.Spawn();
        engine.CompleteGameplaySpawns();
        for (int i = 1; i <= 22; i++)
        {
            engine.AdvanceX2OpeningEffects(StageReadySequence.Allocated - i);
            Assert.Equal(new Vector(0, System.Math.Min(136 + i * 16, 264)), follow.BackgroundCameraPosition);
            Assert.Equal(default, palette.GetColor(95));
            if (i == 1) Assert.Equal(default, palette.GetColor(54));
            if (i is 2 or 3 or 22) Assert.Equal(new Color(80, 232, 72), palette.GetColor(54));
            if (i is 12 or 13) Assert.Equal(new Color(0, 216, 184), palette.GetColor(54));
        }
    }

    [Theory]
    [InlineData(5, 3, 3584, 776, 8)]
    [InlineData(11, 2, 1408, 1536, 3)]
    public void X2CentipedeOpeningAlsoTracksDisplacedRestartPages(int stage, int point, int x, int y, int ticks)
    {
        PrepareEventSpawning();
        LoadX2BackgroundPoint(X2BackgroundPoints(stage), (ushort)point);
        var follow = Assert.IsType<BackgroundFollow>(BackgroundLayout.FindScroll());
        var queue = new X2CameraTileQueue();
        for (int i = 0; i < ticks; i++) AdvanceX2Background(follow, queue);
        Assert.Equal(new Vector(x, y), follow.BackgroundCameraPosition);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[0]);
        Assert.Equal(new Vector(x, y), follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(5, 1, 3)]
    [InlineData(5, 2, 3)]
    [InlineData(11, 1, 2)]
    public void X2CentipedeOpeningKeepsTheCameraLiveWhenARespawnMarkerChanges(int stage, int start, int next)
    {
        PrepareEventSpawning();
        LoadX2BackgroundPoint(X2BackgroundPoints(stage), (ushort)start);
        var follow = Assert.IsType<BackgroundFollow>(BackgroundLayout.FindScroll());
        var queue = new X2CameraTileQueue();
        var saved = follow.BackgroundCameraPosition;
        AdvanceX2Background(follow, queue);
        Assert.Equal(saved, follow.BackgroundCameraPosition);
        var point = engine.Checkpoints[next].Target;
        engine.Camera.SetOrigin(point.CameraPos + new Vector(128, 128), false);
        for (int i = 0; i < 20; i++) AdvanceX2Background(follow, queue);
        var target = point.CameraPos.Scale(0.5f) + point.ForceBackground;
        Assert.Equal(target, follow.BackgroundCameraPosition);
        Assert.NotEqual(target, point.BackgroundPos);
        engine.RecordRespawnCheckpoint(point);
        AdvanceX2Background(follow, queue);
        Assert.Equal(target, follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(8, 1)]
    [InlineData(12, 0)]
    public void X2CentipedeOpeningLeavesSettledPointsAndScriptedModesAlone(int stage, int point)
    {
        PrepareEventSpawning();
        LoadX2BackgroundPoint(X2BackgroundPoints(stage), (ushort)point);
        Assert.Null(BackgroundLayout.FindScroll());
    }

    [Theory]
    [InlineData(true, true, true, true)]
    [InlineData(false, true, true, false)]
    [InlineData(true, false, true, false)]
    [InlineData(true, true, false, false)]
    public void X2CentipedeOpeningHonorsAuthoredFollowersAndPackageOptOut(bool native, bool pinned, bool events, bool authored)
    {
        PrepareEventSpawning();
        LoadX2BackgroundPoint(X2BackgroundPoints(5, native, pinned, events), 0, authored);
        var follows = engine.Entities.OfType<BackgroundFollow>();
        if (authored) Assert.Equal(BackgroundFollowMode.Hold, Assert.Single(follows).Mode);
        else Assert.Empty(follows);
    }

    [Fact]
    public void X2CentipedeOpeningLeavesAgileInControlDuringTheBossFight()
    {
        var boss = EnterAgileRoom();
        LoadX2BackgroundPoint(X2BackgroundPoints(11), 2);
        Assert.Single(engine.Entities.OfType<BackgroundFollow>());
        engine.Camera.LeftTop = (3072, 3072);
        TickAgile(boss, 3);
        Assert.Same(boss, BackgroundLayout.FindScroll());
        Assert.True(boss.BackgroundVisible);
        Assert.Equal(new Vector(1520, 1360), boss.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(2, 0, 5, false, 200)]
    [InlineData(2, 1, 5, false, 136)]
    [InlineData(12, 0, 5, false, 136)]
    [InlineData(2, 0, 4, false, 136)]
    [InlineData(2, 0, 5, true, 136)]
    public void X2CentipedeOpeningRestoresOnlyAnActiveHalfSpeedPage(int mode, int held, int stage, bool authored, int y)
    {
        PrepareEventSpawning();
        LoadX2BackgroundPoint(X2BackgroundPoints(5), 0, authored);
        var follow = Assert.IsType<BackgroundFollow>(BackgroundLayout.FindScroll());
        byte[] ram = new byte[8192];
        ram[0x1FAD] = (byte)stage;
        ram[0x1E99] = (byte)mode;
        ram[0x1EAA] = (byte)held;
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(0x1EA0), 200);
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(0x1EA4), 128);
        Assert.Equal(Vector.NULL_VECTOR, engine.RestoreX2Scenery(ram));
        Array.Clear(ram);
        Assert.Equal(new Vector(0, y), follow.BackgroundCameraPosition);
        engine.AdvanceX2OpeningEffects(StageReadySequence.Allocated);
        Assert.Equal(new Vector(0, y), follow.BackgroundCameraPosition);
        if (y == 200)
        {
            engine.AdvanceX2OpeningEffects(StageReadySequence.Allocated - 1);
            Assert.Equal(new Vector(0, 216), follow.BackgroundCameraPosition);
            engine.AdvanceX2OpeningEffects(0);
            Assert.Equal(new Vector(0, 232), follow.BackgroundCameraPosition);
            engine.AdvanceX2OpeningEffects(-1);
            Assert.Equal(new Vector(0, 232), follow.BackgroundCameraPosition);
        }
    }
}
