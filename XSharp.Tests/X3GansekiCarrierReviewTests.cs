using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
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

    private GansekiCarrier PrepareLoadedRockCarrier(int targetX = 200, int targetY = 80)
    {
        const string sheet = nameof(GansekiCarrierRock);
        PrepareFacingSprite<GansekiCarrierRock>(sheet, "Rock", 1);
        Get<Dictionary<string, int>>("precachedPalettesByName")[sheet] = 0;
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
