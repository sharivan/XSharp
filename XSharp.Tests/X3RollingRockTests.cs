using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private RollingRock PlaceRollingRock(RockRelease release, int y = 168, int x = 128)
    {
        Floor();
        Target().Origin = (88, 120);
        const string key = nameof(GansekiCarrierRock);
        PrepareFacingSprite<RollingRock>(key, "Rock", 8);
        Get<Dictionary<string, int>>("precachedPalettesByName")[key] = 0;
        var shake = typeof(X3MovieShake);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shake.AssemblyQualifiedName!] = new(shake) { Called = true };
        EnableX3ProjectileSlots();
        ReserveCarrierRecords(0, effects: true);
        var rock = engine.Entities.Create<RollingRock>(new { Release = release, Origin = new Vector(x, y) }).Target;
        rock.Spawn();
        rock.NotifySpawn();
        rock.PostSpawn();
        return rock;
    }

    [Theory]
    [InlineData(-113, -113, false)]
    [InlineData(-112, 112, true)]
    [InlineData(112, -112, true)]
    [InlineData(111, 200, true)]
    [InlineData(200, 111, true)]
    [InlineData(112, 112, false)]
    public void RollingRockTestsEitherAxisBeforeThe24UpdateWarning(int dx, int dy, bool release)
    {
        var rock = PlaceRollingRock(RockRelease.Left);
        engine.Player.Origin = rock.Origin + (dx, dy);
        StepGansekiCarrier(rock);
        engine.Player.Origin = (400, 400);
        StepGansekiCarrier(rock, 23);
        Assert.Equal(Vector.NULL_VECTOR, rock.Velocity);
        Assert.False(rock.Visible);
        StepGansekiCarrier(rock);
        Assert.Equal(new Vector(128, 168), rock.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(release ? -16 : 0), rock.Velocity.X);
        Assert.False(rock.Visible);
        StepGansekiCarrier(rock);
        Assert.Equal(release, rock.Visible);
        Assert.Equal(128 + FixedSingle.FromSubpixels(release ? -21 : 0), rock.Origin.X);
    }

    [Theory]
    [InlineData(RockRelease.Left, -1, 8)]
    [InlineData(RockRelease.Right, 1, 2)]
    public void RollingRockAcceleratesAndAdvancesTheSelectedSpin(RockRelease direction, int sign, int pose)
    {
        var rock = PlaceRollingRock(direction);
        StepGansekiCarrier(rock, 25);
        for (int i = 1; i <= 12; i++)
        {
            StepGansekiCarrier(rock);
            Assert.Equal(FixedSingle.FromSubpixels(sign * (16 + 5 * i)), rock.Velocity.X);
            Assert.Equal(i < 12 ? 1 : pose, rock.RockFrame);
            Assert.Equal(rock.RockFrame - 1, rock.CurrentAnimation.CurrentFrame);
            Assert.True(rock.Landed);
        }
    }

    [Fact]
    public void RollingRockWallComplementsBothMotionBytes()
    {
        var rock = PlaceRollingRock(RockRelease.Right, x: 136);
        engine.World.ForegroundLayout.AddMap((160, 160), CollisionData.SOLID);
        StepGansekiCarrier(rock, 25);
        int tick = 0;
        while (++tick < 20 && rock.Velocity.X > 0) StepGansekiCarrier(rock);
        int reflected = ~(16 + 5 * (tick - 1));
        Assert.Equal(FixedSingle.FromSubpixels(reflected), rock.Velocity.X);
        StepGansekiCarrier(rock);
        Assert.Equal(FixedSingle.FromSubpixels(reflected - 4), rock.Velocity.X);
        Assert.Single(engine.Entities.OfType<X3MovieShake>());
    }

    [Theory]
    [InlineData(50, -5)]
    [InlineData(200, 5)]
    public void RollingRockFlatLandingChoosesThePlayerSide(int playerX, int acceleration)
    {
        var rock = PlaceRollingRock(RockRelease.Drop, 128);
        engine.Player.Origin = (playerX, 128);
        StepGansekiCarrier(rock, 26);
        Assert.Equal(new Vector(128, 128.125), rock.Origin);
        for (int i = 0; i < 40 && !rock.Landed; i++) StepGansekiCarrier(rock);
        Assert.True(rock.Landed);
        Assert.Equal(Vector.NULL_VECTOR, rock.Velocity);
        Assert.Single(engine.Entities.OfType<X3MovieShake>());
        StepGansekiCarrier(rock);
        Assert.Equal(FixedSingle.FromSubpixels(acceleration), rock.Velocity.X);
    }

    [Fact]
    public void RollingRockChangesReceiverOnThePatchUpdateAndBreaksOnTheNextDispatch()
    {
        var rock = PlaceRollingRock(RockRelease.Right);
        for (byte i = 0; i < 38; i++)
        {
            var hit = new GansekiMineAttack(OriginalGame.X3, i) { Alive = true };
            hit.Hurt(rock, 1);
            Assert.Equal(i is not (8 or 12 or 21 or 30), hit.Reflected);
        }
        Assert.Equal(32, rock.Health.Floor());
        StepGansekiCarrier(rock, 25);
        new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true }.Hurt(rock, 1);
        Assert.Equal(2, rock.Health.Floor());
        new GansekiMineAttack(OriginalGame.X3, 0) { Alive = true }.Hurt(rock, 1);
        Assert.False(rock.MarkedToRemove);
        StepGansekiCarrier(rock);
        Assert.True(rock.MarkedToRemove);
    }

    [Theory]
    [InlineData(591, false)]
    [InlineData(592, true)]
    public void RollingRockUsesDistanceFromPlacementEvenWhenOffscreen(int distance, bool retired)
    {
        var rock = PlaceRollingRock(RockRelease.Left);
        rock.Origin += (distance, 0);
        StepGansekiCarrier(rock);
        Assert.Equal(retired, rock.MarkedToRemove);
    }
}
