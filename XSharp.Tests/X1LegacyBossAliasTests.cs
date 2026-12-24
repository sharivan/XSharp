using System.Text.Json.Nodes;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void LoadLegacyBossPlacement(OriginalGame map, int stage, string name,
        int subtype = 0, int? id = null, bool explicitX1 = false)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = map.ToString();
        fixture["level.json"]["stageId"] = stage;
        var properties = new JsonObject
        {
            ["origin"] = new JsonObject { ["x"] = 640, ["y"] = 512 },
            ["subid"] = subtype
        };
        if (id.HasValue) properties["id"] = id.Value;
        if (explicitX1) properties["game"] = "X1";
        fixture["entities/entities.json"].AsArray().Add(new JsonObject
        {
            ["ClassName"] = name,
            ["Properties"] = properties
        });
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        Assert.Equal(map, engine.CurrentGame);
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
    }

    [Theory]
    [InlineData(OriginalGame.X2, 1, "boss_flame_mammoth", 0x0C)] // Cannon Driver
    [InlineData(OriginalGame.X3, 14, "boss_bosspider", 0x63)]   // Vile Mk-II
    public void X1LegacyBossAliasNeverBorrowsTheMapsFactoryWhenX1IsAbsent(
        OriginalGame map, int stage, string alias, int id)
    {
        int calls = 0;
        engine.Content.Register(map, (ushort)id, (_, _, _) => { calls++; return null!; });

        // Only an unqualified numeric placement should use the map's game.
        LoadLegacyBossPlacement(map, stage, "original_object", id: id);
        Assert.Equal(1, calls);
        Assert.Throws<InvalidDataException>(() =>
            LoadLegacyBossPlacement(map, stage, "original_object", id: id, explicitX1: true));
        Assert.Equal(1, calls);
        Assert.Throws<InvalidDataException>(() => LoadLegacyBossPlacement(map, stage, alias));
        Assert.Equal(1, calls);
    }

    [Theory]
    [InlineData("boss_armored_armadillo", 0x14)]
    [InlineData("boss_boomer_kuwanger", 0x05)]
    [InlineData("boss_bosspider", 0x63)]
    [InlineData("boss_chill_penguin", 0x02)]
    [InlineData("boss_flame_mammoth", 0x0C)]
    [InlineData("boss_launch_octupus", 0x07)]
    [InlineData("boss_rangda_bangda", 0x5D)]
    [InlineData("boss_spirk_mandrill", 0x31)]
    [InlineData("boss_spark_mandrill", 0x31)]
    [InlineData("boss_sting_chameleon", 0x0A)]
    public void X1LegacyBossAliasUsesItsX1FactoryAndPreservesTheSelector(string alias, int id)
    {
        int localCalls = 0;
        engine.Content.Register(OriginalGame.X2, (ushort)id, (_, _, _) => { localCalls++; return null!; });
        var requests = new List<(ushort Subtype, Vector Origin)>();
        engine.Content.Register(OriginalGame.X1, (ushort)id, (host, subtype, origin) =>
        {
            requests.Add((subtype, origin));
            return host.Entities.Create<ColumnSpriteProbe>(new { Origin = origin }).Target;
        });

        LoadLegacyBossPlacement(OriginalGame.X2, 1, alias, subtype: 3);
        Assert.Equal(0, localCalls);
        Assert.Equal(((ushort)3, new Vector(640, 512)), Assert.Single(requests));
        Assert.Equal(alias, Assert.Single(engine.Entities.OfType<ColumnSpriteProbe>()).MapClassName);
    }

    [Theory]
    [InlineData(OriginalGame.X1, 7, false, false)]
    [InlineData(OriginalGame.X1, 9, false, true)]
    [InlineData(OriginalGame.X2, 9, false, false)]
    [InlineData(OriginalGame.X2, 9, true, false)]
    [InlineData(OriginalGame.X3, 9, false, false)]
    [InlineData(OriginalGame.X3, 9, true, false)]
    public void X1LegacyBossAliasKeepsKuwangersRoomAndFortressAdmission(OriginalGame map, int stage, bool numeric, bool rematch)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<Kuwanger>(KuwangerAtlas.Sheet, "Body", 1);
        Get<Dictionary<string, int>>("precachedPalettesByName")[KuwangerAtlas.Sheet] = 0;
        engine.Content.RegisterModule(new X1BossesModule());
        if (numeric)
            LoadLegacyBossPlacement(map, stage, "original_object", id: 0x05, explicitX1: true);
        else
            LoadLegacyBossPlacement(map, stage, "boss_boomer_kuwanger");

        var boss = Assert.Single(engine.Entities.OfType<Kuwanger>());
        Assert.Equal(rematch, boss.Fortress);
        Assert.Equal(rematch, boss.SpawnOnCameraColumn);
        Assert.False(boss.Respawnable);
        if (rematch) Assert.Null(engine.Boss);
        else Assert.Same(boss, engine.Boss);
    }

    [Fact]
    public void X1LegacyBossAliasHonorsTheModulesDeclinedKuwangerSubtype()
    {
        engine.Content.RegisterModule(new X1BossesModule());
        LoadLegacyBossPlacement(OriginalGame.X1, 9, "boss_boomer_kuwanger", subtype: 1);
        Assert.Empty(engine.Entities.OfType<Boss>());
        Assert.Null(engine.Boss);
    }
}
