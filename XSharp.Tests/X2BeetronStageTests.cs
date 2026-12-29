using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(Direction.RIGHT)]
    [InlineData(Direction.LEFT)]
    [InlineData(Direction.UP)]
    [InlineData(Direction.DOWN)]
    public void BeetronWallsBlockWithoutHurtingXAndKeepTheirMaterial(Direction side)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        var player = PrepareSpikeContact(PlayerPhysicsProfile.MegaManX2, side, CollisionData.LAVA);
        Assert.Equal(OriginalGame.X2, engine.CurrentGame);
        var keys = side switch { Direction.LEFT => Keys.LEFT, Direction.RIGHT => Keys.RIGHT, _ => Keys.NONE };
        bool blocked = false, detected = false;
        for (int i = 0; i < 4; i++)
        {
            player.Tick(keys);
            blocked |= side switch
            {
                Direction.LEFT => player.BlockedLeft,
                Direction.RIGHT => player.BlockedRight,
                Direction.UP => player.BlockedUp,
                _ => player.Landed
            };
            detected |= player.ResolvedWallContactWith(CollisionData.LAVA);
            Assert.False(player.TakingDamage);
            Assert.Equal((FixedSingle)16, player.Health);
        }
        Assert.True(blocked);
        Assert.Equal(side is Direction.LEFT or Direction.RIGHT, detected);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(280, 2656, 2640, 384, 2704, 150, 154, 6)]
    [InlineData(1688, 1536, 1200, 1776, 1264, 143, 149, 22)]
    [InlineData(1688, 1536, 1456, 1776, 1520, 143, 149, 6)]
    public void BeetronActivatesAndOpensTheEntranceInThePackagedVolcano(int x, int y, int cameraTop,
        int wallX, int wallY, int damage, int impact, int foot)
    {
        PrepareX2CameraPool(false);
        Prepare(typeof(Beetron));
        PrepareBeetronEffects();
        var package = X2EncounterTerrain("04", new Box(wallX - 144, cameraTop - 112, 208, 288));
        var start = package.Entries["events/native.json"].EnumerateArray().First(row =>
            row.GetProperty("type").GetInt32() == 3 && row.GetProperty("id").GetInt32() == 0x22 &&
            row.GetProperty("x").GetInt32() == x && row.GetProperty("y").GetInt32() == y);
        Vector origin = (start.GetProperty("x").GetInt32(), start.GetProperty("y").GetInt32());
        var player = Target();
        player.Origin = (wallX - 7, cameraTop + 112);
        // The native scroll is the screen's upper left. Camera.Origin
        // uses half the screen width on both axes.
        engine.Camera.SetOrigin(wallX - 64, cameraTop + 128, false);
        Assert.Equal(new Vector(wallX - 192, cameraTop), engine.Camera.EventScroll);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x22, engine, 0, origin, out var sprite));
        var body = Assert.IsType<Beetron>(sprite);
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        body.Spawn();
        engine.CompleteGameplaySpawns();
        for (int i = 0; i < 3; i++)
        {
            AdvanceBeetron(body);
            engine.CompleteGameplaySpawns();
        }
        Assert.True(body.WaitingForContact);
        Assert.Equal(2, engine.Entities.OfType<X2BeetronCompanion>().Count());
        var collider = new SpriteCollider(player, new Box(wallX - 16, cameraTop + 104, 16, 16), true);
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        typeof(Sprite).GetField("worldCollider", flags)!.SetValue(player, collider);
        typeof(Player).GetField("originalWallContact", flags)!.SetValue(player, Direction.RIGHT);
        AdvanceBeetron(body);
        Assert.False(body.WaitingForContact);
        Assert.Equal(engine.Camera.EventScroll.Y.Floor() - 32, body.Origin.Y.Floor());
        for (int i = 4; i <= impact; i++)
        {
            AdvanceBeetron(body);
            Assert.False(body.MarkedToRemove);
            Assert.True((player.Health < 32) == (i >= damage), $"Unexpected damage at {i}, actor {body.Origin}");
            Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
        }
        Assert.Equal(new Vector(wallX - 53, cameraTop + 107), body.PixelOrigin);
        Assert.Null(body.FirstLink);
        Assert.Null(body.SecondLink);
        Assert.Equal(CollisionData.LAVA, engine.World.ForegroundLayout.GetMapFrom((wallX, wallY + 16)).CollisionData);
        AdvanceBeetron(body);
        Assert.False(body.MarkedToRemove);
        var fragments = engine.Entities.OfType<X2EnemyDebris>().OrderBy(p => p.NativeSlotAddress).ToArray();
        Assert.Equal(23, fragments.Length);
        Assert.Equal(wallY + 24, fragments[7].Origin.Y.Floor());
        Assert.Equal(wallY + 84, fragments[22].Origin.Y.Floor());
        AdvanceBeetron(body);
        Assert.True(body.MarkedToRemove);
        Assert.All(engine.Entities.OfType<X2BeetronCompanion>(), e => Assert.True(e.MarkedToRemove));
        Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        for (int i = 0; i < 6; i++)
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", i == 5 ? foot : i + 1),
                engine.World.ForegroundLayout.GetMapFrom((wallX, wallY + 16 * i)));
    }

    [Fact]
    public void BeetronCameraPlacementKeepsItsFirstLinkWhenTheSecondAllocationMustRetry()
    {
        var (body, _, _) = PrepareWaitingBeetron();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 39; i++) Assert.True(pool.TryAllocate(100 + i, out _));
        body.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.True(body.WaitingForContact);
        Assert.Null(body.FirstLink);
        Assert.Null(body.SecondLink);
        AdvanceBeetron(body);
        engine.CompleteGameplaySpawns();
        Assert.Equal((ushort?)0x1CF8, body.FirstLink);
        Assert.Null(body.SecondLink);
        Assert.False(pool.HasFree);
        AdvanceBeetron(body);
        Assert.Equal((ushort?)0x1CF8, body.FirstLink);
        Assert.Null(body.SecondLink);
        pool.ReleaseController(100);
        AdvanceBeetron(body);
        engine.CompleteGameplaySpawns();
        Assert.Equal((ushort?)0x1CF8, body.FirstLink);
        Assert.Equal((ushort?)0x1818, body.SecondLink);
        Assert.True(body.WaitingForContact);
        Assert.Equal(2, engine.Entities.OfType<X2BeetronCompanion>().Count());
        body.Kill();
        Assert.True(pool.IsVacant(0) && pool.IsVacant(39));
    }

    [Theory]
    [InlineData(20, 0, true)]
    [InlineData(-1, 0, true)]
    [InlineData(-2, 0, false)]
    [InlineData(41, 0, true)]
    [InlineData(42, 0, false)]
    [InlineData(20, -1, false)]
    [InlineData(20, 1, true)]
    public void BeetronSupportsTheRiderAndCarriesIntegerDisplacement(int dx, int dy, bool supported)
    {
        PrepareX2CameraPool(false);
        Prepare(typeof(Beetron));
        Floor();
        var player = Target();
        typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        var body = (Beetron)Spawn(typeof(Beetron));
        // $06:C932. A right-facing deck at (+20,-11), half sizes 15 and 7.
        player.Origin = body.Origin + (dx + 0.625, -31 + dy + 0.25);
        AdvanceBeetron(body);
        var contact = engine.GetPlayerSolidContact(player, new EntitySet<Sprite>());
        Assert.Equal(supported, contact.BlockingSides.HasFlag(Direction.DOWN));
        if (!supported) return;
        Assert.Equal(body.PixelOrigin + (dx + 0.625, -30.75), player.Origin);
        Assert.Equal(32, player.Health.Floor());
        for (int i = 0; i < 6; i++) AdvanceBeetron(body);
        Assert.Equal(body.PixelOrigin + (dx + 0.625, -30.75), player.Origin);
        player.Origin -= (0, 3);
        AdvanceBeetron(body);
        Assert.Equal(default, engine.GetPlayerSolidContact(player, new EntitySet<Sprite>()));
    }

    [Theory]
    [InlineData(64, 22)]
    [InlineData(1520, 6)]
    [InlineData(2704, 6)]
    public void BeetronBreaksOnlyTheStruckColumnAndLeavesARecordedForegroundEdit(int y, int foot)
    {
        PrepareX2CameraPool(false);
        Prepare(typeof(Beetron));
        PrepareBeetronEffects();
        // Keep a nonempty map zero, so the loaded atlas reserves a leading
        // transparent cell. Map changes must resolve the source IDs first.
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = 4;
        fixture["blocks/blocks.json"][0]!["tilemap"] = "ForegroundTilemap";
        var definitions = fixture["tilemaps/test.json"];
        definitions["name"] = "ForegroundTilemap";
        var maps = definitions["maps"]!.AsArray();
        for (int i = 1; i <= 22; i++)
        {
            var clone = maps[0]!.DeepClone();
            clone["id"] = i;
            clone["collision"] = i is 1 or 6 or 22 ? (int)CollisionData.SOLID : 0;
            maps.Add(clone);
        }
        fixture.Remove("tilemaps/test.json");
        fixture["tilemaps/ForegroundTilemap.json"] = definitions;
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(12, 4));
        var layout = engine.World.ForegroundLayout;
        layout.AddMap();
        for (int i = 0; i <= 22; i++)
            layout.AddMap(i is 1 or 6 or 22 ? CollisionData.SOLID : CollisionData.NONE);
        Assert.Equal(2, engine.ResolveLevelMap("ForegroundTilemap", 1).ID);
        Floor();
        var wall = layout.AddMap(CollisionData.LAVA);
        for (int i = 0; i < 6; i++)
            foreach (int x in new[] { 160, 208 })
                layout.SetMap((x, y + i * 16), i is 0 or 5 ? layout.GetMapByID(2) : wall);
        var player = Target();
        player.Origin = (140, y + 48);
        engine.Camera.SetOrigin(128, y + 48, false);
        var body = (Beetron)Spawn(typeof(Beetron));
        body.Origin = (100, y + 48);
        body.KillOnOffscreen = false;
        for (int i = 0; i < 90 && !body.MarkedToRemove; i++) AdvanceBeetron(body);
        Assert.True(body.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        int[] expected = [1, 2, 3, 4, 5, foot];
        for (int i = 0; i < 6; i++)
        {
            Assert.Equal(expected[i] + 1, layout.GetMapFrom((160, y + i * 16)).ID);
            if (i is > 0 and < 5) Assert.Same(wall, layout.GetMapFrom((208, y + i * 16)));
        }
        var state = layout.CaptureMapChanges();
        layout.ResetMapChanges();
        Assert.Same(wall, layout.GetMapFrom((160, y + 16)));
        layout.RestoreMapChanges(state);
        Assert.Equal(3, layout.GetMapFrom((160, y + 16)).ID);
    }

    [Fact]
    public void BeetronRetiresAfterAnUninterruptedChargeAndTimedFall()
    {
        PrepareX2CameraPool(false);
        PrepareBeetronEffects();
        var body = BeginBeetronCharge();
        // Isolate the pickup roll. Separate controls cover the periodic
        // command and effect draws on global ticks divisible by 8 or 16.
        X2EnemyFactories.EnsureDispatcher(engine).AlignLogicClock(1);
        for (int i = 0; i < 119; i++) AdvanceBeetron(body);
        var position = body.Origin;
        AdvanceBeetron(body);
        Assert.Equal(position, body.Origin);
        AdvanceBeetron(body); // Primary 4 installs the timer. No movement yet.
        Assert.Equal(position, body.Origin);
        AdvanceBeetron(body);
        Assert.Equal(position + (4, 0.125), body.Origin);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        for (int i = 1; i < 179; i++) AdvanceBeetron(body);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(0, draws);
        AdvanceBeetron(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(1, draws);
    }
}
