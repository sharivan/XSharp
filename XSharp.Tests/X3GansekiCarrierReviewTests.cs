using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private GansekiCarrier PrepareGansekiCarrier(ushort placement, int targetX = 200, int targetY = 100)
    {
        var definition = Prepare(typeof(GansekiCarrier));
        Prepare(typeof(GansekiMine));
        var shot = typeof(GansekiCarrierShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shot.AssemblyQualifiedName!] = new(shot) { Called = true };
        Floor();
        Target().Origin = (targetX, targetY);
        var carrier = (GansekiCarrier) ContentEnemyRegistration.Create(engine, definition, placement, (128, 160));
        if (!carrier.Spawning)
            carrier.Spawn();
        carrier.NotifySpawn();
        carrier.PostSpawn();
        carrier.KillOnOffscreen = false;
        return carrier;
    }

    private static void StepGansekiCarrier(Sprite sprite, int updates = 1)
    {
        for (int i = 0; i < updates; i++)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    private XSharp.Engine.Parity.ContentObjectSlotPool ReserveCarrierRecords(int free, bool effects = false)
    {
        var pool = effects ? SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool
            : CameraEventSpawner.X3EnemySlots.Pool;
        int count = pool.FreeCount;
        Assert.NotEqual(int.MaxValue, count); // Test helpers must select the native pool before filling it.
        for (int i = 0; i < count; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        for (int i = count - free; i < count; i++) pool.Release(3000 + i, (0.25, 0.75));
        return pool;
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 1, 0)]
    public void GansekiCarrierDiveNeedsCargoMountAndExhaust(int actors, int mounts, int effects)
    {
        var shots = EnableX3ProjectileSlots(mounts);
        var enemies = ReserveCarrierRecords(actors);
        var particles = ReserveCarrierRecords(effects, true);
        var carrier = PrepareGansekiCarrier(4);
        StepGansekiCarrier(carrier);
        Assert.True(carrier.MarkedToRemove);
        Assert.Equal(actors, enemies.FreeCount);
        Assert.Equal(effects, particles.FreeCount);
        Assert.DoesNotContain(engine.Entities.OfType<GansekiMine>(), m => !m.MarkedToRemove);
        if (actors == 0) Assert.Equal(mounts, shots.FreeCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void GansekiCarrierMissingCargoUsesEmptyPatrolWithoutMount(int mode)
    {
        var shots = EnableX3ProjectileSlots(1);
        ReserveCarrierRecords(0);
        var carrier = mode == 0 ? PrepareGansekiCarrier(0) : PrepareLoadedRockCarrier(targetY: 110);
        Assert.Empty(engine.Entities.OfType<GansekiMine>());
        Assert.Empty(engine.Entities.OfType<GansekiCarrierRock>());
        Assert.Equal(1, shots.FreeCount);
        Assert.Equal(4, carrier.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(carrier, 2);
        Assert.Equal((FixedSingle)129, carrier.Origin.X);
        Assert.False(carrier.MarkedToRemove);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void GansekiCarrierTracksTheMineWithItsOwnFractionsUntilRelease(int direction)
    {
        EnableX3ProjectileSlots(1);
        var enemies = ReserveCarrierRecords(1);
        var carrier = PrepareGansekiCarrier(4, direction < 0 ? 64 : 200);
        StepGansekiCarrier(carrier);
        CompleteSpawns();
        var mine = Assert.Single(engine.Entities.OfType<GansekiMine>());
        Assert.False(enemies.HasFree);
        for (int i = 0; i <= 48; i++)
        {
            if (i != 0) StepGansekiCarrier(carrier);
            StepGansekiCarrier(mine);
            Assert.Equal(carrier.Origin.RoundToFloor() + new Vector(0.25, 16.75), mine.Origin);
            Assert.Equal(Vector.NULL_VECTOR, mine.Velocity);
            Assert.Equal(0, mine.CurrentAnimation.CurrentFrame);
        }
        var release = mine.Origin;
        StepGansekiCarrier(carrier);
        StepGansekiCarrier(mine);
        Assert.Equal(release, mine.Origin);
        Assert.Equal(new Vector(direction * 2.5, -0.5), mine.Velocity);
        carrier.Kill();
        StepGansekiCarrier(mine);
        Assert.Equal(release + new Vector(direction * 2.5, -0.25), mine.Origin);
        Assert.False(enemies.HasFree);
        mine.Kill();
        Assert.Equal(1, enemies.FreeCount);
    }

    [Fact]
    public void GansekiCarrierDiveCannotReuseItsCargoSlotForTheNextPass()
    {
        EnableX3ProjectileSlots();
        var enemies = ReserveCarrierRecords(1);
        var carrier = PrepareGansekiCarrier(4);
        StepGansekiCarrier(carrier);
        CompleteSpawns();
        StepGansekiCarrier(carrier, 161);
        Assert.True(carrier.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<GansekiCarrier>());
        Assert.False(enemies.HasFree);
    }

    [Fact]
    public void GansekiCarrierExhaustLoopsTracksAndDetachesOnHover()
    {
        EnableX3ProjectileSlots();
        var particles = ReserveCarrierRecords(1, true);
        var carrier = PrepareGansekiCarrier(0);
        CompleteSpawns();
        var jet = Assert.Single(engine.Entities.OfType<GansekiCarrierExhaust>());
        Assert.False(particles.HasFree);
        Assert.False(jet.CheckTouchingEntities);
        for (int i = 0; i < 25; i++)
        {
            Assert.Equal(16 + i % 12 / 2, jet.CurrentAnimation.CurrentFrame);
            Assert.Equal(carrier.Origin.RoundToFloor() + new Vector(0.25, 0.75), jet.Origin);
            Assert.Equal(carrier.Direction, jet.Direction);
            StepGansekiCarrier(carrier);
            StepGansekiCarrier(jet);
        }
        Assert.Single(engine.Entities.OfType<GansekiMine>()).Kill();
        for (int i = 0; i < 25; i++)
        {
            StepGansekiCarrier(carrier);
            StepGansekiCarrier(jet);
            Assert.Equal(Vector.NULL_VECTOR, jet.Velocity);
        }
        Vector last = jet.Origin;
        StepGansekiCarrier(carrier);
        StepGansekiCarrier(jet);
        Assert.Equal(last, jet.Origin);
        Assert.Equal(new Vector(0, -3), jet.Velocity);
        StepGansekiCarrier(jet);
        Assert.Equal(last - (0, 3), jet.Origin);
        carrier.Kill();
        StepGansekiCarrier(jet);
        Assert.False(jet.Visible);
        Assert.False(particles.HasFree);
        StepGansekiCarrier(jet);
        Assert.Equal(1, particles.FreeCount);
    }

    [Theory]
    [InlineData(2, typeof(SmallHealthRecover))]
    [InlineData(13, typeof(BigHealthRecover))]
    [InlineData(7, typeof(BigAmmoRecover))]
    public void GansekiCarrierLethalShotReleasesMineBeforeDestruction(int column, Type item)
    {
        var carrier = PrepareGansekiCarrier(0);
        PrepareEnemyExplosion();
        PrepareDropSheet(item);
        CompleteSpawns();
        var mine = Assert.Single(engine.Entities.OfType<GansekiMine>());
        var hit = new GansekiMineAttack(OriginalGame.X3, (byte)column) { Alive = true };
        var normal = new GansekiMineAttack(OriginalGame.X3, 0);
        Assert.Equal((FixedSingle)3, carrier.ResolvePersistentWeaponDamage(normal, 1));
        Assert.Equal((FixedSingle)0, carrier.ResolvePersistentWeaponDamage(normal, 0));
        if (column == 7) carrier.Health = 9;
        hit.Hurt(carrier, 1);
        Assert.False(carrier.MarkedToRemove);
        Assert.Equal((FixedSingle)0, carrier.ContactDamage);
        StepGansekiCarrier(mine);
        Assert.True(mine.CheckCollisionWithWorld);
        Assert.Equal(Vector.NULL_VECTOR, mine.Velocity);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        engine.RNG.UpdateSeed(303);
        StepGansekiCarrier(carrier);
        Assert.True(carrier.MarkedToRemove);
        Assert.False(mine.MarkedToRemove);
        Assert.Equal(159, engine.RNG.Value & 255);
        var parts = engine.Entities.OfType<X3ShatterPiece>().OrderBy(x => x.Index).ToArray();
        Assert.Equal(2, parts.Length);
        foreach (var part in parts)
        {
            part.NotifySpawn();
            part.PostSpawn();
        }
        Assert.Equal(new[] { 25, 26 }, parts.Select(p => p.CurrentAnimation.CurrentFrame).ToArray());
        Assert.IsType(item, Assert.Single(engine.Entities.OfType<Item>()));
    }

    [Fact]
    public void GansekiCarrierStationaryGunsAlternateShortAndLongReloads()
    {
        var carrier = PrepareGansekiCarrier(2);
        Assert.Equal(GansekiCarrierDeployment.Stationary, carrier.Deployment);
        Assert.Equal((ushort) 0, carrier.Subtype);
        Assert.Equal(4, carrier.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<GansekiCarrierShot>());
        StepGansekiCarrier(carrier);
        var shot = Assert.Single(engine.Entities.OfType<GansekiCarrierShot>());
        Assert.Equal(new Vector(128, 143), shot.Origin);
        Assert.Equal(0x18, shot.NativeProjectileId);
        StepGansekiCarrier(carrier, 3);
        Assert.Equal(9, carrier.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(carrier, 4);
        Assert.Equal(10, carrier.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(carrier, 39);
        Assert.Single(engine.Entities.OfType<GansekiCarrierShot>());
        StepGansekiCarrier(carrier);
        Assert.Equal(2, engine.Entities.OfType<GansekiCarrierShot>().Count());
        StepGansekiCarrier(carrier, 96);
        Assert.Equal(2, engine.Entities.OfType<GansekiCarrierShot>().Count());
        StepGansekiCarrier(carrier);
        Assert.Equal(3, engine.Entities.OfType<GansekiCarrierShot>().Count());
        Assert.Equal(new Vector(128, 160), carrier.Origin);
        Assert.Equal(Vector.NULL_VECTOR, carrier.Velocity);
    }

    [Theory]
    [InlineData(64, -3)]
    [InlineData(128, 3)]
    public void GansekiCarrierShotMovesOnlyOnTheFirst59Updates(int playerX, int speed)
    {
        var carrier = PrepareGansekiCarrier(2, playerX);
        StepGansekiCarrier(carrier);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<GansekiCarrierShot>());
        shot.KillOnOffscreen = false;
        Assert.Equal(new Vector(speed, 0), shot.Velocity);
        Assert.Equal(22, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, shot.ContactDamage.Floor());
        StepGansekiCarrier(shot, 59);
        Assert.Equal(new Vector(128 + 59 * speed, 143), shot.Origin);
        Assert.False(shot.MarkedToRemove);
        StepGansekiCarrier(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(new Vector(128 + 59 * speed, 143), shot.Origin);
    }

    [Theory]
    [InlineData(1, GansekiCarrierDeployment.RockPatrol)]
    [InlineData(3, GansekiCarrierDeployment.EmptyPatrol)]
    public void GansekiCarrierEmptyBranchDoesNotSubstituteAMineForEvent33(
        int placement, GansekiCarrierDeployment expected)
    {
        var carrier = PrepareGansekiCarrier((ushort) placement);
        StepGansekiCarrier(carrier, 2);
        Assert.Equal(expected, carrier.Deployment);
        Assert.Equal(new Vector(129, 160), carrier.Origin);
        Assert.Equal(4, carrier.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<GansekiMine>());
        Assert.Empty(engine.Entities.OfType<GansekiCarrierRock>());
    }

    [Fact]
    public void GansekiCarrierUnknownPlacementStaysIdle()
    {
        var carrier = PrepareGansekiCarrier(5, 200, 160);
        StepGansekiCarrier(carrier, 120);
        Assert.Equal("Idle", carrier.CurrentAnimationName);
        Assert.Equal(new Vector(128, 160), carrier.Origin);
        Assert.Empty(engine.Entities.OfType<GansekiMine>());
        Assert.Empty(engine.Entities.OfType<GansekiCarrierShot>());
    }

    private void PrepareCarrierRockArt()
    {
        const string sheet = nameof(GansekiCarrierRock);
        PrepareFacingSprite<GansekiCarrierRock>(sheet, "Rock", 1);
        var pieces = Get<List<SpriteSheet>>("spriteSheets").Last().AddFrameSquence("Original");
        for (int frame = 0; frame < 4; frame++)
            pieces.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX);
        var fragment = typeof(RockFragment);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[fragment.AssemblyQualifiedName!] = new(fragment) { Called = true };
        Get<Dictionary<string, int>>("precachedPalettesByName")[sheet] = 0;
    }

    private GansekiCarrier PrepareLoadedRockCarrier(int targetX = 200, int targetY = 80)
    {
        PrepareCarrierRockArt();
        var carrier = PrepareGansekiCarrier(1, targetX, targetY);
        CompleteSpawns();
        carrier.Origin = (128, 80);
        return carrier;
    }

    [Fact]
    public void GansekiCarrierRockUsesAnExclusive72PixelDropRangeBeforeTheGunCheck()
    {
        var carrier = PrepareLoadedRockCarrier(targetY: 100);
        var rock = Assert.Single(engine.Entities.OfType<GansekiCarrierRock>());
        Assert.Empty(engine.Entities.OfType<GansekiMine>());
        Assert.Equal(32, rock.Health.Floor());
        Assert.Equal(4, rock.ContactDamage.Floor());
        Assert.Equal(1, carrier.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(carrier);
        StepGansekiCarrier(rock);
        Assert.Equal(new Vector(128, 96), rock.Origin);
        Assert.False(rock.CheckCollisionWithWorld);

        engine.Player.Origin = (200, 80);
        StepGansekiCarrier(carrier);
        StepGansekiCarrier(rock);
        Assert.Equal(new Vector(129, 96), rock.Origin);
        Assert.True(rock.CheckCollisionWithWorld);
        Assert.Equal(Vector.NULL_VECTOR, rock.Velocity);
        Assert.Empty(engine.Entities.OfType<GansekiCarrierShot>());
        StepGansekiCarrier(rock);
        Assert.Equal(FixedSingle.FromSubpixels(32), rock.Velocity.Y);
        Assert.Equal((FixedSingle) 96 + FixedSingle.FromSubpixels(32), rock.Origin.Y);

        StepGansekiCarrier(carrier, 17);
        Assert.Equal(3, carrier.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(carrier);
        Assert.Equal(4, carrier.CurrentAnimation.CurrentFrame);
        carrier.Kill();
        Assert.False(rock.MarkedToRemove);
    }

    [Fact]
    public void GansekiCarrierRockLandsWithoutRollingThenBlinksUntilTheZeroCheck()
    {
        var carrier = PrepareLoadedRockCarrier(160);
        var rock = Assert.Single(engine.Entities.OfType<GansekiCarrierRock>());
        StepGansekiCarrier(carrier);
        StepGansekiCarrier(rock);
        for (int tick = 0; tick < 80 && rock.ContactDamage > 0; tick++)
            StepGansekiCarrier(rock);
        Assert.Equal(0, rock.ContactDamage.Floor());
        Assert.Equal(Vector.NULL_VECTOR, rock.Velocity);
        var landing = rock.Origin;
        Assert.Equal(128, landing.X.Floor());
        Assert.True(rock.Landed);
        for (int remaining = 64; remaining > 0; remaining--)
        {
            StepGansekiCarrier(rock);
            Assert.False(rock.MarkedToRemove);
            Assert.Equal(landing, rock.Origin);
            Assert.Equal(remaining > 32 ? 8 : 16, engine.Entities.OfType<RockFragment>().Count());
            int period = remaining >= 32 ? 2 : remaining >= 16 ? 4 : 8;
            Assert.Equal(remaining % period == 0, rock.Visible);
        }
        StepGansekiCarrier(rock);
        Assert.True(rock.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GansekiCarrierRockDistinguishesDestructionFromOwnerRemoval(bool destroyed)
    {
        var carrier = PrepareLoadedRockCarrier(220, 110);
        var rock = Assert.Single(engine.Entities.OfType<GansekiCarrierRock>());
        StepGansekiCarrier(carrier);
        if (destroyed)
        {
            PrepareEnemyExplosion();
            carrier.SmallHealthDropOdd = carrier.SmallAmmoDropOdd = 0;
            carrier.Break();
            StepGansekiCarrier(rock);
            Assert.False(rock.MarkedToRemove);
            Assert.True(rock.CheckCollisionWithWorld);
        }
        else
        {
            carrier.Kill();
            Assert.True(rock.MarkedToRemove);
        }
    }

    [Fact]
    public void GansekiCarrierShotChecksItsLeadingEdgeAfterMotion()
    {
        var carrier = PrepareGansekiCarrier(2);
        engine.World.ForegroundLayout.AddMap((160, 128), CollisionData.SOLID);
        StepGansekiCarrier(carrier);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<GansekiCarrierShot>());
        StepGansekiCarrier(shot, 7);
        Assert.False(shot.MarkedToRemove);
        StepGansekiCarrier(shot);
        Assert.Equal(new Vector(152, 143), shot.Origin);
        Assert.True(shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(144, false)]
    [InlineData(145, true)]
    [InlineData(175, true)]
    [InlineData(176, false)]
    public void GansekiCarrierMinePatrolHasStrictVerticalFiringWindow(int playerY, bool fires)
    {
        var carrier = PrepareGansekiCarrier(0, 200, playerY);
        CompleteSpawns();
        var mine = Assert.Single(engine.Entities.OfType<GansekiMine>());
        Assert.Equal(GansekiMineDeployment.CarriedDrop, mine.Deployment);
        StepGansekiCarrier(carrier);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(128 * 256 + 128), 160), carrier.Origin);
        Assert.Equal(new Vector(128, 176), mine.Origin);
        Assert.Equal(fires, engine.Entities.OfType<GansekiCarrierShot>().Any());
        StepGansekiCarrier(carrier);
        Assert.Equal(new Vector(fires ? 128 : 129, 176), mine.Origin);
        carrier.Kill();
        Assert.True(mine.MarkedToRemove);
    }

    [Theory]
    [InlineData(64, -1, GansekiMineDeployment.CarriedLeft)]
    [InlineData(200, 1, GansekiMineDeployment.CarriedRight)]
    public void GansekiCarrierDiveReleasesOnlyAfterReachingTheTargetRow(
        int playerX, int sign, GansekiMineDeployment expected)
    {
        var carrier = PrepareGansekiCarrier(4, playerX);
        Assert.Equal(new Vector(128 - sign * 50, 16), carrier.Origin);
        Assert.Empty(engine.Entities.OfType<GansekiMine>());
        StepGansekiCarrier(carrier);
        CompleteSpawns();
        var mine = Assert.Single(engine.Entities.OfType<GansekiMine>());
        Assert.Equal(expected, mine.Deployment);
        StepGansekiCarrier(carrier, 47);
        Assert.Equal(157, carrier.Origin.Y.Floor());
        Assert.Equal(173, mine.Origin.Y.Floor());
        StepGansekiCarrier(carrier);
        Assert.Equal(new Vector(128 - sign * 26, 160), carrier.Origin);
        Assert.Equal(new Vector(128 - sign * 26, 176), mine.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign * 128), 3), carrier.Velocity);
        StepGansekiCarrier(mine);
        Assert.Equal(Vector.NULL_VECTOR, mine.Velocity);
        StepGansekiCarrier(carrier);
        StepGansekiCarrier(mine);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign * 640), FixedSingle.FromSubpixels(-128)), mine.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(-767), carrier.Velocity.Y);
        StepGansekiCarrier(carrier, 25);
        Assert.Equal(160, carrier.Origin.Y.Floor());
        StepGansekiCarrier(carrier);
        Assert.Equal(157, carrier.Origin.Y.Floor());
        Assert.Equal(176, mine.Origin.Y.Floor());
        carrier.Kill();
        Assert.False(mine.MarkedToRemove);
    }

    [Fact]
    public void GansekiCarrierDiveReplacesItselfAtTheOriginalAnchorAfterClimbing256Pixels()
    {
        var carrier = PrepareGansekiCarrier(4);
        StepGansekiCarrier(carrier);
        CompleteSpawns();
        StepGansekiCarrier(carrier, 159);
        Assert.Equal(255, 160 - carrier.Origin.Y.Floor());
        StepGansekiCarrier(carrier);
        Assert.Single(engine.Entities.OfType<GansekiCarrier>());
        Assert.False(carrier.MarkedToRemove);
        StepGansekiCarrier(carrier);
        Assert.True(carrier.MarkedToRemove);
        var successor = Assert.Single(engine.Entities.OfType<GansekiCarrier>(), c => c != carrier);
        Assert.True(successor.Spawning);
        Assert.Equal(new Vector(128, 160), successor.Origin);
        Assert.Equal(GansekiCarrierDeployment.Dive, successor.Deployment);
    }

    [Fact]
    public void GansekiCarrierDestructionReleasesTheMineInsteadOfCleaningItUp()
    {
        var carrier = PrepareGansekiCarrier(0);
        PrepareEnemyExplosion();
        CompleteSpawns();
        var mine = Assert.Single(engine.Entities.OfType<GansekiMine>());
        carrier.SmallHealthDropOdd = carrier.SmallAmmoDropOdd = 0;
        carrier.Break();
        Assert.True(carrier.MarkedToRemove);
        Assert.False(mine.MarkedToRemove);
        StepGansekiCarrier(mine);
        Assert.True(mine.CheckCollisionWithWorld);
    }

    [Fact]
    public void GansekiCarrierReversesAt128PixelsAndDropsAfterLosingItsMine()
    {
        var carrier = PrepareGansekiCarrier(0);
        CompleteSpawns();
        var mine = Assert.Single(engine.Entities.OfType<GansekiMine>());
        carrier.Origin = (255, 160);
        StepGansekiCarrier(carrier);
        Assert.Equal(Direction.RIGHT, carrier.Direction);
        StepGansekiCarrier(carrier);
        Assert.Equal(Direction.LEFT, carrier.Direction);
        Assert.Equal(FixedSingle.FromSubpixels(-128), carrier.Velocity.X);
        mine.Kill();
        StepGansekiCarrier(carrier);
        Assert.Equal(0, carrier.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(carrier, 24);
        Assert.Equal(4, carrier.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(carrier, 49);
        Assert.Equal(160, carrier.Origin.Y.Floor());
        Assert.Equal(Vector.NULL_VECTOR, carrier.Velocity);
        StepGansekiCarrier(carrier);
        Assert.Equal(FixedSingle.FromSubpixels(64), carrier.Velocity.Y);
        Assert.Equal((FixedSingle) 160 + FixedSingle.FromSubpixels(64), carrier.Origin.Y);
    }
}
