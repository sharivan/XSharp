using Moq;
using Moq.Protected;
using System.Reflection;
using System.Runtime.InteropServices;
using XSharp.Engine;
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
            var cells = package.Entries["layouts/variants.json"][0].GetProperty("changes");
            if (game == "X3" && stage == 10) Assert.Equal(42, cells.GetArrayLength());
            if (game == "X3" && stage == 6) Assert.Equal(4, cells.GetArrayLength());
            bool apply = game == "X3" && stage == 6 ? !alternative : alternative;
            foreach (var cell in cells.EnumerateArray())
            {
                var expected = loader.ResolveMap(host, "ForegroundTilemap", cell.GetProperty(apply ? "to" : "from").GetInt32(), false);
                Assert.Same(expected, host.World.ForegroundLayout.GetMapFrom(
                    (16 * cell.GetProperty("col").GetInt32(), 16 * cell.GetProperty("row").GetInt32())));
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
        var cell = package.Entries["layouts/variants.json"][0].GetProperty("changes")[0];
        var point = new XSharp.Math.Fixed.Geometry.Vector(cell.GetProperty("col").GetInt32() * 16,
            cell.GetProperty("row").GetInt32() * 16);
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

        public DataRectangle LockRectangle(bool discard = false)
        {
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
