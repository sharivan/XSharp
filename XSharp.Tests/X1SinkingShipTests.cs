using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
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

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<LevelPackage> ocean = new(() => LevelPackage.Read(Path.Combine(
        NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels", "X1", "01.xlevel")));

    private void PrepareOceanLevel(bool nativeSlots)
    {
        var package = ocean.Value;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UseOriginalObjectSlots = nativeSlots;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        PrepareEventSpawning();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        var loader = new JsonLevelLoader(package);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        var layout = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(layout.BoundingBox, layout.SceneRowCount, layout.SceneColCount));
    }

    private X1SinkingShipController SpawnShipMarker(bool nativeSlots)
    {
        PrepareOceanLevel(nativeSlots);
        var record = Assert.Single(ocean.Value.Entries["events/native.json"].EnumerateArray(),
            e => e.GetProperty("type").GetInt32() == 0 && e.GetProperty("id").GetInt32() == 0x0C);
        var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X1SinkingShipController), typeof(X1SinkingShip), typeof(X1ShipBomb) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = new MemorySheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 8; i++)
            sequence.AddFrame(new Box(16 * i, 0, 16, 16), new Box(-6, -7, 12, 14));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[X1ShipBomb.Sheet] = sheets.Count;
        sheets.Add(sheet);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(5472, 399, false);
        Target().Origin = (5400, 320);
        var controller = X1SinkingShipController.Create(engine, marker, record.GetProperty("subtype").GetUInt16());
        engine.CompleteGameplaySpawns();
        Assert.Equal(new Vector(4912, 464), controller.Origin);
        return controller;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1SinkingShipMarkerRequestsOneHullAndSixIndependentBombs(bool nativeSlots)
    {
        var controller = SpawnShipMarker(nativeSlots);
        TickRecoveryActor(controller);
        var hull = Assert.Single(engine.Entities.OfType<X1SinkingShip>());
        Assert.Equal(new Vector(5472, 392), hull.Origin);
        Assert.Same(controller.Ship, hull);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15).Pool;
        if (nativeSlots)
        {
            Assert.True(slots.TryGetOwnedSlot(hull.Index, out var bodySlot));
            Assert.Equal(0xE68, bodySlot.Address);
        }
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(controller);
        Assert.Equal(hull.Origin + (8, 3), hull.Hitbox.Center);
        TickRecoveryActor(hull);
        TickRecoveryActor(hull);
        var bombs = engine.Entities.OfType<X1ShipBomb>().ToArray();
        Assert.All(bombs, bomb => Assert.True(bomb.Spawning));
        Assert.Equal(6, bombs.Length);
        Assert.Equal(new Vector[] { (5546, 423), (5530, 423), (5514, 423), (5562, 403), (5546, 403), (5530, 403) },
            bombs.Select(s => s.Origin));
        if (nativeSlots)
        {
            for (int i = 0; i < bombs.Length; i++)
            {
                Assert.True(slots.TryGetOwnedSlot(bombs[i].Index, out var bombSlot));
                Assert.Equal(0xEA8 + i * 64, bombSlot.Address);
            }
        }
    }

    [Fact]
    public void X1SinkingShipDoesNotRetryAnUnavailableHull()
    {
        var controller = SpawnShipMarker(true);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15).Pool;
        for (int i = 0; i < 15; i++)
            Assert.True(slots.TryAllocate(1000 + i, out _));
        TickRecoveryActor(controller);
        Assert.Null(controller.Ship);
        slots.ReleaseController(1000);
        TickRecoveryActor(controller);
        Assert.Null(controller.Ship);
        Assert.Empty(engine.Entities.OfType<X1SinkingShip>());
        Assert.True(slots.HasFree);
    }

    [Fact]
    public void X1SinkingShipRefillsOnlyVacantPositionsInReverseOrder()
    {
        var controller = SpawnShipMarker(true);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15).Pool;
        for (int i = 0; i < 12; i++)
            Assert.True(slots.TryAllocate(1000 + i, out _));
        TickRecoveryActor(controller);
        engine.CompleteGameplaySpawns();
        var ship = controller.Ship;
        TickRecoveryActor(ship);
        byte[] Roster() => engine.Entities.OfType<X1ShipBomb>().Select(bomb => bomb.RosterIndex).ToArray();
        Assert.Equal(new byte[] { 5, 4 }, Roster());
        Assert.False(slots.HasFree);
        slots.ReleaseController(1000);
        TickRecoveryActor(ship);
        Assert.Equal(new byte[] { 5, 4, 3 }, Roster());
        Assert.False(slots.HasFree);
    }

    [Fact]
    public void X1SinkingShipRegionTransitionPublishesTheHullAndReleasesOnExit()
    {
        var controller = SpawnShipMarker(false);
        TickRecoveryActor(controller);
        engine.CompleteGameplaySpawns();
        engine.Player.Origin = (0x13FF, 320);
        TickRecoveryActor(controller);
        Assert.False(controller.ControlsBackground);
        engine.Player.Origin = (0x1400, 320);
        TickRecoveryActor(controller);
        Assert.True(controller.ControlsBackground);
        Assert.False(controller.BackgroundVisible);
        // $1F27 holds the selector, not a six-update countdown. Each
        // page takes one jump and sixteen return steps before the next gate.
        for (int update = 0; update < 36; update++)
        {
            TickRecoveryActor(controller);
            Assert.False(controller.BackgroundVisible);
        }
        TickRecoveryActor(controller);
        Assert.True(controller.BackgroundVisible);
        var ship = controller.Ship;
        Assert.Equal(new Vector(2925, 32) + engine.Camera.LeftTop - ship.PixelOrigin, controller.BackgroundCameraPosition);
        for (int i = 0; i < 64; i++)
            TickRecoveryActor(ship);
        Assert.Equal((FixedSingle) 384.125, ship.Origin.Y);
        TickRecoveryActor(ship);
        Assert.Equal(FixedSingle.FromSubpixels(63), ship.Velocity.Y);
        Assert.Equal(new Vector(2925, 32) + engine.Camera.LeftTop - ship.PixelOrigin, controller.BackgroundCameraPosition);
        engine.Player.Origin = (0x170F, 320);
        TickRecoveryActor(controller);
        Assert.True(controller.BackgroundVisible);
        engine.Player.Origin = (0x1710, 320);
        TickRecoveryActor(controller);
        for (int i = 0; i < 17; i++)
            TickRecoveryActor(controller);
        Assert.True(controller.ControlsBackground);
        Assert.False(controller.BackgroundVisible);
        TickRecoveryActor(controller);
        Assert.False(controller.ControlsBackground);
        Assert.True(controller.BackgroundVisible);
    }

    [Fact]
    public void X1SinkingShipLaunchAcceleratesWhileTheLowerBombInitiallyWaits()
    {
        var controller = SpawnShipMarker(false);
        TickRecoveryActor(controller);
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(controller.Ship);
        engine.CompleteGameplaySpawns();
        var bombs = engine.Entities.OfType<X1ShipBomb>().OrderBy(b => b.RosterIndex).ToArray();
        engine.Player.Origin = (5600, 320); // Keep the landing lane clear.
        var upper = bombs[0];
        var lower = bombs[3];
        Assert.Equal(0, upper.Action);
        Assert.Equal(2, lower.Action);
        TickRecoveryActor(upper);
        Assert.Equal((FixedSingle) 396.25, upper.Origin.Y);
        Assert.True(upper.Velocity.X >= -3 && upper.Velocity.X < -2);
        TickRecoveryActor(lower);
        Assert.Equal(new Vector(5514, 423), lower.Origin);
        TickRecoveryActor(lower);
        Assert.Equal(new Vector(5514, 424), lower.Origin);
        for (int i = 0; i < 56; i++)
            TickRecoveryActor(upper);
        Assert.Equal(0, upper.Action);
        Assert.True(upper.Origin.Y >= 416);
        var previous = upper.Origin;
        TickRecoveryActor(upper);
        Assert.True(upper.Action is 2 or 8);
        Assert.True(upper.Origin.Y > previous.Y);
    }

    [Fact]
    public void WreckImpactsAndBothDecksFollowTheOceanMapPrograms()
    {
        var controller = SpawnShipMarker(false);
        TickRecoveryActor(controller);
        engine.CompleteGameplaySpawns();
        var ship = controller.Ship;
        // Replay the isolated defeat used by test_x1_ship_launch.
        ship.Origin = (5472, FixedSingle.FromSubpixels(98867));
        ship.Break();
        int tick = -1;
        foreach (var (at, y, selector) in new[] {
            (60, 113507, 20), (134, 171875, 21), (162, 175891, 22),
            (191, 180139, 23), (219, 184155, 24), (390, 294835, 24),
            (437, 294387, 24), (466, 295155, 24), (467, 295155, 24) })
        {
            while (tick < at)
            {
                TickRecoveryActor(ship);
                tick++;
            }
            Assert.Equal(FixedSingle.FromSubpixels(y), ship.Origin.Y);
            Assert.Equal(selector, ship.TerrainIndex);
            Assert.Equal(at == 467 ? 6 : 4, ship.Phase);
            if (at == 60) CheckStern(true, (2816, 48));
        }
        CheckStern(false, (5360, 1168));

        void CheckStern(bool background, Vector origin)
        {
            int[] maps = [531, 531, 531, 532, 533, 534];
            for (int i = 0; i < maps.Length; i++)
            {
                var point = origin + ((9 + i) * 16, 0) + Consts.WORLD_OFFSET;
                Assert.Same(engine.ResolveLevelMap(background ? "BackgroundTilemap" : "ForegroundTilemap", maps[i], background),
                    background ? engine.World.BackgroundLayout.GetMapFrom(point) : engine.World.ForegroundLayout.GetMapFrom(point));
            }
        }
    }

    [Fact]
    public void X1SinkingShipDefeatOpensFourRowsAndTransfersTheWreck()
    {
        var controller = SpawnShipMarker(false);
        TickRecoveryActor(controller);
        engine.CompleteGameplaySpawns();
        var ship = controller.Ship;
        Assert.Equal((FixedSingle) 64, ship.Health);
        ship.Break();
        Assert.Equal(4, ship.Phase);
        TickRecoveryActor(ship);
        Assert.Equal(0x14, ship.TerrainIndex);
        var layout = engine.World.ForegroundLayout;
        var water = engine.ResolveLevelMap("ForegroundTilemap", 330);
        var neighbor = layout.GetMapFrom((5360, 720));
        for (int i = 0; i < 650 && ship.Phase != 6; i++)
            TickRecoveryActor(ship);
        Assert.Equal(0x18, ship.TerrainIndex);
        Assert.Equal(6, ship.Phase);
        Assert.True(ship.Alive);
        Assert.Empty(engine.Entities.OfType<X1ShipBomb>());
        for (int y = 704; y <= 752; y += 16)
            for (int x = 5376; x < 5600; x += 16)
                Assert.Same(water, layout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET));
        Assert.Same(neighbor, layout.GetMapFrom((5360, 720)));
        Assert.Same(engine.ResolveLevelMap("BackgroundTilemap", 1, true),
            engine.World.BackgroundLayout.GetMapFrom((2912, 16)));
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 569),
            layout.GetMapFrom(ship.PixelOrigin + (-8, 8) + Consts.WORLD_OFFSET));
        var final = ship.Origin;
        TickRecoveryActor(ship);
        Assert.Equal(final, ship.Origin);
    }
}
