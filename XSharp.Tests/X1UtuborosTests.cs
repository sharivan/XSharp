using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X1UtuborosController AdmitSerpent(int index, bool slots)
    {
        PrepareOceanLevel(slots);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = engine.World.ForegroundLayout.BoundingBox;
        engine.Content.RegisterModule(new X1ObjectsModule());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X1UtuborosController), typeof(X1Utuboros), typeof(X1UtuborosLink), typeof(X1AnglergeSand),
            typeof(X1LemonImpact), typeof(X1WaterFollower), typeof(X3WaterSplash), typeof(X1SmallExplosionEffect), typeof(ExplosionEffect) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = new MemorySheet();
        var poses = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 21; i++)
            poses.AddFrame(new Box(16 * i, 0, 16, 16), Box.EMPTY_BOX);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[X1Utuboros.Sheet] = sheets.Count;
        sheets.Add(sheet);
        var sand = new MemorySheet();
        var grains = sand.AddFrameSquence("Original");
        for (int i = 0; i < 6; i++)
            grains.AddFrame(new Box(16 * i, 0, 16, 16), Box.EMPTY_BOX);
        Get<Dictionary<string, int>>("spriteSheetsByName")[X1AnglergeSand.Sheet] = sheets.Count;
        sheets.Add(sand);
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var marker = ocean.Value.Entries["events/native.json"][index];
        Assert.Equal(2, marker.GetProperty("type").GetInt32());
        Assert.Equal(0x14, marker.GetProperty("id").GetInt32());
        var position = new Vector(marker.GetProperty("x").GetInt32(), marker.GetProperty("y").GetInt32());
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 1;
        fixture["level.json"]["nativeControllers"] = true;
        fixture["events/native.json"] = new JsonArray(JsonNode.Parse(marker.GetRawText()));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        var actor = Assert.Single(engine.Entities.Where(e => e.SpawnOnCameraColumn && e.ProximitySpawnOrigin == position));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var player = Target();
        player.NoClip = true;
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(player, false);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithSolidSprites))!.SetValue(player, false);
        player.Origin = position;
        int left = (position.X.Floor() & ~31) - 256;
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (left - 1, position.Y - 112);
        scanner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        engine.Camera.LeftTop = (left, position.Y - 112);
        scanner.OnCameraUpdated();
        Assert.True(actor.Spawning);
        Assert.Equal(slots ? 0x1D08 : 0, actor.CameraEventSlotAddress);
        engine.CompleteGameplaySpawns();
        return Assert.IsType<X1UtuborosController>(actor);
    }

    [Theory]
    [InlineData(46, false)]
    [InlineData(46, true)]
    [InlineData(52, false)]
    [InlineData(52, true)]
    public void X1UtuborosUsesItsOwnEventPool(int index, bool slots)
    {
        var actor = AdmitSerpent(index, slots);
        Assert.Equal(index == 46, actor.Horizontal);
        var head = StartSerpent(actor);
        Assert.Equal((FixedSingle)72, head.Health);
        Assert.Equal(0, head.Cursor);
        var bounds = engine.CameraConstraintsBox;
        Assert.Equal(index == 46 ? new Box(5600, 800, 528, 472) : new Box(6144, 256, 512, 504), bounds);
        Assert.Equal(index == 46 ? new Vector(6176, 1184) : new Vector(6400, 736), head.Origin);
        var links = engine.Entities.OfType<X1UtuborosLink>().OrderBy(e => e.Ordinal).ToArray();
        Assert.Equal(7, links.Length);
        Assert.All(links, link =>
        {
            Assert.Same(head, link.Head);
            Assert.Equal(head.PixelOrigin, link.PixelOrigin);
            Assert.Equal(link.Ordinal * 80, link.Distance);
            Assert.Equal(link.IsTail ? 72 : 24, link.Health.Floor());
            if (slots)
            {
                var pool = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15).Pool;
                Assert.True(pool.TryGetOwnedSlot(link.Index, out var allocated));
                Assert.Equal(0xE68 + link.Ordinal * 64, allocated.Address);
            }
        });
        Assert.Same(head.Tail, Assert.Single(links.Where(e => e.IsTail)));
        // Equal OBJ priority. The first submitted piece covers later pieces at a crossing.
        Assert.Equal(links.Reverse().Cast<Sprite>().Append(head),
            engine.GetSprites(0).Where(e => e is X1Utuboros or X1UtuborosLink));
    }

    private X1Utuboros StartSerpent(X1UtuborosController actor)
    {
        TickRecoveryActor(actor);
        Assert.True(actor.Cleared);
        Assert.Empty(engine.Entities.OfType<X1Utuboros>());
        TickRecoveryActor(actor);
        Assert.True(actor.MarkedToRemove);
        var head = Assert.Single(engine.Entities.OfType<X1Utuboros>());
        Assert.True(head.Spawning);
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(head);
        engine.CompleteGameplaySpawns();
        engine.Camera.LeftTop = actor.Horizontal ? new Vector(5872, 1048) : new Vector(6272, 496);
        return head;
    }

    private void SerpentVisit(X1Utuboros head, int tick)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)tick);
        TickRecoveryActor(head);
        foreach (var link in engine.Entities.OfType<X1UtuborosLink>().OrderBy(e => e.Ordinal))
            if (!link.MarkedToRemove)
                TickRecoveryActor(link);
    }

    [Fact]
    public void X1UtuborosHorizontalApproachJointsAndFirstArc()
    {
        var head = StartSerpent(AdmitSerpent(46, true));
        var body = engine.Entities.OfType<X1UtuborosLink>().Single(e => e.Ordinal == 6);
        for (int tick = 4; tick <= 435; tick++)
        {
            SerpentVisit(head, tick);
            switch (tick)
            {
                case 5: Assert.Equal(6176, head.Origin.X.Floor()); break;
                case 6: Assert.Equal(new Vector(6174.5, 1184), head.Origin); break;
                case 65: Assert.Equal((6086, 2, 300), (head.Origin.X.Floor(), head.Action, head.Cursor)); break;
                case 66: Assert.Equal(300, head.Cursor); break;
                case 127: Assert.False(head.Tail.Visible); break;
                case 128:
                    Assert.True(head.Tail.Visible);
                    Assert.Equal(new Vector(6159, 1184), head.Tail.PixelOrigin);
                    Assert.Equal(new Vector(6135, 1184), body.PixelOrigin);
                    Assert.Equal(new Vector(5994.9375, 1166.078125), head.Origin);
                    break;
                case 129:
                    Assert.Equal(new Vector(6158, 1184), head.Tail.PixelOrigin);
                    Assert.Equal(new Vector(6134, 1184), body.PixelOrigin);
                    break;
                case 266: Assert.Equal((4, 0), (head.Action, head.Step)); break;
                case 267: Assert.Equal((4, 1), (head.Action, head.Step)); break;
                case 323: Assert.Equal(new Vector(5757.40625, 1164.515625), head.Origin); break;
                case 435:
                    Assert.Equal(new Vector(5863.59375, 1179.8671875), head.Origin);
                    Assert.Equal(Direction.RIGHT, head.Direction);
                    break;
            }
        }
        Assert.Empty(engine.Entities.OfType<X1UtuborosSandEmitter>());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1UtuborosSandUsesTwoIndependentWindowsAndTheSharedClock(bool slots)
    {
        var head = StartSerpent(AdmitSerpent(52, slots));
        var issued = new List<int>();
        engine.RNG.UpdateSeed(0);
        for (int tick = 4; tick <= 400; tick++)
        {
            engine.CompleteGameplaySpawns();
            SerpentVisit(head, tick);
            foreach (var sand in engine.Entities.OfType<X1AnglergeSand>().Where(s => !s.MarkedToRemove).ToArray())
                TickRecoveryActor(sand);
            var emitter = engine.Entities.OfType<X1UtuborosSandEmitter>().SingleOrDefault(e => !e.MarkedToRemove);
            if (tick is 4 or 280)
            {
                Assert.NotNull(emitter);
                Assert.True(emitter.Spawning);
                Assert.Equal(new Vector(6400, tick == 4 ? 752 : 695), emitter.Origin);
            }
            else if (emitter is not null)
            {
                TickRecoveryActor(emitter);
                Assert.Equal(tick is 124 or 400, emitter.MarkedToRemove);
            }
            var grain = engine.Entities.OfType<X1AnglergeSand>().SingleOrDefault(s => s.Spawning);
            if (grain != null)
            {
                issued.Add(tick);
                Assert.Equal(emitter.PixelOrigin, grain.PixelOrigin);
                Assert.False(grain.Visible);
            }
            if (tick is 9 or 289)
                Assert.Equal(tick == 289, Assert.Single(engine.Entities.OfType<X1AnglergeSand>()
                    .Where(s => !s.MarkedToRemove)).Visible);
        }
        Assert.Equal(Enumerable.Range(1, 15).Concat(Enumerable.Range(36, 14)).Select(n => n * 8), issued);
    }

    [Fact]
    public void X1UtuborosFullEventPoolDoesNotBlockDiving()
    {
        var head = StartSerpent(AdmitSerpent(52, true));
        var events = CameraEventSpawner.X1EventSlots(engine).Pool;
        for (int i = 0; events.HasFree; i++)
            Assert.True(events.TryAllocate(2000 + i, out _));
        for (int tick = 4; tick <= 280; tick++)
            SerpentVisit(head, tick);
        Assert.Empty(engine.Entities.OfType<X1UtuborosSandEmitter>());
        Assert.Equal((8, 4, 718), (head.Action, head.Step, head.Origin.Y.Floor()));
    }

    [Fact]
    public void X1UtuborosVerticalSetupUsesThePlayerAndRetainsItsOwnLaunchHeight()
    {
        var actor = AdmitSerpent(52, false);
        engine.Player.Origin = (6421.75, 612);
        var head = StartSerpent(actor);
        Assert.Equal(new Vector(6421, 736), head.Origin);
        Assert.Equal(6, head.Action);
    }

    [Fact]
    public void X1UtuborosVerticalDiveEmergesAtTheMaterialBoundaryBeforeTheTerminatingHit()
    {
        var head = StartSerpent(AdmitSerpent(52, true));
        for (int tick = 4; tick <= 435; tick++)
        {
            if (tick == 435)
            {
                head.Health = head.Tail.Health = 1;
                AimAtSerpent((6400, 735));
            }
            SerpentVisit(head, tick);
            switch (tick)
            {
                case 27: Assert.Equal((6, 4, 770), (head.Action, head.Step, head.Origin.Y.Floor())); break;
                case 225: Assert.Equal((81, 770), (head.Cursor, head.Origin.Y.Floor())); break;
                case 228: Assert.Equal((8, 2, 770), (head.Action, head.Step, head.Origin.Y.Floor())); break;
                case 280: Assert.Equal((8, 4, 718), (head.Action, head.Step, head.Origin.Y.Floor())); break;
                case 340: Assert.Equal((8, 6, 718), (head.Action, head.Step, head.Origin.Y.Floor())); break;
                case 433: Assert.False(head.Tail.Visible); break;
                case 434:
                    Assert.True(head.Tail.Visible);
                    Assert.Equal(new Vector(6400, 735), head.Tail.PixelOrigin);
                    break;
                case 435:
                    Assert.Equal(new Vector(6531.3671875, 623.5), head.Origin);
                    Assert.Equal(new Vector(6400, 734), head.Tail.PixelOrigin);
                    Assert.Equal(826, head.Cursor);
                    break;
            }
        }
        Assert.Equal(1, head.Health.Floor());
        Assert.Equal(0, head.Tail.Health.Floor());
        Assert.Equal(2, head.Tail.Step);
        for (int n = 1; n <= 61; n++)
        {
            SerpentVisit(head, 435 + n);
            Assert.Equal(n == 61 ? 4 : 2, head.Phase);
            Assert.Equal(560 - 40 * ((n - 1) / 4), head.Tail.Distance);
            if (n == 41) Assert.Equal(2, head.Cursor);
            if (n == 57)
            {
                Assert.Equal(77, head.Cursor);
                Assert.Equal(new Vector(537, 1539), head.Tail.LastBlast);
            }
        }
        Assert.Equal(2, head.Tail.Phase);
        SerpentVisit(head, 497);
        Assert.Equal(4, head.Tail.Phase);
    }

    private BusterLemon AimAtSerpent(Vector origin)
    {
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        Get<Dictionary<string, int>>("precachedSoundsByName")["Enemy Helmet Hit"] = 0;
        engine.Player.Direction = Direction.RIGHT;
        var shot = (BusterLemon)engine.ShootLemon(engine.Player, engine.Player.Origin, false, 42).Target;
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        shot.CheckTouchingEntities = shot.KillOnOffscreen = false;
        shot.Origin = origin;
        return shot;
    }

    [Theory]
    [InlineData(46, 129, 6148, 1184, "link")]
    [InlineData(46, 129, 6149, 1184, "tail")]
    [InlineData(52, 117, 6400, 693, "miss")]
    [InlineData(52, 117, 6400, 694, "tail")]
    [InlineData(52, 117, 6400, 746, "tail")]
    [InlineData(52, 117, 6400, 747, "link")]
    [InlineData(52, 117, 6400, 751, "link")]
    [InlineData(52, 117, 6400, 752, "head")]
    [InlineData(52, 434, 6400, 736, "miss")]
    [InlineData(52, 435, 6400, 734, "link")]
    [InlineData(52, 435, 6400, 735, "tail")]
    public void X1UtuborosShotsUseStoredVisibilityAndNewPositions(int index, int visit, int x, int y, string target)
    {
        var head = StartSerpent(AdmitSerpent(index, true));
        for (int tick = 4; tick < visit; tick++)
        {
            if (visit == 117 && tick == 116)
                engine.Camera.Top = 536;
            SerpentVisit(head, tick);
        }
        var shot = AimAtSerpent((x, y));
        SerpentVisit(head, visit);
        Assert.Equal(target is "tail" or "head" ? 71 : 72, head.Health.Floor());
        Assert.Equal(head.Health, head.Tail.Health);
        // The receiver excludes the pellet now. X1 $81:A2A3/A4F7
        // reverse it only when routine $04 runs in the next weapon pass.
        Assert.Equal(target == "link", shot.ReflectionPending);
        Assert.Equal(target == "miss", shot.Damage > 0);
        if (target == "link")
        {
            var contact = shot.Origin;
            var speed = shot.Velocity.X;
            Assert.True(speed > 0);
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, visit + 1L);
            TickRecoveryActor(shot);
            Assert.False(shot.ReflectionPending);
            Assert.Equal(-speed, shot.Velocity.X);
            Assert.Equal(contact, shot.Origin);
            Assert.Equal(0, shot.Damage.Floor());
        }
    }

    [Fact]
    public void X1UtuborosHeadFirstDefeatRestoresTheCameraOnlyAfterTheLastSegment()
    {
        var actor = AdmitSerpent(52, true);
        var before = engine.CameraConstraintsBox;
        var head = StartSerpent(actor);
        engine.Camera.Top = 536;
        for (int tick = 4; tick < 117; tick++)
            SerpentVisit(head, tick);
        head.Health = head.Tail.Health = 1;
        AimAtSerpent((6400, 752));
        SerpentVisit(head, 117);
        Assert.Equal(4, head.Phase);
        Assert.All(engine.Entities.OfType<X1UtuborosLink>(), link => Assert.Equal(4, link.Phase));
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; effects.HasFree; i++)
            Assert.True(effects.TryAllocate(2000 + i, out _));
        // Seed zero keeps every row-one attempt in the empty bucket.
        engine.RNG.UpdateSeed(0);
        for (int tick = 118; tick <= 238; tick++)
            SerpentVisit(head, tick);
        Assert.Equal(4, head.Step);
        Assert.False(head.MarkedToRemove);
        Assert.NotEqual(before, engine.CameraConstraintsBox);
        for (int tick = 239; tick <= 540 && !head.MarkedToRemove; tick++)
            SerpentVisit(head, tick);
        Assert.True(head.MarkedToRemove);
        Assert.True(head.Tail.MarkedToRemove);
        Assert.Equal(before, engine.CameraConstraintsBox);
    }

    [Fact]
    public void X1UtuborosRemovesTheFollowerOnlyForTheActiveEncounter()
    {
        var actor = AdmitSerpent(46, true);
        var follower = X1WaterFollower.Start(engine.Player).Target;
        engine.CompleteGameplaySpawns();
        var head = StartSerpent(actor);
        Assert.True(follower.MarkedToRemove);
        Assert.True(engine.Player.X1WaterFollowerBlocked);
        head.Kill();
        Assert.False(engine.Player.X1WaterFollowerBlocked);
        Assert.All(engine.Entities.OfType<X1UtuborosLink>(), link => Assert.True(link.MarkedToRemove));
    }

    [Fact]
    public void X1UtuborosAFullBankCannotStrandAnIncompleteBodyOrTheCamera()
    {
        var actor = AdmitSerpent(46, true);
        var before = engine.CameraConstraintsBox;
        TickRecoveryActor(actor);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15).Pool;
        for (int i = 0; i < 8; i++)
            Assert.True(slots.TryAllocate(2000 + i, out _));
        TickRecoveryActor(actor);
        engine.CompleteGameplaySpawns();
        var head = Assert.Single(engine.Entities.OfType<X1Utuboros>());
        TickRecoveryActor(head);
        Assert.True(head.MarkedToRemove);
        Assert.Equal(before, engine.CameraConstraintsBox);
        Assert.False(engine.Player.X1WaterFollowerBlocked);
        Assert.All(engine.Entities.OfType<X1UtuborosLink>(), link => Assert.True(link.MarkedToRemove));
    }

    [Theory]
    [InlineData(-16, -22, false)]
    [InlineData(-15, -22, true)]
    [InlineData(0, -31, true)]
    [InlineData(14, -22, true)]
    [InlineData(15, -22, false)]
    public void X1UtuborosCarriesOnlyTheCurvedTopAtTheOldCenter(int dx, int dy, bool supported)
    {
        var head = StartSerpent(AdmitSerpent(46, false));
        var first = engine.Entities.OfType<X1UtuborosLink>().Single(link => link.Ordinal == 1);
        for (int tick = 4; tick <= 21; tick++) SerpentVisit(head, tick);
        TickRecoveryActor(head);
        var player = engine.Player;
        player.NoClip = false;
        player.Origin = first.PixelOrigin + (dx, dy);
        var original = player.Origin;
        var previous = first.PixelOrigin;
        TickRecoveryActor(first);
        Assert.NotEqual(previous, first.PixelOrigin);
        Assert.Equal(supported ? Direction.DOWN : Direction.NONE, first.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(supported ? first.PixelOrigin + (dx, dy) : original, player.Origin);
    }
}
