using System.Text.Json.Nodes;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X1;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public sealed class X1CaveArtTests
{
    [Fact]
    public void PosesMatchTheStageDirectoryAndIndependentCompositor()
    {
        using var stream = typeof(X1CaveRock).Assembly.GetManifestResourceStream("X1Cave.4E.bin");
        Assert.NotNull(stream);
        X1OceanArtTests.CompareArt(stream, 2, 0x4E, 0x4D, 0xEE, 14);
    }
}

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<LevelPackage> cave = new(() => LevelPackage.Read(Path.Combine(
        NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels", "X1", "02.xlevel")));

    private (X1CaveGenerator Generator, X1CaveScanner Scanner) AdmitCave(int index, bool nativeSlots, bool both = false)
    {
        var package = cave.Value;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.UseOriginalObjectSlots = nativeSlots;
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
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X1CaveGenerator), typeof(X1CaveScanner), typeof(X1CaveRock),
            typeof(X1CaveFragment), typeof(X1CaveRoom), typeof(X1LemonImpact) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = new MemorySheet();
        var poses = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 14; i++)
            poses.AddFrame(new Box(16 * i, 0, 16, 16), Box.EMPTY_BOX);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[X1CaveRock.Sheet] = sheets.Count;
        sheets.Add(sheet);
        engine.RNG.UpdateSeed(0x1234);
        var record = package.Entries["events/native.json"][index];
        var spawner = package.Entries["events/native.json"][index + 1];
        var origin = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
        var placement = Assert.Single(package.Entries["entities/entities.json"].EnumerateArray().Where(e =>
            e.GetProperty("ClassName").GetString() == "original_object" &&
            JsonLevelLoader.Position(e.GetProperty("Properties").GetProperty("origin")) == origin));
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 2;
        fixture["level.json"]["nativeControllers"] = true;
        fixture["events/native.json"] = new JsonArray(JsonNode.Parse(record.GetRawText()), JsonNode.Parse(spawner.GetRawText()),
            JsonNode.Parse(package.Entries["events/native.json"][23].GetRawText()));
        fixture["entities/entities.json"] = new JsonArray(JsonNode.Parse(placement.GetRawText()));
        if (both)
        {
            var other = package.Entries["events/native.json"][31];
            var otherPosition = new Vector(other.GetProperty("x").GetInt32(), other.GetProperty("y").GetInt32());
            var second = Assert.Single(package.Entries["entities/entities.json"].EnumerateArray().Where(e =>
                e.GetProperty("ClassName").GetString() == "original_object" &&
                JsonLevelLoader.Position(e.GetProperty("Properties").GetProperty("origin")) == otherPosition));
            fixture["events/native.json"].AsArray().Add(JsonNode.Parse(other.GetRawText()));
            fixture["events/native.json"].AsArray().Add(JsonNode.Parse(package.Entries["events/native.json"][32].GetRawText()));
            fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse(second.GetRawText()));
        }
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        var markers = engine.Entities.Where(e => e.SpawnOnCameraColumn && e.ProximitySpawnOrigin.X == origin.X).ToArray();
        var scanner = Assert.Single(markers.Where(e => e.ProximitySpawnOrigin == origin));
        var generator = Assert.Single(markers.Where(e => e.ProximitySpawnOrigin == origin + (0, 8)));
        var player = Target();
        player.Origin = origin - (128, -22);
        player.NoClip = true;
        var cameraEvents = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.LeftTop = (origin.X - 257, 512);
        cameraEvents.OnCameraUpdated();
        Assert.False(generator.Spawning || scanner.Spawning);
        engine.Camera.Left += 1;
        cameraEvents.OnCameraUpdated();
        Assert.True(generator.Spawning && scanner.Spawning);
        Assert.Equal(nativeSlots ? 0x1628 : 0, generator.CameraEventSlotAddress);
        Assert.Equal(nativeSlots ? 0xE68 : 0, scanner.CameraEventSlotAddress);
        engine.CompleteGameplaySpawns();
        return (Assert.IsType<X1CaveGenerator>(generator), Assert.IsType<X1CaveScanner>(scanner));
    }

    [Theory]
    [InlineData(19, false)]
    [InlineData(19, true)]
    [InlineData(31, false)]
    [InlineData(31, true)]
    public void X1CaveEachMouthStartsAProducerAndAWeaponScanner(int index, bool slots)
    {
        var (generator, scanner) = AdmitCave(index, slots);
        for (int visit = 1; visit <= 30; visit++)
        {
            CaveVisit(generator, scanner, visit, index == 19 ? 1536 : 2848);
            if (visit == 1)
            {
                Assert.Equal((0x60, 29), (generator.Selected, generator.Remaining));
                Assert.Equal(0x366A, engine.RNG.Value);
            }
            if (visit < 30) Assert.Empty(engine.Entities.OfType<X1CaveRock>());
        }
        var rock = Assert.Single(engine.Entities.OfType<X1CaveRock>());
        Assert.Equal((0, 30), (generator.Selected, generator.Remaining));
        Assert.Equal(index == 19 ? new Vector(1672, 616) : new Vector(2984, 552), rock.PixelOrigin);
        Assert.Equal(2, rock.Phase);
        if (slots)
        {
            var slots3 = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15).Pool;
            Assert.True(slots3.TryGetOwnedSlot(rock.Index, out var allocation));
            Assert.Equal(0xEA8, allocation.Address);
        }
    }

    private void CaveVisit(X1CaveGenerator generator, X1CaveScanner scanner, int visit, int left, int distance = 256)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)visit);
        if (visit > 1)
        {
            engine.Camera.LeftTop = (left, 512);
            engine.Player.Origin = (left + distance, 630);
        }
        TickRecoveryActor(generator);
        TickRecoveryActor(scanner);
        foreach (var rock in engine.Entities.OfType<X1CaveRock>().Where(r => r.Alive && !r.MarkedToRemove))
            TickRecoveryActor(rock);
        engine.CompleteGameplaySpawns();
    }

    [Fact]
    public void X1CaveNearCandidateCanBeRejectedBeforeTheCeilingSearch()
    {
        var (generator, scanner) = AdmitCave(31, true);
        for (int visit = 1; visit <= 30; visit++) CaveVisit(generator, scanner, visit, 2848, 128);
        var rock = Assert.Single(engine.Entities.OfType<X1CaveRock>());
        Assert.True(rock.MarkedToRemove);
        Assert.Equal(new Vector(2984, 616), rock.PixelOrigin);
        Assert.Equal((0, 30), (generator.Selected, generator.Remaining));
    }

    private void AssertCaveMap(int x, int id) => Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", id),
        engine.World.ForegroundLayout.GetMapFrom(new Vector(x, 728) + Consts.WORLD_OFFSET));

    [Theory]
    [InlineData(1663, 2, 1663, 8)]
    [InlineData(1664, 1, 1664, 4)]
    [InlineData(1665, 2, 1662, 8)]
    [InlineData(1663, 2, 1663, 3)]
    [InlineData(1663, 2, 1663, 0)]
    public void X1CaveRocksBounceSettleAndBreakAtTheOnePixelBoundary(int shotX, int edits, int lastX, int free)
    {
        var (generator, scanner) = AdmitCave(19, true);
        AssertCaveMap(1656, 0x286);
        AssertCaveMap(1672, 0x287);
        X1CaveRock first = null!;
        for (int visit = 1; visit <= 112; visit++)
        {
            CaveVisit(generator, scanner, visit, 1536);
            switch (visit)
            {
                case 30: first = Assert.Single(engine.Entities.OfType<X1CaveRock>()); break;
                case 45: Assert.Equal((2, 616), (first.Phase, first.Origin.Y.Floor())); break;
                case 46: Assert.Equal((4, 616, 2), (first.Phase, first.Origin.Y.Floor(), first.Velocity.Y.Floor())); break;
                case 60:
                    Assert.Equal(0xF0, generator.Selected);
                    Assert.Equal((670, 1408), (first.Origin.Y.Floor(), first.Velocity.Y.RawValue >> 8)); break;
                case 69: Assert.Equal((728, -496, 1), (first.Origin.Y.Floor(), first.Velocity.Y.RawValue >> 8, first.Bounces)); break;
                case 81: AssertCaveMap(1672, 0x287); break;
                case 82:
                    Assert.True(first.MarkedToRemove);
                    AssertCaveMap(1672, 0x227);
                    AssertCaveMap(1656, 0x286); break;
                case 111: AssertCaveMap(1656, 0x286); break;
                case 112: AssertCaveMap(1656, 0x227); break;
            }
        }
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31 - free; i++) Assert.True(effects.TryAllocate(500 + i, out _));
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var pellet = (BusterLemon)engine.ShootLemon(engine.Player, engine.Player.Origin, false, 42).Target;
        engine.spawnedEntities.Remove(pellet);
        FinishSpawn(pellet);
        pellet.CheckTouchingEntities = pellet.KillOnOffscreen = false;
        pellet.Origin = (shotX, 728);
        TickRecoveryActor(scanner);
        Assert.Equal(edits, scanner.Edits);
        Assert.Equal(new Vector(lastX, 728), scanner.LastContact);
        Assert.Equal(scanner.LastContact, pellet.PendingX1Impact);
        AssertCaveMap(1672, 0x226);
        AssertCaveMap(1656, edits == 2 ? 0x226 : 0x227);
        engine.CompleteGameplaySpawns();
        var pieces = engine.Entities.OfType<X1CaveFragment>().ToArray();
        Assert.Equal(free, pieces.Length);
        Assert.All(pieces, p =>
        {
            Assert.False(p.Visible);
            Assert.Equal(0x4E, p.Control.Sheet);
            Assert.Equal(p.Variant + 6, p.Control.Image);
            Assert.Equal(32 * (p.NativeSlot & 1), p.Control.Parity);
        });
    }

    [Theory]
    [InlineData(1087, 512, false, false)]
    [InlineData(1088, 512, true, true)]
    [InlineData(3231, 512, true, true)]
    [InlineData(3232, 512, false, false)]
    [InlineData(1536, 319, false, true)]
    [InlineData(1536, 320, true, true)]
    public void X1CaveOnlyProductionUsesTheVerticalCameraGate(int left, int top, bool produce, bool scan)
    {
        var (generator, scanner) = AdmitCave(19, true);
        CaveVisit(generator, scanner, 1, left);
        engine.Camera.LeftTop = (left, top);
        TickRecoveryActor(generator);
        TickRecoveryActor(scanner);
        Assert.Equal(produce, !generator.MarkedToRemove);
        Assert.Equal(scan, !scanner.MarkedToRemove);
    }

    [Fact]
    public void X1CaveBothEntrancesShareOneProducerAndOneScanner()
    {
        var (generator, scanner) = AdmitCave(19, true, both: true);
        CaveVisit(generator, scanner, 1, 1216);
        var camera = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.Left = 2847;
        camera.OnCameraUpdated();
        engine.Camera.Left = 2848;
        camera.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        var otherGenerator = Assert.Single(engine.Entities.OfType<X1CaveGenerator>().Where(g => g != generator));
        var otherScanner = Assert.Single(engine.Entities.OfType<X1CaveScanner>().Where(g => g != scanner));
        Assert.True(otherGenerator.Alive && otherScanner.Alive);
        TickRecoveryActor(otherGenerator);
        TickRecoveryActor(otherScanner);
        Assert.True(otherGenerator.MarkedToRemove && otherScanner.MarkedToRemove);
        Assert.False(generator.MarkedToRemove || scanner.MarkedToRemove);
        CaveVisit(generator, scanner, 2, 2848);
        Assert.Equal(28, generator.Remaining);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1CaveRoomReleaseIsPerLifeAndSeparateFromBodyOwnership(bool preOwned)
    {
        var (generator, scanner) = AdmitCave(19, true, both: true);
        CaveVisit(generator, scanner, 1, 1216);
        var manager = new DemoGameManager("cave", new LevelDefinition("cave", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        if (preOwned) Assert.True(manager.RecordArmorUpgrade(OriginalGame.X1, ArmorParts.Body, false));
        Assert.False(generator.Suppressed);

        var camera = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var room = Assert.Single(engine.Entities.OfType<X1CaveRoom>());
        engine.Camera.LeftTop = (1279, 256);
        camera.OnCameraUpdated();
        engine.Camera.Left = 1280;
        camera.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(room.Alive);
        engine.Player.Origin = (1583, 480);
        TickRecoveryActor(room);
        Assert.False(room.Entered);
        engine.Player.Origin += (1, 0);
        TickRecoveryActor(room);
        Assert.True(room.Entered);
        if (!preOwned)
        {
            Assert.Equal(0, room.ReleaseDelay);
            var capsule = new ArmorCapsule { Game = OriginalGame.X1, Part = ArmorParts.Body };
            Assert.True(capsule.GrantConfiguredReward());
            Assert.False(capsule.GrantConfiguredReward());
            TickRecoveryActor(room);
        }
        Assert.Equal(535, room.ReleaseDelay);
        for (int i = 0; i < 534; i++) TickRecoveryActor(room);
        Assert.False(generator.Suppressed);
        TickRecoveryActor(room);
        Assert.True(room.MarkedToRemove);
        var markers = engine.Entities.OfType<X1CaveGenerator>().ToArray();
        Assert.Equal(2, markers.Length);
        Assert.All(markers, g => Assert.True(g.Suppressed));
        engine.Camera.LeftTop = (1536, 512);
        TickRecoveryActor(generator);
        TickRecoveryActor(scanner);
        Assert.True(generator.MarkedToRemove);
        Assert.False(scanner.MarkedToRemove);
        FinishRemoval(generator);
        engine.Camera.Left = 1215;
        camera.OnCameraUpdated();
        engine.Camera.Left = 1216;
        camera.OnCameraUpdated();
        Assert.False(generator.Spawning);
        engine.Player.Kill();
        Target().Origin = (1500, 630);
        Assert.True(manager.OwnsArmorUpgrade(OriginalGame.X1, ArmorParts.Body));
        Assert.All(markers, g => Assert.False(g.Suppressed));
        engine.Camera.Left = 1215;
        camera.OnCameraUpdated();
        engine.Camera.Left = 1216;
        camera.OnCameraUpdated();
        Assert.True(generator.Spawning);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1CaveUnsuccessfulAttemptStillSpendsThirtyVisits(bool full)
    {
        var (generator, scanner) = AdmitCave(19, true);
        if (full)
        {
            var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15).Pool;
            for (int i = 0; i < 14; i++) Assert.True(slots.TryAllocate(500 + i, out _));
        }
        else engine.RNG.UpdateSeed(0);
        for (int visit = 1; visit <= 30; visit++) CaveVisit(generator, scanner, visit, 1536);
        Assert.Equal((0, 30), (generator.Selected, generator.Remaining));
        Assert.Empty(engine.Entities.OfType<X1CaveRock>());
        CaveVisit(generator, scanner, 31, 1536);
        Assert.Equal(29, generator.Remaining);
    }

    [Theory]
    [InlineData(0, -384, 544)]
    [InlineData(1, -448, 374)]
    [InlineData(2, -400, 424)]
    [InlineData(3, -128, 319)]
    public void X1CaveFragmentRowsRotateAndUseTheirOwnVelocity(int row, int vx, int up)
    {
        var entry = X1TerrainDebrisControl.CaveFragment(row, 3, (1672, 728));
        Assert.Equal((vx, up), ((int)entry.Vx, (int)entry.Vy));
        Assert.Equal(4 + ((row + 3) & 3), entry.Variant);
        var particle = new X1TerrainDebrisControl();
        particle.InitializeCave(entry.Variant, 0, entry.Origin, entry.Vx, entry.Vy);
        particle.Advance(1536, 512);
        Assert.True(particle.Visible);
        Assert.Equal((vx, 64 - up), (particle.Velocity.X.RawValue >> 8, particle.Velocity.Y.RawValue >> 8));
        particle.Advance(1536, 512);
        Assert.False(particle.Visible);
    }
}
