using Moq;
using Moq.Protected;
using System.Reflection;
using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public class LevelReaderTests : IDisposable
{
    private readonly Mock<BaseEngine> engine = new();
    private readonly List<MemoryTexture> textures = [];

    public LevelReaderTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine.Object);
        var world = Activator.CreateInstance(typeof(World), BindingFlags.Instance | BindingFlags.NonPublic, null, [1, 1], null);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine.Object, world);
        SetField("precachedPalettes", new List<Palette>());
        SetField("precachedPalettesByName", new Dictionary<string, int>());
        PrepareMemoryGraphics(engine, textures);
    }

    internal static void PrepareMemoryGraphics(Mock<BaseEngine> engine, List<MemoryTexture> textures)
    {
        engine.Setup(value => value.CreateEmptyTexture(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<Format>()))
            .Returns((int width, int height, Format format) =>
            {
                var texture = new MemoryTexture(width, height, format);
                textures.Add(texture);
                return texture;
            });
        engine.Setup(value => value.CreateDataStream(It.IsAny<IntPtr>(), It.IsAny<int>(), true, true))
            .Returns((IntPtr pointer, int length, bool read, bool write) =>
            {
                var stream = new Mock<DataStream>();
                int position = 0;
                stream.Setup(value => value.Write(It.IsAny<int>())).Callback<int>(value =>
                {
                    Marshal.WriteInt32(pointer + position, value);
                    position += 4;
                });
                return stream.Object;
            });
        engine.Protected().Setup<Palette>("CreatePalette", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<int>(), ItExpr.IsAny<string>(), ItExpr.IsAny<int>())
            .Returns((ITexture texture, int index, string name, int count) => new MemoryPalette(texture, index, name, count).Initialize());
        engine.Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns((int id) => new Mock<Scene>(id).Object);
    }

    private void SetField(string name, object value)
    {
        typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine.Object, value);
    }

    [Theory]
    [InlineData("aboveActors")]
    [InlineData("visible")]
    [InlineData("downLayerVisible")]
    [InlineData("upLayerVisible")]
    public void InvalidLayerFlagsFailBeforeAllocatingGraphics(string flag)
    {
        var fixture = LevelPackageTests.Fixture(); fixture["layouts/layouts.json"][0]![flag] = "true";
        using var stream = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => new LevelReader().Load(stream)); Assert.Empty(textures);
    }

    [Fact]
    public void AdditionalTileGridsOwnTheirGeometryGraphicsAndUnloadLifetime()
    {
        var fixture = LevelPackageTests.Fixture();
        var layouts = fixture["layouts/layouts.json"].AsArray();
        var extra = layouts[0]!.DeepClone(); extra["name"] = "Clouds"; extra["parentLayout"] = "ForegroundLayout"; extra["aboveActors"] = true; extra["downLayerVisible"] = false; extra["opacity"] = 0.5;
        layouts.Add(extra);
        using var stream = LevelPackageTests.Archive(fixture);
        var loader = new JsonLevelLoader(LevelPackage.Read(stream)); loader.Apply(engine.Object);
        var grid = Assert.Single(engine.Object.World.DecorativeLayers);
        Assert.Equal("Clouds", grid.Name); Assert.True(grid.AboveActors); Assert.False(grid.Background); Assert.False(grid.DownLayerVisible);
        Assert.NotNull(grid[0,0]); Assert.NotNull(grid.Tilemap); Assert.NotSame(grid.Tilemap,engine.Object.ForegroundTilemap);
        Assert.Equal(0.5f, grid.FadingControl.FadingLevel.W);
        var originalTexture = grid.Tilemap; loader.ApplyGraphics(engine.Object);
        Assert.NotSame(originalTexture,grid.Tilemap); Assert.NotNull(engine.Object.ForegroundTilemap);
        engine.Object.World.Clear(); Assert.Empty(engine.Object.World.DecorativeLayers); Assert.Null(grid.Tilemap);
    }

    [Fact]
    public void SourceMapLookupAccountsForReservedTransparentAtlasSlotAndChecksTheSourceExtent()
    {
        using var stream = LevelPackageTests.Archive(LevelPackageTests.Fixture());
        var package = LevelPackage.Read(stream);
        var loader = new JsonLevelLoader(package);
        loader.Apply(engine.Object);
        SetField("customLevel", loader);
        string tilemap = package.Resources("tilemaps").First().GetProperty("name").GetString()!;
        var resolved = engine.Object.ResolveLevelMap(tilemap, 0);
        Assert.Equal(1, resolved.ID);
        Assert.Same(engine.Object.World.ForegroundLayout.GetMapByID(1), resolved);
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.Object.ResolveLevelMap(tilemap, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.Object.ResolveLevelMap(tilemap, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.Object.ResolveLevelMap("missing", 0));
    }

    [Fact]
    public void LavaCollisionRestoresTheLoadedVariantAndFallsBackToInventoryForLegacySaves()
    {
        var file = ImportedResourceLevels().Select(row => (string)row[0])
            .Single(path => path.EndsWith(Path.Combine("X1", "04.xlevel")));
        var loader = new JsonLevelLoader(LevelPackage.Read(file));
        var host = engine.Object;
        var manager = new LevelTestGameManager(new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty("GameManager")!.SetValue(host, manager);
        loader.ApplyGeometry(host);
        var layout = host.World.ForegroundLayout;
        var terrain = new List<(Map Map, CollisionData Original)>();
        for (int i = 0; layout.GetMapByID(i) is { } map; i++)
            terrain.Add((map, map.CollisionData));
        Assert.Contains(terrain, entry => entry.Original == CollisionData.LAVA);

        var hot = loader.TerrainVariant;
        manager.Context.WeaponEnergy[BaseEngine.ShotgunIceWeaponId] = 0;
        Assert.Equal(hot, loader.TerrainVariant);
        loader.RestoreTerrainVariant(host, null);
        var frozen = loader.TerrainVariant;
        Assert.NotEqual(hot, frozen);
        Assert.All(terrain, entry => Assert.Equal(entry.Original == CollisionData.LAVA
            ? CollisionData.SOLID : entry.Original, entry.Map.CollisionData));
        loader.RestoreTerrainVariant(host, hot);
        Assert.All(terrain, entry => Assert.Equal(entry.Original, entry.Map.CollisionData));

        manager.Context.WeaponEnergy.Remove(BaseEngine.ShotgunIceWeaponId);
        loader.RestoreTerrainVariant(host, frozen);
        Assert.Equal(frozen, loader.TerrainVariant);
        Assert.Throws<InvalidDataException>(() => loader.RestoreTerrainVariant(host, "unknown"));
        Assert.Equal(frozen, loader.TerrainVariant);
        loader.RestoreTerrainVariant(host, null);
        Assert.All(terrain, entry => Assert.Equal(entry.Original, entry.Map.CollisionData));
    }

    [Theory]
    [InlineData(4, "shotgun_ice", 18, 0x6AD3, 0x6AD3, 0x6AD3, 0x6AD3, 0x6AD3)]
    [InlineData(4, "shotgun_ice", 82, 0x5FDB, 0x52CD, 0x5FDB, 0x52CD, 0x53DE)]
    [InlineData(6, "storm_tornado", 34, 0x7B99, 0x7B99, 0x439F, 0x439F, 0x7B99)]
    [InlineData(6, "storm_tornado", 50, 0x4396, 0x3BDF, 0x3BDF, 0x3BDF, 0x3BDF)]
    public void InventoryPaletteBanksFollowTheSelectedResource(int stage, string weapon, int slot, params int[] words)
    {
        string file = ImportedResourceLevels().Select(a => (string)a[0])
            .Single(path => path.EndsWith(Path.Combine("X1", $"{stage:00}.xlevel")));
        using var stream = File.OpenRead(file);
        var package = LevelPackage.Read(stream);
        var loader = new JsonLevelLoader(package);
        var host = engine.Object;
        var manager = new XSharp.Engine.Games.LevelTestGameManager(new XSharp.Engine.Levels.LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty("GameManager")!.SetValue(host, manager);
        loader.ApplyGraphics(host);
        var primary = host.ForegroundPalette;
        int allocated = textures.Count;
        manager.Context.WeaponEnergy[weapon] = 0;
        typeof(BaseEngine).GetProperty("CurrentResourceState")!.SetValue(host, package.DefaultResources);
        loader.RefreshInventoryPalette(host);
        Assert.NotSame(primary, host.ForegroundPalette);
        foreach (var state in package.AvailableResourceStates)
        {
            loader.SelectGraphics(host, state);
            int word = words[state.Palette];
            var expected = new Color((byte)((word & 31) << 3), (byte)((word >> 5 & 31) << 3), (byte)((word >> 10 & 31) << 3), (byte)255);
            Assert.Equal(expected, host.ForegroundPalette.GetColor(slot));
            Assert.Equal(expected, host.BackgroundPalette.GetColor(slot));
        }
        manager.Context.WeaponEnergy.Clear();
        loader.RefreshInventoryPalette(host);
        Assert.Same(primary, host.ForegroundPalette);
        Assert.Equal(allocated, textures.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ForegroundOnlyMapDropsPreviousBackgroundAndRestoresColorsAfterDeviceReset(bool reusePalette)
    {
        var host = engine.Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.Entities))!.SetValue(host, new XSharp.Engine.Entities.EntityFactory());
        var first = LevelPackageTests.Fixture();
        var layouts = first["layouts/layouts.json"].AsArray();
        var background = layouts[0]!.DeepClone();
        background["name"] = "BackgroundLayout";
        layouts.Add(background);
        using var firstStream = LevelPackageTests.Archive(first);
        new JsonLevelLoader(LevelPackage.Read(firstStream)).Apply(host);
        var previous = host.BackgroundPalette;
        Assert.NotNull(previous);
        Assert.NotNull(host.BackgroundTilemap);

        host.World.Clear();
        var second = LevelPackageTests.Fixture();
        if (!reusePalette) second["palettes/test.json"]["colors"]![1] = "#FF00FF00";
        using var secondStream = LevelPackageTests.Archive(second);
        var loader = new JsonLevelLoader(LevelPackage.Read(secondStream));
        SetField("customLevel", loader);
        loader.Apply(host);
        Assert.Equal(reusePalette, ReferenceEquals(previous, host.ForegroundPalette));
        var held = new Color(19, 93, 57, 255);
        host.ForegroundPalette.SetColors(251, [held]);
        var saved = LevelPaletteSnapshot.Read(LevelPaletteSnapshot.Capture(host).Serialize());
        Assert.Null(host.BackgroundPalette);
        Assert.Null(host.BackgroundTilemap);
        Assert.Null(saved.Background);

        // Rebuild the graphics and palette cache in memory, without ticking the level.
        foreach (var texture in textures) texture.Dispose();
        host.ForegroundPalette = host.BackgroundPalette = null;
        SetField("precachedPalettes", new List<Palette>());
        SetField("precachedPalettesByName", new Dictionary<string, int>());
        loader.ApplyGraphics(host);
        Assert.NotEqual(held, host.ForegroundPalette.GetColor(251));
        saved.Apply(host);
        Assert.Equal(held, host.ForegroundPalette.GetColor(251));
        Assert.Null(host.BackgroundPalette);
        Assert.Null(host.BackgroundTilemap);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void JoiningPaletteBanksPreservesActiveColorsAndResetsOnlyTheReturningBank(bool keepForeground)
    {
        const string weapon = BaseEngine.ShotgunIceWeaponId;
        var fixture = LevelPackageTests.Fixture();
        var layouts = fixture["layouts/layouts.json"].AsArray();
        var background = layouts[0]!.DeepClone();
        background["name"] = "BackgroundLayout";
        layouts.Add(background);
        var alternate = fixture["palettes/test.json"].DeepClone();
        alternate["name"] = "other";
        alternate["colors"]![1] = "#00FF00FF";
        fixture["palettes/other.json"] = alternate;
        fixture["layouts/palette-variant.json"] = new System.Text.Json.Nodes.JsonObject
        {
            ["weapon"] = weapon,
            ["foreground"] = keepForeground ? "test" : "other",
            ["background"] = keepForeground ? "other" : "test"
        };

        var level = new LevelDefinition("shared-palettes", () => LevelPackageTests.Archive(fixture));
        using var stream = level.OpenPackage();
        var loader = new JsonLevelLoader(LevelPackage.Read(stream));
        var host = engine.Object;
        var manager = new LevelTestGameManager(level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(host, manager);
        manager.Context.WeaponEnergy[weapon] = 0;
        loader.ApplyGraphics(host);
        var active = keepForeground ? host.ForegroundPalette : host.BackgroundPalette;
        var other = keepForeground ? host.BackgroundPalette : host.ForegroundPalette;
        Assert.NotSame(active, other);
        var original = other.GetColor(1);
        Assert.NotEqual(active.GetColor(1), original);
        var held = new Color(19, 93, 57, 255);
        active.SetColors(251, [held]);
        other.SetColors(1, [Color.Blue]);

        // A/B or B/A becomes A/A. A stopped writer cannot repair a lost color.
        manager.Context.WeaponEnergy.Remove(weapon);
        loader.RefreshInventoryPalette(host);
        Assert.Same(active, host.ForegroundPalette);
        Assert.Same(active, host.BackgroundPalette);
        Assert.Equal(held, active.GetColor(251));

        // A remains in use while B returns with its original authored colors.
        active.SetColors(251, [Color.Yellow]);
        manager.Context.WeaponEnergy[weapon] = 0;
        loader.RefreshInventoryPalette(host);
        Assert.Same(keepForeground ? active : other, host.ForegroundPalette);
        Assert.Same(keepForeground ? other : active, host.BackgroundPalette);
        Assert.Equal(Color.Yellow, active.GetColor(251));
        Assert.Equal(original, other.GetColor(1));
    }

    [Theory]
    [InlineData(4, "shotgun_ice", false, false)]
    [InlineData(4, "shotgun_ice", true, true)]
    [InlineData(6, "storm_tornado", true, false)]
    [InlineData(6, "storm_tornado", false, true)]
    public void PendingInventoryPaletteChangeRestoresVisibleBanksUntilNextSelection(
        int stage, string weapon, bool initiallyOwned, bool rebuildGraphics)
    {
        string path = ImportedResourceLevels().Select(row => (string)row[0])
            .Single(file => file.EndsWith(Path.Combine("X1", $"{stage:00}.xlevel")));
        var package = LevelPackage.Read(path);
        var level = LevelDefinition.FromFile(path, StageVariant.Automatic);
        var manager = new LevelTestGameManager(level);
        var host = engine.Object;
        var loader = new JsonLevelLoader(package.ForResources(package.DefaultResources), package);
        SetField("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.Entities))!.SetValue(host, new XSharp.Engine.Entities.EntityFactory());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(host, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(host, (ushort)stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(host, level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(host, package.DefaultResources);
        if (initiallyOwned) manager.Context.WeaponEnergy[weapon] = 0;
        loader.ApplyGraphics(host);
        var savedFront = host.ForegroundPalette;
        var savedBack = host.BackgroundPalette;
        var frontColor = new Color(13, 57, 95, 255);
        var backColor = new Color(81, 43, 219, 255);
        savedFront.SetColors(250, [frontColor]);
        savedBack.SetColors(251, [backColor]);

        // A grant or removal changes the inventory immediately. The screen
        // still uses the old banks until the next graphics selection.
        if (initiallyOwned) manager.Context.WeaponEnergy.Remove(weapon);
        else manager.Context.WeaponEnergy[weapon] = 0;
        var snapshot = LevelPaletteSnapshot.Read(LevelPaletteSnapshot.Capture(host).Serialize());
        savedFront.SetColors(250, [Color.Blue]);
        savedBack.SetColors(251, [Color.Yellow]);
        if (rebuildGraphics) loader.ApplyGraphics(host);
        else loader.RefreshInventoryPalette(host);
        var nextFront = host.ForegroundPalette;
        var nextBack = host.BackgroundPalette;
        Assert.NotSame(savedFront, nextFront);
        var nextFrontColor = nextFront.GetColor(250);
        var nextBackColor = nextBack.GetColor(251);
        int allocated = textures.Count;

        // A corrupt or mixed pair must not even change the active bindings.
        foreach (var invalid in new[]
        {
            snapshot with { Background = snapshot.Background with { Colors = [0] } },
            snapshot with { Background = snapshot.Background with { Name = nextBack.Name } },
            snapshot with { Background = null },
            snapshot with { Foreground = null }
        })
        {
            Assert.Throws<InvalidDataException>(() => invalid.Apply(host));
            Assert.Same(nextFront, host.ForegroundPalette);
            Assert.Same(nextBack, host.BackgroundPalette);
            Assert.Equal(nextFrontColor, nextFront.GetColor(250));
            Assert.Equal(nextBackColor, nextBack.GetColor(251));
        }

        snapshot.Apply(host);
        Assert.Same(savedFront, host.ForegroundPalette);
        Assert.Same(savedBack, host.BackgroundPalette);
        Assert.Equal(frontColor, host.ForegroundPalette.GetColor(250));
        Assert.Equal(backColor, host.BackgroundPalette.GetColor(251));
        Assert.Equal(!initiallyOwned, host.HasStageWeapon(weapon));

        loader.RefreshInventoryPalette(host);
        Assert.Same(nextFront, host.ForegroundPalette);
        Assert.Same(nextBack, host.BackgroundPalette);
        Assert.Equal(nextFrontColor, nextFront.GetColor(250));
        Assert.Equal(nextBackColor, nextBack.GetColor(251));
        Assert.Equal(allocated, textures.Count);
    }

    [Theory]
    [InlineData("X1", 2, 1, "homing_torpedo", StageVariant.OctopusDefeated)]
    [InlineData("X1", 4, 8, "shotgun_ice", StageVariant.PenguinDefeated)]
    [InlineData("X1", 6, 5, "storm_tornado", StageVariant.EagleDefeated)]
    [InlineData("X3", 1, 3, "gravity_well", StageVariant.BeetleDefeated)]
    [InlineData("X3", 2, 5, "triad_thunder", StageVariant.CatfishDefeated)]
    [InlineData("X3", 3, 1, "parasitic_bomb", StageVariant.HornetDefeated)]
    [InlineData("X3", 9, 5, "triad_thunder", StageVariant.CatfishDefeated)]
    public void CampaignDefeatDrivesVariantWithoutGrantingAWeapon(string game, int stage, int defeated,
        string weapon, StageVariant manual)
    {
        string path = ImportedResourceLevels().Select(a => (string)a[0])
            .Single(file => file.EndsWith(Path.Combine(game, $"{stage:00}.xlevel")));
        var source = Enum.Parse<XSharp.Engine.Content.OriginalGame>(game);
        var level = LevelDefinition.FromFile(path);
        var manager = new CampaignGameManager("variants", [level], level.Id) { SourceGame = source };
        var host = engine.Object;
        SetField("customLevel", new JsonLevelLoader(LevelPackage.Read(path)));
        typeof(BaseEngine).GetProperty("GameManager")!.SetValue(host, manager);
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(host, (ushort)stage);
        void Select(StageVariant variant) => typeof(BaseEngine).GetProperty("CurrentLevelDefinition")!
            .SetValue(host, LevelDefinition.FromFile(path, variant));
        Select(StageVariant.Automatic);
        manager.RecordMaverickDefeat(XSharp.Engine.Content.OriginalGame.X2, defeated);
        Assert.False(host.HasStageWeapon(weapon));
        manager.RecordMaverickDefeat(source, defeated);
        manager.RestoreState(manager.CaptureState());
        Assert.True(host.HasStageWeapon(weapon));
        Select(StageVariant.Original);
        Assert.False(host.HasStageWeapon(weapon));
        Select(manual);
        Assert.True(host.HasStageWeapon(weapon));
        Assert.Empty(manager.Context.WeaponEnergy);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    public void CampaignCountsDistinctMavericksForVileRoutes(int stage)
    {
        const XSharp.Engine.Content.OriginalGame game = XSharp.Engine.Content.OriginalGame.X3;
        var path = ImportedResourceLevels().Select(a => (string)a[0])
            .Single(file => file.EndsWith(Path.Combine("X3", $"{stage:00}.xlevel")));
        var level = LevelDefinition.FromFile(path);
        var manager = new CampaignGameManager("vile", [level], level.Id) { SourceGame = game };
        var host = engine.Object;
        SetField("customLevel", new JsonLevelLoader(LevelPackage.Read(path)));
        typeof(BaseEngine).GetProperty("GameManager")!.SetValue(host, manager);
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(host, (ushort)stage);
        for (int i = 1; i <= 8; i++)
        {
            manager.RecordMaverickDefeat(game, i);
            Assert.Equal(i is >= 2 and < 8, host.VileStageAccessible());
        }
    }

    [Theory]
    [InlineData("X1", 2, StageVariant.OctopusDefeated)]
    [InlineData("X1", 4, StageVariant.PenguinDefeated)]
    [InlineData("X1", 6, StageVariant.EagleDefeated)]
    [InlineData("X3", 1, StageVariant.BeetleDefeated)]
    [InlineData("X3", 2, StageVariant.CatfishDefeated)]
    [InlineData("X3", 3, StageVariant.HornetDefeated)]
    [InlineData("X3", 5, StageVariant.VileAccessible)]
    [InlineData("X3", 6, StageVariant.VileAccessible)]
    [InlineData("X3", 9, StageVariant.CatfishDefeated)]
    [InlineData("X3", 10, StageVariant.BitAndByteDestroyed)]
    public void StageVariantOverridesOnlyTheSelectedRoute(string game, int stage, StageVariant variant)
    {
        string path = ImportedResourceLevels().Select(a => (string)a[0])
            .Single(file => file.EndsWith(Path.Combine(game, $"{stage:00}.xlevel")));
        var package = LevelPackage.Read(path);
        var loader = new JsonLevelLoader(package);
        SetField("customLevel", loader);
        var host = engine.Object;
        var manager = new XSharp.Engine.Games.LevelTestGameManager(LevelDefinition.FromFile(path));
        typeof(BaseEngine).GetProperty("GameManager")!.SetValue(host, manager);
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(host, (ushort)stage);
        foreach (var selection in new[] { StageVariant.Original, variant })
        {
            var definition = LevelDefinition.FromFile(path, selection);
            var restored = LevelDefinition.FromFileState(definition.FileStateReference);
            Assert.Equal(selection, restored.Variant);
            Assert.Equal(definition.FilePath, restored.FilePath);
            typeof(BaseEngine).GetProperty("CurrentLevelDefinition")!.SetValue(host, restored);
            bool alternative = selection == variant;
            manager.Context.WeaponEnergy.Clear();
            if (!alternative)
                foreach (string weapon in new[] { "homing_torpedo", "shotgun_ice", "storm_tornado", "gravity_well", "triad_thunder", "parasitic_bomb" })
                    manager.Context.WeaponEnergy[weapon] = 0;
            if (game == "X1" && stage == 6)
            {
                var sources = package.Entries["entities/entities.json"].EnumerateArray()
                    .Where(e => e.GetProperty("ClassName").GetString() == "env_electric_discharge").ToArray();
                Assert.Equal(9, sources.Length);
                var slimer = Assert.Single(package.Entries["entities/entities.json"].EnumerateArray(),
                    e => e.GetProperty("ClassName").GetString() == "miniboss_thunder_slimer").GetProperty("Properties");
                Assert.False(slimer.TryGetProperty("subid", out _));
                Assert.Equal("3126", slimer.GetProperty("origin").GetProperty("x").GetString());
                Assert.Equal("929", slimer.GetProperty("origin").GetProperty("y").GetString());
                var lights = package.Entries["entities/entities.json"].EnumerateArray()
                    .Where(e => e.GetProperty("ClassName").GetString() == "env_power_plant_light")
                    .Select(e => e.GetProperty("Properties")).OrderBy(p => p.GetProperty("ActivationLeft").GetInt32()).ToArray();
                Assert.Equal(2, lights.Length);
                Assert.Equal(new[] { 304, 3452 }, lights.Select(p => p.GetProperty("ActivationLeft").GetInt32()));
                Assert.Equal(new[] { 2867, 7138 }, lights.Select(p => p.GetProperty("ActivationRight").GetInt32()));
                Assert.Equal(new[] { 1256, 6199 }, lights.Select(p => p.GetProperty("DarkLeft").GetInt32()));
                Assert.Equal(new[] { 515, 3743 }, lights.Select(p => p.GetProperty("OutageLeft").GetInt32()));
                foreach (string edge in new[] { "DarkRight", "OutageRight" })
                    Assert.Equal(new[] { 2561, 6912 }, lights.Select(p => p.GetProperty(edge).GetInt32()));
                Assert.Equal(alternative, host.HasStageWeapon("storm_tornado"));
                foreach (var source in sources)
                {
                    var policy = source.GetProperty("Properties");
                    Assert.Equal("Left", policy.GetProperty("TravelDirection").GetString());
                    Assert.Equal(64, policy.GetProperty("Interval").GetInt32());
                    Assert.Equal("storm_tornado", policy.GetProperty("DisabledByWeapon").GetString());
                }
            }
            if (game == "X1" && stage == 4)
            {
                Assert.Equal(!alternative, host.StageObjectEnabled(0x47));
                Assert.True(host.StageObjectEnabled(0x4C));
            }
            if (game == "X3")
            {
                if (stage == 1) Assert.Equal(!alternative, host.StageObjectEnabled(0x0F));
                if (stage is 5 or 6) Assert.Equal(alternative, host.VileStageAccessible());
                if (stage == 9) Assert.Equal(alternative, host.HasStageWeapon("triad_thunder"));
                if (stage == 10)
                {
                    Assert.Equal(alternative, host.StageObjectEnabled(0x5A));
                    Assert.Equal(!alternative, host.StageObjectEnabled(0x45));
                }
                if (stage is 1 or 5 or 9) continue;
            }
            loader.ApplyGeometry(host);
            loader.ApplyForegroundVariants(host);
            var cells = ReadVariantCells(package);
            if (game == "X3" && stage == 10) Assert.Equal(42, cells.Length);
            if (game == "X3" && stage == 6) Assert.Equal(4, cells.Length);
            bool apply = game == "X3" && stage == 6 ? !alternative : alternative;
            foreach (var cell in cells)
            {
                var expected = loader.ResolveMap(host, "ForegroundTilemap", apply ? cell.To : cell.From, false);
                Assert.Same(expected, host.World.ForegroundLayout.GetMapFrom((16 * cell.Col, 16 * cell.Row)));
            }
            Assert.Equal(alternative ? 0 : 6, manager.Context.WeaponEnergy.Count);
            host.World.ForegroundLayout.ResetMapChanges();
        }
    }

    [Theory]
    [InlineData(2, StageVariant.CatfishDefeated, 1, StageVariant.CatfishDefeated)]
    [InlineData(2, StageVariant.Original, 1, StageVariant.Original)]
    [InlineData(2, StageVariant.Automatic, 1, StageVariant.Automatic)]
    [InlineData(5, StageVariant.Original, 0, StageVariant.Original)]
    [InlineData(6, StageVariant.Original, 1, StageVariant.Original)]
    [InlineData(5, StageVariant.VileAccessible, 0, StageVariant.Original)]
    [InlineData(6, StageVariant.VileAccessible, 1, StageVariant.Original)]
    [InlineData(6, StageVariant.Automatic, 1, StageVariant.Automatic)]
    public void VileReturnRouteSurvivesSessionRestore(int stage, StageVariant variant, int checkpoint, StageVariant expected)
    {
        var manager = new XSharp.Engine.Games.LevelTestGameManager(LevelDefinition.FromFile("09.xlevel"));
        manager.Context.VileOrigin = new((ushort)stage, variant);
        var snapshot = manager.CaptureState();
        manager.Context.VileOrigin = null;
        manager.RestoreState(snapshot);
        Assert.NotNull(manager.Context.VileOrigin);
        Assert.Equal(stage, manager.Context.VileOrigin.Stage);
        Assert.Equal(checkpoint, manager.Context.VileOrigin.Checkpoint);
        Assert.Equal(expected, manager.Context.VileOrigin.ReturnVariant);
        Assert.Equal(stage == 2 ? variant : StageVariant.Automatic, manager.Context.VileOrigin.FortressVariant);
    }

    [Theory]
    [InlineData(9, StageVariant.Automatic)]
    [InlineData(5, StageVariant.CatfishDefeated)]
    [InlineData(2, StageVariant.VileAccessible)]
    public void RejectInvalidFortressOrigins(int stage, StageVariant variant)
    {
        var context = new XSharp.Engine.Games.SessionContext { VileOrigin = new((ushort)stage, variant) };
        Assert.Throws<InvalidDataException>(context.Validate);
    }

    [Theory]
    [InlineData(true, 11)]
    [InlineData(false, 14)]
    public void FortressOutcomeSurvivesSessionRestoreAndExplicitRoutesWin(bool destroyed, int stage)
    {
        var path = ImportedResourceLevels().Select(row => (string)row[0])
            .Single(file => file.EndsWith(Path.Combine("X3", "11.xlevel")));
        var host = engine.Object;
        var manager = new XSharp.Engine.Games.LevelTestGameManager(LevelDefinition.FromFile(path));
        typeof(BaseEngine).GetProperty("GameManager")!.SetValue(host, manager);
        var package = LevelPackage.Read(path);
        Assert.Null(host.X3StoryProgress);
        manager.Context.VileDestroyed = destroyed;
        string state = manager.CaptureState();
        manager.Context.VileDestroyed = null;
        manager.RestoreState(state);
        Assert.Equal(destroyed, manager.Context.VileDestroyed);
        Assert.Equal(stage, package.ForStageVariant(StageVariant.Automatic, host.X3StoryProgress).Stage);
        Assert.Equal(14, package.ForStageVariant(StageVariant.VileAlive, host.X3StoryProgress).Stage);
        Assert.Equal(11, package.ForStageVariant(StageVariant.Original, host.X3StoryProgress).Stage);
    }

    [Theory]
    [InlineData(11, (byte)0x20, 1)]
    [InlineData(14, (byte)0x30, 0)]
    [InlineData(14, null, 0)]
    public void DopplerSnapshotUsesSavedEventStreamBeforeSessionRestore(ushort stage, byte? progress, int palette)
    {
        var path = ImportedResourceLevels().Select(row => (string)row[0])
            .Single(file => file.EndsWith(Path.Combine("X3", "11.xlevel")));
        var package = LevelPackage.Read(path);
        var restored = package.ForStageVariant(StageVariant.Automatic, progress, stage);
        Assert.Equal(stage, restored.Stage);
        Assert.Equal(palette, new JsonLevelLoader(restored).ResourcesFor(2).Palette);
        Assert.Equal(11, package.ForStageVariant(StageVariant.Original, progress, stage).Stage);
        Assert.Equal(14, package.ForStageVariant(StageVariant.VileAlive, progress, stage).Stage);
        Assert.Equal(progress == 0x20 ? 14 : 11, package.ForStageVariant(StageVariant.Automatic, progress).Stage);
    }

    [Fact]
    public void AllEightX3MaverickRoomsContainThePairedOfficerEvents()
    {
        var files = ImportedResourceLevels().Select(a => (string)a[0]).ToArray();
        for (int stage = 1; stage <= 8; stage++)
        {
            string path = files.Single(file => file.EndsWith(Path.Combine("X3", $"{stage:00}.xlevel")));
            var entries = LevelPackage.Read(path).Entries["entities/entities.json"].EnumerateArray()
                .Where(e => e.GetProperty("ClassName").GetString() == "original_object")
                .Select(e => e.GetProperty("Properties")).ToArray();
            (int X, int Y) Position(int id)
            {
                var marker = Assert.Single(entries, p => p.GetProperty("id").GetInt32() == id);
                var origin = marker.GetProperty("origin");
                return (int.Parse(origin.GetProperty("x").GetString()!), int.Parse(origin.GetProperty("y").GetString()!));
            }
            var bit = Position(0x46);
            Assert.Equal(bit, Position(0x47));
            Assert.Equal((160, 160), (bit.X % 256, bit.Y % 256));
        }
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0x0D, 0)]
    [InlineData(0, 0x0B)]
    [InlineData(0x0D, 0x0B)]
    public void DopplerIUsesBothPoliceResultsAfterReloadUnlessExplicitlyOverridden(int bit, int bytes)
    {
        string FileFor(int stage) => ImportedResourceLevels().Select(a => (string)a[0])
            .Single(file => file.EndsWith(Path.Combine("X3", $"{stage:00}.xlevel")));
        var host = engine.Object;
        var manager = new LevelTestGameManager(LevelDefinition.FromFile(FileFor(2)));
        typeof(BaseEngine).GetProperty("GameManager")!.SetValue(host, manager);
        SetField("customLevel", new JsonLevelLoader(LevelPackage.Read(FileFor(2))));
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(host, (ushort)2);
        Assert.False(manager.Context.FinishPoliceEncounter(X3Officer.Bit, bit));
        foreach (string id in new[] { "acid_burst", "triad_thunder", "spinning_blade", "gravity_well" })
            manager.Context.WeaponEnergy[id] = 0;
        Assert.False(host.TryEnterPoliceEncounter(X3Officer.Byte));
        Assert.True(host.TryEnterPoliceEncounter(X3Officer.Bit));
        manager.RestoreState(manager.CaptureState());
        Assert.Equal(new X3PoliceEncounter(2), manager.Context.BitEncounter);
        Assert.True(manager.Context.FinishPoliceEncounter(X3Officer.Bit, bit));
        Assert.False(manager.Context.FinishPoliceEncounter(X3Officer.Bit, 0));
        Assert.False(host.TryEnterPoliceEncounter(X3Officer.Bit));
        foreach (string id in new[] { "ray_splasher", "parasitic_bomb", "tornado_fang" })
            manager.Context.WeaponEnergy[id] = 0;
        Assert.True(host.TryEnterPoliceEncounter(X3Officer.Byte));
        Assert.True(manager.Context.FinishPoliceEncounter(X3Officer.Byte, bytes));
        manager.RestoreState(manager.CaptureState());
        Assert.Null(host.X3StoryProgress);

        var path = FileFor(10);
        var package = LevelPackage.Read(path);
        var loader = new JsonLevelLoader(package);
        SetField("customLevel", loader);
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(host, (ushort)10);
        Assert.False(host.TryEnterPoliceEncounter(X3Officer.Byte));
        Assert.Equal(bit != 0, host.BitDestroyed);
        Assert.Equal(bytes != 0, host.ByteDestroyed);
        foreach (var choice in new[] { StageVariant.Automatic, StageVariant.Original, StageVariant.BitAndByteDestroyed })
        {
            typeof(BaseEngine).GetProperty("CurrentLevelDefinition")!.SetValue(host, LevelDefinition.FromFile(path, choice));
            bool upper = choice == StageVariant.BitAndByteDestroyed || choice == StageVariant.Automatic && bit != 0 && bytes != 0;
            Assert.Equal(upper, host.StageObjectEnabled(0x5A));
            Assert.Equal(!upper, host.StageObjectEnabled(0x45));
            loader.ApplyGeometry(host);
            loader.ApplyForegroundVariants(host);
            foreach (var cell in ReadVariantCells(package))
                Assert.Same(loader.ResolveMap(host, "ForegroundTilemap", upper ? cell.To : cell.From, false),
                    host.World.ForegroundLayout.GetMapFrom((cell.Col * 16, cell.Row * 16)));
            host.World.ForegroundLayout.ResetMapChanges();
        }
    }

    [Fact]
    public void DopplerIISelectsEventStreamAndLayoutInMemoryWithoutReplacingTheSource()
    {
        string path = ImportedResourceLevels().Select(row => (string)row[0])
            .Single(file => file.EndsWith(Path.Combine("X3", "11.xlevel")));
        var source = LevelPackage.Read(path);
        Assert.Same(source, source.ForStageVariant(StageVariant.Original, 0));
        Assert.Same(source, source.ForStageVariant(StageVariant.Automatic, 0x10));
        Assert.Equal(14, source.ForStageVariant(StageVariant.Automatic, 0x20).Stage);
        var definition = LevelDefinition.FromFile(path, StageVariant.VileAlive);
        var restored = LevelDefinition.FromFileState(definition.FileStateReference);
        var legacy = LevelDefinition.FromFileState("xsharp-level:" + Path.Combine(Path.GetDirectoryName(path)!, "14.xlevel"));
        var explicitLegacy = LevelDefinition.FromFileState("xsharp-variant:Original:" + Path.GetDirectoryName(path) + "/14.xlevel");
        Assert.Equal(restored.Variant, explicitLegacy.Variant);
        Assert.Equal(restored.FilePath, explicitLegacy.FilePath);
        Assert.Equal(restored.Variant, legacy.Variant);
        Assert.Equal(restored.FilePath, legacy.FilePath);
        var route = source.ForStageVariant(restored.Variant, 0x10);
        Assert.Equal(14, route.Stage);
        Assert.Equal(11, source.Stage);
        Assert.Equal(7, route.AvailableResourceStates.Count());
        foreach (string name in new[] { "tilesets/ForegroundTileset.json", "tilemaps/ForegroundTilemap.json",
            "layouts/layouts.json", "blocks/blocks.json", "scenes/scenes.json" })
            Assert.Equal(source.Entries[name], route.Entries[name]);
        var loader = new JsonLevelLoader(route);
        Assert.Equal(0, loader.ResourcesFor(2).Palette);
        Assert.Equal(1, new JsonLevelLoader(source).ResourcesFor(2).Palette);
        var host = engine.Object;
        loader.ApplyGeometry(host);
        loader.ApplyForegroundVariants(host);
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        var layout = host.World.ForegroundLayout;
        for (int row = 0; row < layout.MapRowCount; row++)
            for (int col = 0; col < layout.MapColCount; col++)
                writer.Write((ushort)(layout.GetMapFrom((col * 16, row * 16))?.ID ?? 0));
        Assert.Equal("17b14c03c08f35215efdad9613c624c9f6f509cf6c7fb659c2243d71bef1b46c",
            Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(bytes.ToArray())));
        route.ValidateForRuntime();
    }

    private static ForegroundVariant.Cell[] ReadVariantCells(LevelPackage package)
    {
        var layout = package.Entries["layouts/layouts.json"][0];
        return new ForegroundVariant(package.Entries["layouts/variants.json"][0],
            layout.GetProperty("width").GetInt32() * 16, layout.GetProperty("height").GetInt32() * 16, 65536)
            .Changes().ToArray();
    }

    // Row, column, old map and new map, independently expanded from the
    // original USA data before the switch to runtime directory selection.
    [Theory]
    [InlineData("X1", 2, 340, "e8c026eec1bfb2180aad218e5570865a794abe3711be8420c75492c78dc03e22")]
    [InlineData("X1", 4, 16, "7beb76736d2cba87fc6fe978b784fda68ff93343b4cd0f94ee53c617fa52c9f4")]
    [InlineData("X1", 6, 32, "8ba9e655a858fd33e1857dfbe806124fc7f0500eb9c8fdd57178bdf26be97505")]
    [InlineData("X3", 2, 154, "f5ef9d277477eb63ee32b905823acf9f141d68619bc9451f7b3783f056e7d9d4")]
    [InlineData("X3", 3, 117, "6a098f7b51f7896f0811a57fd39f5b28609a3e0125454975b1458e8dd132d220")]
    [InlineData("X3", 11, 3846, "0f725461d51c83ace53a7db76e0191c00838dc3958ff74b2b47b230053e9cde6")]
    public void SourceDirectoriesMatchEveryNativeReplacement(string game, int stage, int count, string digest)
    {
        var path = ImportedResourceLevels().Select(row => (string)row[0])
            .Single(file => file.EndsWith(Path.Combine(game, $"{stage:00}.xlevel")));
        var package = LevelPackage.Read(path);
        var source = package.Entries["layouts/variants.json"][0];
        Assert.False(source.TryGetProperty("changes", out _));
        Assert.True(source.TryGetProperty(game == "X1" ? "copies" : "alternate", out _));
        var cells = ReadVariantCells(package);
        Assert.Equal(count, cells.Length);
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        foreach (var cell in cells.OrderBy(c => c.Row).ThenBy(c => c.Col))
        {
            writer.Write(cell.Row);
            writer.Write(cell.Col);
            writer.Write(cell.From);
            writer.Write(cell.To);
        }
        Assert.Equal(digest, Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(data.ToArray())));
    }

    [Theory]
    [InlineData(2, BaseEngine.TriadThunderWeaponId, 0x1FC0, 154, StageVariant.CatfishDefeated)]
    [InlineData(3, BaseEngine.ParasiticBombWeaponId, 0x1FBE, 117, StageVariant.HornetDefeated)]
    public void X3MovieInventorySwitchesBothForegroundDirectoriesAtEveryCheckpoint(
        int stage, string weapon, int address, int count, StageVariant powered)
    {
        string file = ImportedResourceLevels().Select(row => (string)row[0])
            .Single(path => path.EndsWith(Path.Combine("X3", $"{stage:00}.xlevel")));
        var package = LevelPackage.Read(file);
        var cells = ReadVariantCells(package);
        Assert.Equal(count, cells.Length);
        var host = engine.Object;
        var manager = new LevelTestGameManager(LevelDefinition.FromFile(file));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(host, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(host, (ushort)stage);
        host.RegisterSpecialWeapon(new(weapon, weapon, 0x1C00, 256)
            { EnergyUnitsPerPoint = 256, SourceGame = XSharp.Engine.Content.OriginalGame.X3 }, _ => false);
        var ram = new byte[8192];
        var layout = host.World.ForegroundLayout;
        var root = new JsonLevelLoader(package);
        Assert.Equal(3, root.CheckpointCount);
        for (ushort point = 0; point < root.CheckpointCount; point++)
        {
            var loader = new JsonLevelLoader(package.ForResources(root.ResourcesFor(point)), package);
            SetField("customLevel", loader);
            loader.ApplyGeometry(host);
            void Import(byte flags, bool alternate, StageVariant route = StageVariant.Automatic)
            {
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!
                    .SetValue(host, LevelDefinition.FromFile(file, route));
                ram[address] = flags;
                host.RestoreX3WeaponInventory(ram, false);
                Assert.Equal((flags & 0x40) != 0, manager.Context.WeaponEnergy.ContainsKey(weapon));
                foreach (var cell in cells)
                    Assert.Same(loader.ResolveMap(host, "ForegroundTilemap", alternate ? cell.To : cell.From, false),
                        layout.GetMapFrom((cell.Col * 16, cell.Row * 16)));
            }

            Import(0x40, true);
            string saved = layout.CaptureMapChanges();
            Assert.NotEqual("[]", saved);
            Import(0x40, true);
            Assert.Equal(saved, layout.CaptureMapChanges());
            layout.RestoreMapChanges(saved);
            Import(0x80, false);
            Assert.Equal("[]", layout.CaptureMapChanges());
            Import(0, true, powered);
            Import(0x40, false, StageVariant.Original);
            Import(0, false);
        }
    }

    [Fact]
    public void X3MovieInventoryKeepsScriptEditsAndTemporaryGeometryAcrossSaveAndReversal()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["level.json"]["stageId"] = 2;
        var maps = fixture["tilemaps/test.json"]["maps"]!.AsArray();
        for (int id = 1; id <= 2; id++)
        {
            var extra = maps[0]!.DeepClone();
            extra["id"] = id;
            maps.Add(extra);
        }
        fixture["blocks/blocks.json"][0]!["maps"]![1]![1] = 2;
        fixture["layouts/variants.json"] = System.Text.Json.Nodes.JsonNode.Parse("""
            [{"weapon":"triad_thunder","tilemap":"test","changes":[
              {"col":0,"row":0,"from":0,"to":1},{"col":1,"row":0,"from":0,"to":1},
              {"col":2,"row":0,"from":0,"to":1},{"col":3,"row":0,"from":0,"to":1},
              {"col":1,"row":1,"from":0,"to":1}]}]
            """)!;
        using var stream = LevelPackageTests.Archive(fixture);
        var loader = new JsonLevelLoader(LevelPackage.Read(stream));
        var host = engine.Object;
        SetField("customLevel", loader);
        var manager = new LevelTestGameManager(LevelDefinition.FromFile("02.xlevel"));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(host, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(host, (ushort)2);
        host.RegisterSpecialWeapon(new(BaseEngine.TriadThunderWeaponId, "Triad", 28, 1)
            { SourceGame = XSharp.Engine.Content.OriginalGame.X3 }, _ => false);
        loader.ApplyGeometry(host);
        var layout = host.World.ForegroundLayout;
        var original = loader.ResolveMap(host, "test", 0, false);
        var alternate = loader.ResolveMap(host, "test", 1, false);
        var edited = loader.ResolveMap(host, "test", 2, false);
        manager.Context.WeaponEnergy[BaseEngine.TriadThunderWeaponId] = 0;
        loader.ApplyForegroundVariants(host);
        Assert.Same(alternate, layout.GetMapFrom((0, 0)));
        Assert.Same(edited, layout.GetMapFrom((16, 16)));
        layout.SetMapLocal((16, 0), alternate);
        layout.SetMapLocal((32, 0), original);
        layout.SetMapLocal((48, 0), edited);
        layout.SetMapLocal((64, 0), null);
        layout.RestoreMapChanges(layout.CaptureMapChanges());
        var cover = new TerrainCover();
        layout.PlaceGeometry(cover, [((0, 0), edited)]);
        var ram = new byte[8192];
        host.RestoreX3WeaponInventory(ram, false);
        Assert.Same(edited, layout.GetMapFrom((0, 0)));
        Assert.Same(original, layout.GetUnderlyingMap((0, 0)));
        layout.RemoveGeometry(cover);
        Assert.Same(original, layout.GetMapFrom((0, 0)));
        Assert.Same(alternate, layout.GetMapFrom((16, 0)));
        ram[0x1FC0] = 0x40;
        host.RestoreX3WeaponInventory(ram, false);
        Assert.Same(alternate, layout.GetMapFrom((0, 0)));
        Assert.Same(original, layout.GetMapFrom((32, 0)));
        Assert.Same(edited, layout.GetMapFrom((48, 0)));
        Assert.Null(layout.GetMapFrom((64, 0)));

        // An unmarked legacy edit, a different ID and a cell with a mismatched
        // authored source must all survive even if a saved marker is forged.
        layout.RestoreMapChanges($$"""
            [{"Row":0,"Col":0,"Map":{{alternate.ID}}},
             {"Row":0,"Col":1,"Map":{{edited.ID}},"WeaponVariant":true},
             {"Row":1,"Col":1,"Map":{{alternate.ID}},"WeaponVariant":true},
             {"Row":0,"Col":4,"Map":{{alternate.ID}},"WeaponVariant":true}]
            """);
        string before = layout.CaptureMapChanges();
        ram[0x1FC0] = 0;
        host.RestoreX3WeaponInventory(ram, false);
        Assert.Equal(before, layout.CaptureMapChanges());
    }

    private sealed class TerrainCover : XSharp.Engine.Entities.Entity
    {
        protected override XSharp.Math.Fixed.Geometry.Box GetHitbox() => default;
    }

    [Theory]
    [InlineData(2, "triad_thunder", "4138c5e21479bae66482f657f8b0b3fca60bf6019391ddd781569f53bf59eae5")]
    [InlineData(3, "parasitic_bomb", "466d31fae53567f00427ad66755807ce863d3ee47ecc5c19070708bd207137ba")]
    public void ForegroundVariantMatchesOriginalDirectoryWithEmptyWeapon(int stage, string weapon, string expected)
    {
        string file = ImportedResourceLevels().Select(a => (string)a[0])
            .Single(path => path.EndsWith(Path.Combine("X3", $"{stage:00}.xlevel")));
        using var stream = File.OpenRead(file);
        var package = LevelPackage.Read(stream);
        var loader = new JsonLevelLoader(package);
        var host = engine.Object;
        var manager = new XSharp.Engine.Games.LevelTestGameManager(new XSharp.Engine.Levels.LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty("GameManager")!.SetValue(host, manager);
        loader.ApplyGeometry(host);
        var layout = host.World.ForegroundLayout;
        string Digest()
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            for (int row = 0; row < layout.MapRowCount; row++)
                for (int col = 0; col < layout.MapColCount; col++)
                    writer.Write((ushort)(layout.GetMapFrom((col * 16, row * 16))?.ID ?? 0));
            return Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(bytes.ToArray()));
        }

        string initial = Digest();
        loader.ApplyForegroundVariants(host);
        Assert.Equal(initial, Digest());
        Assert.NotEqual(expected, initial);
        manager.Context.WeaponEnergy[weapon] = 0;
        loader.ApplyForegroundVariants(host);
        Assert.Equal(expected, Digest());
        string saved = layout.CaptureMapChanges();
        Assert.NotEqual("[]", saved);

        // A temporary solid may hide the original cell or impersonate it on top of a script edit.
        var cell = ReadVariantCells(package)[0];
        var point = new XSharp.Math.Fixed.Geometry.Vector(cell.Col * 16, cell.Row * 16);
        var replacement = layout.GetMapFrom(point);
        layout.ResetMapChanges();
        var original = layout.GetMapFrom(point);
        var edited = Enumerable.Range(1, 4).Select(layout.GetMapByID).First(m => m != original && m != replacement);
        var lower = new TerrainCover();
        var upper = new TerrainCover();
        layout.PlaceGeometry(lower, [(point, replacement)]);
        layout.PlaceGeometry(upper, [(point, edited)]);
        loader.ApplyForegroundVariants(host);
        Assert.Same(edited, layout.GetMapFrom(point));
        layout.RemoveGeometry(lower);
        Assert.Same(edited, layout.GetMapFrom(point));
        layout.RemoveGeometry(upper);
        Assert.Same(replacement, layout.GetMapFrom(point));
        Assert.Equal(saved, layout.CaptureMapChanges());

        layout.SetMapLocal(point, edited);
        layout.PlaceGeometry(lower, [(point, original)]);
        loader.ApplyForegroundVariants(host);
        layout.RemoveGeometry(lower);
        Assert.Same(edited, layout.GetMapFrom(point));

        Assert.Equal(3, loader.CheckpointCount);
        for (ushort checkpoint = 0; checkpoint < loader.CheckpointCount; checkpoint++)
        {
            var state = loader.ResourcesFor(checkpoint);
            var restarted = new JsonLevelLoader(package.ForResources(state), package);
            restarted.ApplyGeometry(host);
            Assert.Equal(initial, Digest());
            restarted.ApplyForegroundVariants(host);
            Assert.Equal(expected, Digest());
            Assert.Equal(saved, layout.CaptureMapChanges());

            // A save from before acquisition must also undo changes from the current inventory.
            layout.RestoreMapChanges("[]");
            Assert.Equal(initial, Digest());
            layout.RestoreMapChanges(saved);
            Assert.Equal(expected, Digest());
        }
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(16, 0, 0)]
    [InlineData(0, 16, 0)]
    [InlineData(0, 0, 1)]
    public void InvalidVariantIsRejectedEvenWithoutTheWeapon(int col, int row, int to)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["layouts/variants.json"] = System.Text.Json.JsonSerializer.SerializeToNode(new[]
        {
            new { weapon = "test", tilemap = "test", changes = new[] { new { col, row, from = 0, to } } }
        })!;
        using var stream = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => new JsonLevelLoader(LevelPackage.Read(stream)));
    }

    [Fact]
    public void SourceDirectoriesValidateDimensionsSceneReferencesCopiesAndReplacementMaps()
    {
        var maps = new int[256];
        var source = new { width = 1, height = 1, grid = new[] { 0 }, scenes = new Dictionary<int, int[]> { [0] = maps } };
        void Reject(object data) => Assert.Throws<InvalidDataException>(() =>
            new ForegroundVariant(System.Text.Json.JsonSerializer.SerializeToElement(data), 16, 16, 1));
        Reject(new { original = source, alternate = source, changes = Array.Empty<int>() });
        Reject(new { original = source, copies = new[] { new { source = 1, target = 0, count = 1 } } });
        Reject(new { original = source, alternate = new { width = 2, height = 1, source.grid, source.scenes } });
        Reject(new { original = source, alternate = new { source.width, source.height, grid = new[] { 1 }, source.scenes } });
        var other = new int[256];
        other[2] = 1;
        Reject(new { original = source, alternate = new { source.width, source.height, source.grid,
            scenes = new Dictionary<int, int[]> { [0] = other } } });
    }

    public static IEnumerable<object[]> ImportedResourceLevels()
    {
        static string DirectoryOfTest([System.Runtime.CompilerServices.CallerFilePath] string source = "") =>
            Path.GetDirectoryName(source)!;
        string root = Path.Combine(DirectoryOfTest(), "..", "XSharp.LevelSandbox", "Assets", "Levels");
        foreach (string file in Directory.GetFiles(root, "*.xlevel", SearchOption.AllDirectories))
            yield return new object[] { file };
    }

    [Theory]
    [MemberData(nameof(ImportedResourceLevels))]
    public void ResourceSwitchReturnsToInitialPixelsWithoutAllocatingOnImportedLevels(string file)
    {
        using var stream = File.OpenRead(file);
        var package = LevelPackage.Read(stream);
        var host = engine.Object;
        var state = package.AvailableResourceStates.Last();
        typeof(BaseEngine).GetProperty("CurrentResourceState")!.SetValue(host, state);
        var loader = new JsonLevelLoader(package.ForResources(state), package);
        loader.ApplyGraphics(host);
        var front = (MemoryTexture) host.ForegroundTilemap;
        var back = (MemoryTexture) host.BackgroundTilemap;
        var frontPixels = front.Bytes.ToArray();
        var backPixels = back.Bytes.ToArray();
        var palette = host.ForegroundPalette;
        int count = textures.Count;
        foreach (var next in package.AvailableResourceStates)
            loader.SelectGraphics(host, next);
        Assert.Equal(count, textures.Count);
        Assert.Same(front, host.ForegroundTilemap);
        Assert.Same(back, host.BackgroundTilemap);
        Assert.Same(palette, host.ForegroundPalette);
        Assert.True(frontPixels.AsSpan().SequenceEqual(front.Bytes));
        Assert.True(backPixels.AsSpan().SequenceEqual(back.Bytes));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void ResourceSwitchPreservesMapSlotWhenPaletteChangesTransparency(int initial)
    {
        using var stream = LevelResourcePackageTests.Package(transparentVariant: true);
        var package = LevelPackage.Read(stream);
        var host = engine.Object;
        var state = new LevelResourceState(initial, 0, 0);
        typeof(BaseEngine).GetProperty("CurrentResourceState")!.SetValue(host, state);
        var loader = new JsonLevelLoader(package.ForResources(state), package);
        loader.Apply(host);
        var map = loader.ResolveMap(host, "test", 0, false);
        Assert.Equal(1, map.ID);
        var texture = (MemoryTexture) host.ForegroundTilemap;
        foreach (int selector in new[] { 1, 0, 2, 3 })
        {
            loader.SelectGraphics(host, new(selector, 0, 0));
            Assert.Same(map, loader.ResolveMap(host, "test", 0, false));
            Assert.Equal(0, texture.Bytes[0]);
            Assert.Equal(selector is 1 or 2 ? 31 : 16, texture.Bytes[16]);
        }
    }

    [Fact]
    public void ResourceSwitchUsesPreparedPixelsAndPalettesAndRetainsTextureAcrossAliasesAndReentry()
    {
        using var stream = LevelResourcePackageTests.Package();
        var package = LevelPackage.Read(stream);
        var loader = new JsonLevelLoader(package);
        var host = engine.Object;
        SetField("customLevel", loader);
        typeof(BaseEngine).GetProperty("CurrentLevelPackage")!.SetValue(host, package);
        loader.Apply(host);
        var original = (MemoryTexture) host.ForegroundTilemap;
        var pixel = original.Bytes[16];
        var palette = host.ForegroundPalette;
        var color = palette.GetColor(0);
        palette.SetColors(0, [Color.Blue]);
        int allocated = textures.Count;
        host.ObjectTile = 1;
        Assert.NotEqual(pixel, ((MemoryTexture) host.ForegroundTilemap).Bytes[16]);
        Assert.NotEqual(color, host.ForegroundPalette.GetColor(0));
        Assert.Same(original, host.ForegroundTilemap);
        var alternate = host.ForegroundPalette;
        alternate.SetColors(0, [Color.Yellow]);
        host.ObjectTile = 2;
        Assert.Equal(Color.Yellow, host.ForegroundPalette.GetColor(0));
        Assert.Equal(2, host.ObjectTile);
        Assert.Same(alternate, host.ForegroundPalette);
        host.ObjectTile = 3;
        Assert.Equal(pixel, original.Bytes[16]);
        Assert.Same(palette, host.ForegroundPalette);
        Assert.Equal(color, palette.GetColor(0));
        host.ObjectTile = 0;
        Assert.Same(original, host.ForegroundTilemap);
        Assert.Equal(allocated, textures.Count);
    }

    [Fact]
    public void NormalReaderBuildsWorldAndWritesUsingRowPitch()
    {
        using var stream = LevelPackageTests.Archive(LevelPackageTests.Fixture(true, true));
        new LevelReader().Load(stream);
        var world = engine.Object.World;
        Assert.Equal(1, world.ForegroundLayout.SceneRowCount);
        var map = world.ForegroundLayout[0, 0][0, 0][0, 0];
        Assert.Equal(1, map.ID);
        Assert.Equal(1, (int) map.CollisionData);
        Assert.True(map[0, 0].Flipped);
        Assert.True(map[0, 0].Mirrored);
        Assert.True(map[0, 0].UpLayer);
        Assert.Equal(32, engine.Object.ForegroundPalette.Count);
        Assert.Equal(Color.FromRgba(0xFF0000FF), engine.Object.ForegroundPalette.GetColor(0));
        var atlas = (MemoryTexture) engine.Object.ForegroundTilemap;
        Assert.Equal(16 + (7 + 7 * 2) % 16, atlas.Bytes[16]);
        Assert.Equal(16 + (6 + 7 * 2) % 16, atlas.Bytes[atlas.Pitch + 16]);
        Assert.Equal(0, atlas.Bytes[512]); // Row padding must remain untouched.
    }

    [Fact]
    public void InvalidReferencesDoNotMutateWorldOrAllocateTextures()
    {
        var original = engine.Object.World;
        var fixture = LevelPackageTests.Fixture();
        fixture["blocks/blocks.json"][0]!["maps"]![0]![0] = 999;
        using var stream = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => new LevelReader().Load(stream));
        Assert.Same(original, engine.Object.World);
        Assert.Null(original.ForegroundLayout[0, 0]);
        Assert.Empty(textures);
    }

    [Fact]
    public void UnknownEntitiesAreRejectedBeforeWorldMutation()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse("""{"ClassName":"unknown","Properties":{}}"""));
        using var stream = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => new LevelReader().Load(stream));
        Assert.Empty(textures);
    }

    [Fact]
    public void MissingCheckpointIsRejectedBeforeWorldMutation()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse("""{"ClassName":"trigger_checkpoint","Properties":{"id":1,"origin":{"x":10,"y":20}}}"""));
        using var stream = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => new LevelReader().Load(stream));
        Assert.Empty(textures);
    }

    [Fact]
    public void RepeatedLoadReusesPaletteAndReplacesLayout()
    {
        var reader = new LevelReader();
        using (var first = LevelPackageTests.Archive(LevelPackageTests.Fixture()))
            reader.Load(first);
        var palette = engine.Object.ForegroundPalette;
        var original = palette.GetColor(0);
        palette.SetColors(0, [Color.Blue]);
        palette.SetColors(255, [Color.Yellow]);
        using (var second = LevelPackageTests.Archive(LevelPackageTests.Fixture()))
            reader.Load(second);
        Assert.Same(palette, engine.Object.ForegroundPalette);
        Assert.Equal(original, palette.GetColor(0));
        Assert.Equal(default, palette.GetColor(255));
        Assert.Equal(32, palette.Count);
        Assert.Equal(1, engine.Object.World.ForegroundLayout[0, 0][0, 0][0, 0].ID);
    }

    public void Dispose()
    {
        foreach (var texture in textures)
            texture.Dispose();
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }

    internal sealed class MemoryTexture : ITexture
    {
        private GCHandle pin;
        public int Width
        {
            get;
        }
        public int Height
        {
            get;
        }
        public Format Format
        {
            get;
        }
        public int Pitch
        {
            get;
        }
        public byte[] Bytes
        {
            get;
        }
        public IRenderTarget RenderTarget => throw new NotSupportedException();

        public MemoryTexture(int width, int height, Format format)
        {
            Width = width;
            Height = height;
            Format = format;
            Pitch = width * (format == Format.L8 ? 1 : 4) + 16;
            Bytes = new byte[Pitch * height];
            pin = GCHandle.Alloc(Bytes, GCHandleType.Pinned);
        }

        internal int LockCount { get; private set; }

        public DataRectangle LockRectangle(bool discard = false)
        {
            LockCount++;
            return new(pin.AddrOfPinnedObject(), Pitch);
        }

        public void UnlockRectangle()
        {
        }
        public void Dispose()
        {
            if (pin.IsAllocated)
                pin.Free();
        }
    }

    private sealed class MemoryPalette(ITexture texture, int index, string paletteName, int count) : Palette
    {
        public override int LookupColor(Color color, int start, int count)
        {
            throw new NotSupportedException();
        }

        public override Color GetColor(int index)
        {
            var data = texture.LockRectangle();
            return Color.FromBgra(Marshal.ReadInt32(data.DataPointer + index * 4));
        }
        public override void SetColor(ITexture palette, int index, Color color)
        {
            var data = palette.LockRectangle();
            try { Marshal.WriteInt32(data.DataPointer + index * 4, color.ToBgra()); }
            finally { palette.UnlockRectangle(); }
        }

        protected override void SerializeContent(ISerializer serializer)
        {
            throw new NotSupportedException();
        }

        public MemoryPalette Initialize()
        {
            Texture = texture;
            Index = index;
            name = paletteName;
            Count = count;
            return this;
        }
    }
}
