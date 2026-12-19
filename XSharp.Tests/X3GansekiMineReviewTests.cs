using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class GansekiMineAttack(OriginalGame game, byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => game;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => true;
    }

    [Fact]
    public void GansekiMineOnlyTakesDamageFromTheFivePositiveColumnsOfReceiver0C()
    {
        var mine = new GansekiMine();
        for (byte i = 0; i < 38; i++)
        {
            var hit = new GansekiMineAttack(OriginalGame.X3, i);
            int expected = i is 25 or 26 or 34 or 35 or 36 ? 16 : 0;
            Assert.Equal((FixedSingle) expected, mine.ResolvePersistentWeaponDamage(hit, 9));
            Assert.Equal((FixedSingle) 0, mine.ResolvePersistentWeaponDamage(hit, 0));
        }
        Assert.Equal((FixedSingle) 9, mine.ResolvePersistentWeaponDamage(new GansekiMineAttack(OriginalGame.X2, 25), 9));
        Assert.Equal((FixedSingle) 9, mine.ResolvePersistentWeaponDamage(new GansekiMineAttack(OriginalGame.X3, 38), 9));
    }

    private GansekiMine PlaceGansekiMine(ushort placement)
    {
        var definition = Prepare(typeof(GansekiMine));
        ContentEnemyRegistration.Register(engine.Content, OriginalGame.X3, [definition]);
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x1B, engine, placement, (100, 100), out var actor));
        var mine = Assert.IsType<GansekiMine>(actor);
        Assert.Equal((ushort) 0, mine.Subtype);
        mine.Spawn();
        mine.CreateResources();
        mine.NotifySpawn();
        mine.PostSpawn();
        return mine;
    }

    private static void StepGansekiMine(GansekiMine mine, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            mine.PreThink();
            mine.DoFrame();
            mine.PostThink();
        }
    }

    [Theory]
    [InlineData(0, -1, 4, 1)]
    [InlineData(1, 1, 6, 3)]
    public void GansekiMineThrowsIntegrateBeforeContactAndRollInOppositeOrders(int source, int sign, int period, int image)
    {
        Floor();
        var mine = PlaceGansekiMine((ushort) source);
        Assert.False(mine.UsesGenericController);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign * 640), FixedSingle.FromSubpixels(-128)), mine.Velocity);
        StepGansekiMine(mine);
        var speed = new Vector(FixedSingle.FromSubpixels(sign * 640), FixedSingle.FromSubpixels(-64));
        Assert.Equal(speed, mine.Velocity);
        Assert.Equal(new Vector(100, 100) + speed, mine.Origin);
        StepGansekiMine(mine);
        Assert.Equal((FixedSingle) 0, mine.Velocity.Y);
        StepGansekiMine(mine, period - 3);
        Assert.Equal(0, mine.CurrentAnimation.CurrentFrame);
        StepGansekiMine(mine);
        Assert.Equal(image, mine.CurrentAnimation.CurrentFrame);
        StepGansekiMine(mine, 18 - period);
        Assert.Equal((FixedSingle) 4, mine.Velocity.Y);
        StepGansekiMine(mine);
        Assert.Equal((FixedSingle) 4, mine.Velocity.Y);
    }

    [Theory]
    [InlineData(0x80, GansekiMineDeployment.CarriedLeft, -640, -128)]
    [InlineData(0x81, GansekiMineDeployment.CarriedRight, 640, -128)]
    [InlineData(0x82, GansekiMineDeployment.CarriedDrop, 0, 0)]
    public void GansekiMineWaitsForCarrierThenMovesOnTheFollowingTick(
        int source, GansekiMineDeployment deployment, int vx, int vy)
    {
        Floor();
        var mine = PlaceGansekiMine((ushort) source);
        Assert.Equal(deployment, mine.Deployment);
        StepGansekiMine(mine, 7);
        Assert.Equal(new Vector(100, 100), mine.Origin);
        Assert.Equal(Vector.NULL_VECTOR, mine.Velocity);
        mine.Release();
        StepGansekiMine(mine);
        Assert.Equal(new Vector(100, 100), mine.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy)), mine.Velocity);
        if (deployment == GansekiMineDeployment.CarriedRight) Assert.Equal(Direction.RIGHT, mine.Direction);
        StepGansekiMine(mine);
        Assert.Equal(new Vector(100, 100) +
            new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy + 64)), mine.Origin);
    }

    [Fact]
    public void GansekiMinePlacedDropReboundsThenAcceleratesLeftOnFlatGround()
    {
        Floor();
        var mine = PlaceGansekiMine(2);
        Assert.Equal(GansekiMineDeployment.Drop, mine.Deployment);
        Assert.Equal(new Vector(0, 4), mine.Velocity);
        StepGansekiMine(mine);
        Assert.Equal(new Vector(100, 104), mine.Origin);
        for (int i = 0; i < 32 && mine.Velocity.Y > 0; i++)
            StepGansekiMine(mine);
        Assert.Equal(FixedSingle.FromSubpixels(-511), mine.Velocity.Y);
        for (int i = 0; i < 32 && mine.Velocity.Y != 0; i++)
            StepGansekiMine(mine);
        Assert.Equal(Vector.NULL_VECTOR, mine.Velocity);
        StepGansekiMine(mine);
        Assert.Equal(Vector.NULL_VECTOR, mine.Velocity);
        StepGansekiMine(mine);
        Assert.Equal(FixedSingle.FromSubpixels(-64), mine.Velocity.X);
        StepGansekiMine(mine, 9);
        Assert.Equal(FixedSingle.FromSubpixels(-640), mine.Velocity.X);
        StepGansekiMine(mine);
        Assert.Equal(FixedSingle.FromSubpixels(-640), mine.Velocity.X);
    }

    [Fact]
    public void GansekiMineCarrierDropStaysAtRestOnFlatGround()
    {
        Floor();
        var mine = PlaceGansekiMine(0x82);
        mine.Release();
        StepGansekiMine(mine, 40);
        Assert.Equal(Vector.NULL_VECTOR, mine.Velocity);
        Assert.True(mine.Landed);
        Assert.Equal((FixedSingle) 100, mine.Origin.X);
        var rest = mine.Origin;
        StepGansekiMine(mine, 5);
        Assert.Equal(rest, mine.Origin);
    }

    [Fact]
    public void GansekiMineWallImpactComplementsVelocityBeforeTheNextStep()
    {
        Floor();
        for (int y = 0; y < 192; y += 16)
            engine.World.ForegroundLayout.AddMap((128, y), CollisionData.SOLID);
        var mine = PlaceGansekiMine(1);
        for (int i = 0; i < 8 && mine.Velocity.X > 0; i++)
            StepGansekiMine(mine);
        Assert.Equal(FixedSingle.FromSubpixels(-641), mine.Velocity.X);
        Assert.Equal(0, mine.CurrentAnimation.CurrentFrame);
        var wall = mine.Origin.X;
        StepGansekiMine(mine);
        Assert.Equal(wall + FixedSingle.FromSubpixels(-641), mine.Origin.X);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    public void GansekiMineUsesExclusiveRightBoundaryForSilentRetirement(int source, bool removed)
    {
        Floor();
        var mine = PlaceGansekiMine((ushort) source);
        mine.Origin = (engine.Camera.Left.Floor() + 319, 100);
        StepGansekiMine(mine);
        Assert.True(mine.Visible);
        Assert.False(mine.MarkedToRemove);
        mine.Origin = (engine.Camera.Left.Floor() + 320, 100);
        StepGansekiMine(mine);
        Assert.Equal(removed, mine.MarkedToRemove);
        if (!removed)
        {
            Assert.False(mine.Visible);
            Assert.True(mine.IgnoreShots);
        }
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
    }

    [Fact]
    public void GansekiMinePlacedDeathRecreatesOnlyAfterTheFullDelay()
    {
        Floor();
        PrepareEnemyExplosion();
        var mine = PlaceGansekiMine(2);
        StepGansekiMine(mine);
        Target().Hurt(mine, 5);
        Assert.False(mine.MarkedToRemove);
        Assert.False(mine.Visible);
        Assert.True(mine.IgnoreShots);
        Assert.Equal((FixedSingle) 0, mine.ContactDamage);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        StepGansekiMine(mine, 119);
        Assert.Single(engine.Entities.OfType<GansekiMine>());
        Assert.False(mine.MarkedToRemove);
        StepGansekiMine(mine);
        Assert.True(mine.MarkedToRemove);
        var replacement = Assert.Single(engine.Entities.OfType<GansekiMine>(), other => other != mine);
        Assert.True(replacement.Spawning);
        Assert.True(replacement.Respawnable);
        Assert.False(mine.SpawnOnNear);
        Assert.Equal(GansekiMineDeployment.Drop, replacement.Deployment);
        Assert.Equal(new Vector(100, 100), replacement.Origin);
        replacement.NotifySpawn();
        replacement.PostSpawn();
        Assert.Equal(new Vector(0, 4), replacement.Velocity);
        Assert.Equal((FixedSingle) 5, replacement.Health);
    }
}
