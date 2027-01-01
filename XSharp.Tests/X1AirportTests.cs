using System.Text.Json;
using System.Text.Json.Nodes;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public sealed class X1AirportArtTests
{
    [Theory]
    [InlineData(0x1B, 0x19, 0x34, 9)]
    [InlineData(0x29, 0x26, 0x80, 10)]
    [InlineData(0x5B, 0x5A, 0x118, 8)]
    [InlineData(0x5C, 0x5B, 0x11A, 19)]
    [InlineData(0x7E, 0x75, 0x152, 13)]
    public void PosesMatchTheStageDirectoryAndIndependentCompositor(int group, int graphics, int palette, int count)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream($"Objects/X1/Airport.{group:X2}.bin");
        Assert.NotNull(stream);
        X1OceanArtTests.CompareArt(stream, 5, group, graphics, palette, count, maxHeight: group == 0x7E ? 96 : 64);
    }
}

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<LevelPackage> airport = new(() => LevelPackage.Read(Path.Combine(
        NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels", "X1", "05.xlevel")));

    private void PrepareAirport(bool slots)
    {
        var package = airport.Value;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.UseOriginalObjectSlots = slots;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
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
        engine.Content.RegisterModule(new X1ObjectsModule());
        engine.Content.RegisterModule(new X1BossesModule());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        InstallAirportCheckpoints(loader);
        engine.RegisterAssetAssembly(GetType().Assembly);
        engine.PrecacheX1Airport();
        foreach (var type in new[] { typeof(PathPlatformPoint), typeof(PathPlatform), typeof(X1FallingPlatform),
            typeof(X1AirportGate), typeof(X1AirportGlass), typeof(X1AirportShatter), typeof(GunVolt), typeof(EagleBoarding), typeof(Eagle),
            typeof(BossHealthHUD), typeof(X1LemonImpact) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        void Sheet(string name, int count, params string[] names)
        {
            var sheet = new MemorySheet();
            foreach (var sequence in names)
            {
                var poses = sheet.AddFrameSquence(sequence);
                for (int i = 0; i < count; i++)
                    poses.AddFrame(new Box(16 * i, 0, 16, 16), Box.EMPTY_BOX);
            }
            var sheets = Get<List<SpriteSheet>>("spriteSheets");
            Get<Dictionary<string, int>>("spriteSheetsByName")[name] = sheets.Count;
            sheets.Add(sheet);
        }
        Sheet(X1AirportPrograms.CircuitSheet, 8, "Original");
        Sheet(X1AirportPrograms.LiftSheet, 19, "Original");
        Sheet(X1AirportPrograms.GlassSheet, 13, "Original");
        Sheet(X1AirportPrograms.GateSheet, 9, "Original");
        Sheet(X1AirportPrograms.BoardingSheet, 10, "Original");
        Sheet("GunVolt", 60, "Idle", "PreShooting", "Shooting", "BetweenShootingMissiles", "PostShooting");
        Sheet("X1.StormEagle", 100, "Body", "Dive");
        Get<Dictionary<string, int>>("precachedPalettesByName")["GunVoltPalette"] = 0;
        Get<Dictionary<string, int>>("precachedPalettesByName")["X1.StormEagle"] = 0;
        var player = Target();
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(player, false);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithSolidSprites))!.SetValue(player, false);
    }

    private void ApplyAirportRecords(IEnumerable<JsonElement> events, IEnumerable<JsonElement> placements, bool native = true)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 5;
        fixture["level.json"]["nativeControllers"] = native;
        fixture["events/native.json"] = new JsonArray(events.Select(e => JsonNode.Parse(e.GetRawText())).ToArray());
        fixture["entities/entities.json"] = new JsonArray(placements.Select(e => JsonNode.Parse(e.GetRawText())).ToArray());
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
    }

    private static Vector AirportPosition(JsonElement record) =>
        new(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());

    private Entity AdmitAirport(int index, bool slots)
    {
        PrepareAirport(slots);
        var package = airport.Value;
        var record = package.Entries["events/native.json"][index];
        var position = AirportPosition(record);
        var placements = package.Entries["entities/entities.json"].EnumerateArray().Where(e =>
            e.GetProperty("ClassName").GetString() == "original_object" &&
            JsonLevelLoader.Position(e.GetProperty("Properties").GetProperty("origin")) == position);
        ApplyAirportRecords([record], placements);
        var actor = Assert.Single(engine.Entities.Where(e => e.SpawnOnCameraColumn && e.ProximitySpawnOrigin == position));
        engine.Player.Origin = position - (96, 32);
        int left = (position.X.Floor() & ~31) - 256;
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(left + 127, position.Y, false);
        scanner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(left + 128, position.Y, false);
        scanner.OnCameraUpdated();
        Assert.True(actor.Spawning);
        Assert.Equal(slots ? record.GetProperty("type").GetInt32() == 0 ? 0x1628 : 0xE68 : 0, actor.CameraEventSlotAddress);
        engine.CompleteGameplaySpawns();
        return actor;
    }

    [Theory]
    [InlineData(39, "X1AirportGlass")]
    [InlineData(44, "X1AirportGlass")]
    [InlineData(46, "X1AirportGlass")]
    [InlineData(94, "X1FallingPlatform")]
    [InlineData(95, "X1FallingPlatform")]
    [InlineData(96, "X1FallingPlatform")]
    [InlineData(97, "EagleBoarding")]
    [InlineData(99, "X1AirportGate")]
    public void X1AirportAdmitsItsOriginalPlacements(int index, string controller)
    {
        Assert.Equal(controller, AdmitAirport(index, true).GetType().Name);
    }

    [Theory]
    [InlineData(false, 0, 0x10, 0)]
    [InlineData(false, 0, 0x16, 0x16)]
    [InlineData(true, 0, 0x10, 1)]
    [InlineData(true, 0, 0x16, 0)]
    [InlineData(true, 1, 0x10, 0)]
    [InlineData(true, 2, 0x16, 0x16)]
    public void X1AirportOtherFamiliesAndDisabledControllersStayInert(bool native, int type, int id, int subtype)
    {
        PrepareAirport(false);
        ApplyAirportRecords([JsonSerializer.SerializeToElement(new { type, id, subtype, x = 120, y = 240 })], [], native);
        Assert.Empty(engine.Entities.OfType<X1FallingPlatform>());
        Assert.Empty(engine.Entities.OfType<X1AirportGate>());
    }

    [Fact]
    public void X1AirportCircuitsUseTheirOwnPlatformSheet()
    {
        PrepareAirport(false);
        var placements = airport.Value.Entries["entities/entities.json"].EnumerateArray().Where(e =>
            e.GetProperty("ClassName").GetString() == "point_path_platform");
        ApplyAirportRecords([], placements);
        engine.CompleteGameplaySpawns();
        foreach (var point in engine.Entities.OfType<PathPlatformPoint>().ToArray())
            point.StartPath();
        engine.CompleteGameplaySpawns();
        var platforms = engine.Entities.OfType<PathPlatform>().ToArray();
        Assert.Equal(22, platforms.Length);
        var circuits = platforms.Where(p => p.Parent.TargetName == "airport_circuit").ToArray();
        var lifts = platforms.Where(p => p.Parent.TargetName == "airport_lifts").ToArray();
        Assert.Equal(10, circuits.Length);
        Assert.Equal(12, lifts.Length);
        Assert.NotEqual(circuits[0].SpriteSheetName, lifts[0].SpriteSheetName);
        Assert.All(circuits, p => Assert.Equal(X1AirportPrograms.CircuitSheet, p.SpriteSheetName));
        Assert.All(lifts, p => Assert.Equal(X1AirportPrograms.LiftSheet, p.SpriteSheetName));
    }
}
