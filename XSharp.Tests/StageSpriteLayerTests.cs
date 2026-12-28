using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.IO;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    public sealed class LayerSpriteProbe : Sprite { }

    public sealed class LayerShotProbe : Weapon
    {
        public Player Owner { get => (Player) Shooter; set => Shooter = value; }
    }

    [Theory]
    [InlineData("Automatic", 1, 1)]
    [InlineData(BehindTiles, 0, 0)]
    [InlineData(AboveTiles, 1, 1)]
    public void StageSpriteLayerProjectileSamplesPlayerAtSpawnAndItemTracerForcesHigh(string actors, int shotLayer, int cursorLayer)
    {
        PrepareEventSpawning();
        StagePlayerLayer(LayerFixture("Automatic", actors));
        var player = engine.Player;
        player.SetSceneLayer(SpriteLayerMode.AboveHighTiles);
        foreach (var type in new[] { typeof(Weapon), typeof(LayerShotProbe), typeof(X2ItemTracerWeapon) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = engine.Entities.Create<LayerShotProbe>(new { Owner = player }).Target;
        shot.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.Equal(shotLayer, shot.Layer);
        player.SetSceneLayer(SpriteLayerMode.BehindHighTiles);
        Assert.Equal(shotLayer, shot.Layer);
        PrepareFacingSprite<X2ItemTracerWeapon>("X2 Item Tracer", "Cursor", 10);
        var tracer = engine.Entities.Create<X2ItemTracerWeapon>(new { PlayerOwner = player }).Target;
        tracer.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.Equal(cursorLayer, tracer.Layer);
    }

    private const string BehindTiles = "BehindHighTiles";
    private const string AboveTiles = "AboveHighTiles";

    private static LevelPackage LayerFixture(string playerLayer, string actorLayer, string? first = null)
    {
        var entries = LevelPackageTests.Fixture();
        var level = entries["level.json"];
        level["playerLayer"] = playerLayer;
        level["actorLayer"] = actorLayer;
        if (first != null)
        {
            var checkpoints = new JsonArray();
            for (int i = 0; i < 2; i++)
                checkpoints.Add(new JsonObject
                {
                    ["id"] = i,
                    ["spawn"] = JsonNode.Parse("""{"x":32,"y":120}"""),
                    ["camera"] = JsonNode.Parse("""{"x":0,"y":0}"""),
                    ["boundingBox"] = JsonNode.Parse("""{"origin":{"x":0,"y":0},"mins":{"x":0,"y":0},"maxs":{"x":256,"y":224}}"""),
                    ["playerLayer"] = i == 0 ? first : "Automatic"
                });
            entries["checkpoints/checkpoints.json"] = checkpoints;
        }
        using var file = LevelPackageTests.Archive(entries);
        return LevelPackage.Read(file);
    }

    [Theory]
    [InlineData("X1", 0, 0)]
    [InlineData("X1", 1, 1)]
    [InlineData("X1", 5, 0)]
    [InlineData("X2", 1, 0)]
    [InlineData("X2", 5, 1)]
    [InlineData("X3", 1, 0)]
    [InlineData("X3", 5, 0)]
    public void StageSpriteLayerUsesEachOriginalPlayerTable(string game, int id, int layer)
    {
        PrepareEventSpawning();
        Assert.Equal(layer, StagePlayerLayer(PalettePackage(game, (ushort)id)));
    }

    [Theory]
    [InlineData(BehindTiles, AboveTiles, 0, 1)]
    [InlineData(AboveTiles, BehindTiles, 1, 0)]
    public void StageSpriteLayerMapOverridesPlayerAndActorsIndependently(string player, string actors, int x, int actor)
    {
        PrepareEventSpawning();
        int actual = StagePlayerLayer(LayerFixture(player, actors));
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        var hud = engine.Entities.Create<BossHealthHUD>().Target;
        int hudPlane = hud.Layer;
        hud.Spawn();
        var normal = engine.Entities.Create<LayerSpriteProbe>().Target;
        normal.Spawn();
        var pinned = engine.Entities.Create<LayerSpriteProbe>(new { Layer = 1 - actor }).Target;
        pinned.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.Equal((x, actor, 1 - actor, hudPlane), (actual, normal.Layer, pinned.Layer, hud.Layer));
        Assert.Contains(normal, engine.GetSprites(actor));
        Assert.Contains(pinned, engine.GetSprites(1 - actor));
        Assert.DoesNotContain(normal, engine.GetSprites(1 - actor));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    public void StageSpriteLayerCheckpointSelectionSurvivesReloadAndFallsBackToTheMap(int point, int expected)
    {
        PrepareEventSpawning();
        var level = LayerFixture(BehindTiles, "Automatic", AboveTiles);
        var loader = new JsonLevelLoader(level);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(Checkpoint).AssemblyQualifiedName!] =
            new(typeof(Checkpoint)) { Called = true };
        loader.ApplyCheckpoints(engine);
        Set("currentCheckpoint", engine.Checkpoints[point]);
        Assert.Equal(expected, StagePlayerLayer(level));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void StageSpriteLayerRejectsInvalidPlacementBeforeSpawn(int layer)
    {
        var schema = EntitySchema.Describe("probe", typeof(LayerSpriteProbe));
        var properties = System.Text.Json.JsonSerializer.SerializeToElement(new { layer });
        Assert.Throws<InvalidDataException>(() => EntitySchema.ReadProperties(schema, properties, rejectUnknown: false));
    }

    [Theory]
    [InlineData("Automatic", 1, 0)]
    [InlineData(AboveTiles, 1, 1)]
    [InlineData(BehindTiles, 0, 0)]
    public void StageSpriteLayerChangesActiveListsOnceAndRestoresScriptPriority(string author, int scene, int restored)
    {
        PrepareEventSpawning();
        StagePlayerLayer(LayerFixture(author, "Automatic"));
        var player = engine.Player;
        Get<List<Sprite>[]>("sprites")[player.Layer].Add(player);
        var actors = new List<LayerSpriteProbe>();
        for (int i = 0; i < 2; i++)
        {
            var actor = engine.Entities.Create<LayerSpriteProbe>(new { Layer = i }).Target;
            actors.Add(actor);
            actor.Spawn();
        }
        engine.CompleteGameplaySpawns();
        player.SetSceneLayer(SpriteLayerMode.AboveHighTiles);
        player.SetSceneLayer(SpriteLayerMode.AboveHighTiles);
        Check(scene);
        player.SetSceneLayer(SpriteLayerMode.Automatic);
        Check(restored);

        void Check(int plane)
        {
            Assert.Equal(plane, player.Layer);
            Assert.Single(engine.GetSprites(plane), s => s == player);
            Assert.DoesNotContain(player, engine.GetSprites(1 - plane));
            for (int i = 0; i < 2; i++)
                Assert.Same(actors[i], engine.GetSprites(i).ElementAt(actors[i].Priority));
        }
    }

    [Theory]
    [InlineData("x", AboveTiles, null)]
    [InlineData(BehindTiles, "7", null)]
    [InlineData("Automatic", "Automatic", "Actors")]
    public void StageSpriteLayerRejectsUnknownSettingNames(string player, string actors, string? checkpoint)
    {
        Assert.Throws<InvalidDataException>(() => LayerFixture(player, actors, checkpoint));
    }
}
