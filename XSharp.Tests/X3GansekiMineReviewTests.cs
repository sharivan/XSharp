using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class GansekiMineAttack(OriginalGame game, byte column) : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => game;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => true;
        public bool Reflected { get; private set; }
        public override void Reflect() => Reflected = true;
        public bool HitNotified { get; private set; }
        protected override void OnHit(Enemy enemy, FixedSingle damage) => HitNotified = true;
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
        var shake = typeof(X3MovieShake);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shake.AssemblyQualifiedName!] = new(shake) { Called = true };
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
        // $02:D636 hides it before $02:D58A retires it.
        Assert.False(mine.Visible);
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
    public void GansekiMineDropSnapsWithLookaheadAndStartsVerticalPulseAndThreeFragments()
    {
        Floor();
        var mine = PlaceGansekiMine(2);
        mine.Origin = (100.5, 100.75);
        StepGansekiMine(mine, 17);
        Assert.Equal(new Vector(100.5, 168.75), mine.Origin);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        StepGansekiMine(mine);
        Assert.Equal(new Vector(100.5, 174.75), mine.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-511), mine.Velocity.Y);
        CompleteSpawns();
        var debris = engine.Entities.OfType<X3ShatterPiece>().OrderBy(p => p.Index).ToArray();
        Assert.Equal(new[] { 8, 9, 10 }, debris.Select(p => p.CurrentAnimation.CurrentFrame));
        Assert.All(debris, p => Assert.Equal(new Vector(100, 174), p.Origin));
        var pulse = Assert.Single(engine.Entities.OfType<X3MovieShake>());
        Assert.Equal(Vector.NULL_VECTOR, pulse.CameraShakeOffset);
        StepGansekiMine(mine);
        Assert.Equal(new Vector(100.5, 174.75 - FixedSingle.FromSubpixels(447)), mine.Origin);
        pulse.AdvancePulse();
        Assert.Equal(new Vector(0, 3), pulse.CameraShakeOffset);
        for (int tick = 3; tick <= 32; tick++)
        {
            pulse.AdvancePulse();
            Assert.Equal(tick < 32 && tick % 2 == 0 ? new Vector(0, 3) : Vector.NULL_VECTOR, pulse.CameraShakeOffset);
        }
        Assert.False(pulse.CameraShakeActive);
    }

    [Theory]
    [InlineData(0, 99.25, 64, 97.75, 84, 639)]
    [InlineData(1, 109.25, 128, 110.75, 128, -641)]
    public void GansekiMineWallWinsAtCornerAndSmokeUsesIncomingDirection(
        int source, double initial, int wallX, double corrected, int smokeX, int rebound)
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((wallX, 160), CollisionData.SOLID);
        var mine = PlaceGansekiMine((ushort)source);
        mine.Origin = (initial, 174.5);
        StepGansekiMine(mine);
        Assert.Equal(new Vector(corrected, 174.25), mine.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(rebound), mine.Velocity.X);
        Assert.Equal((FixedSingle)(-0.25), mine.Velocity.Y);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        CompleteSpawns();
        var smoke = Assert.Single(engine.Entities.OfType<SpriteEffect>());
        Assert.Equal(new Vector(smokeX, 174), smoke.Origin);
        Assert.False(smoke.Visible);
        var pulse = Assert.Single(engine.Entities.OfType<X3MovieShake>());
        pulse.AdvancePulse();
        Assert.Equal(new Vector(3, 0), pulse.CameraShakeOffset);
        for (int i = 1; i <= 36; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)i);
            smoke.PreThink();
            smoke.DoFrame();
            smoke.PostThink();
            Assert.Equal(new Vector(smokeX, 174 - i * 0.5), smoke.Origin);
            Assert.Equal(4 + i / 12, smoke.CurrentAnimation.CurrentFrame);
            Assert.False(smoke.MarkedToRemove);
        }
        smoke.PreThink();
        smoke.DoFrame();
        smoke.PostThink();
        Assert.True(smoke.MarkedToRemove);
    }

    [Theory]
    [InlineData(CollisionData.SLOPE_16_8, 12)]
    [InlineData(CollisionData.SLOPE_8_0, 4)]
    [InlineData(CollisionData.SLOPE_8_16, 12)]
    [InlineData(CollisionData.SLOPE_0_8, 4)]
    [InlineData(CollisionData.SLOPE_16_12, 14)]
    [InlineData(CollisionData.SLOPE_0_4, 2)]
    public void GansekiMineUsesCorrectedCenterOnInclines(CollisionData tile, int height)
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 144), tile);
        var mine = PlaceGansekiMine(2);
        mine.Origin = (103.25, 144 + height - 25 + 0.5);
        StepGansekiMine(mine);
        Assert.Equal(new Vector(103.25, 144 + height - 18 + 0.5), mine.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-511), mine.Velocity.Y);
    }

    [Fact]
    public void GansekiMineWallEffectCanFailWithoutCancellingTheReversal()
    {
        Floor();
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(9000 + i, out _));
        var mine = PlaceGansekiMine(1);
        engine.World.ForegroundLayout.AddMap((128, 96), CollisionData.SOLID);
        mine.Origin = (109, 100);
        StepGansekiMine(mine);
        Assert.Equal(new Vector(110.5, 99.75), mine.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-641), mine.Velocity.X);
        Assert.Empty(engine.Entities.OfType<SpriteEffect>());
        Assert.Single(engine.Entities.OfType<X3MovieShake>());
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    public void GansekiMineReflectsVisitingBustersAndStillBreaksOnAPunch(OriginalGame game)
    {
        Floor();
        var mine = PlaceGansekiMine(1);
        for (byte column = 0; column <= 3; column++)
        {
            var buster = new VisitingBuster(game, column) { Alive = true };
            Assert.Equal((FixedSingle) 0, mine.ResolvePersistentWeaponDamage(buster, 4));
            buster.Hurt(mine, 4);
            Assert.True(buster.Reflected);
            Assert.Equal((FixedSingle) 5, mine.Health);
        }
        new GansekiMineAttack(OriginalGame.X3, 25) { Alive = true }.Hurt(mine, 1);
        Assert.True(mine.Health <= 0);
    }

    [Fact]
    public void GansekiMineReflectsOnlyTheHighBitResponsesInReceiver0C()
    {
        Floor();
        var mine = PlaceGansekiMine(1);
        for (byte i = 0; i < 38; i++)
        {
            if (i is 25 or 26 or 34 or 35 or 36) continue;
            var hit = new GansekiMineAttack(OriginalGame.X3, i) { Alive = true };
            hit.Hurt(mine, 1);
            Assert.Equal(i is not (8 or 12 or 17 or 21 or 30), hit.Reflected);
            Assert.False(hit.HitNotified);
            Assert.Equal((FixedSingle)5, mine.Health);
        }
    }

    [Theory]
    [InlineData(303, 159, false)]
    [InlineData(304, 160, true)]
    public void GansekiMineThrownDestructionWaitsForNextDispatchAndRollsRowSix(
        ushort seed, int roll, bool life)
    {
        Floor();
        PrepareEnemyExplosion();
        PrepareDropSheet(typeof(LifeUp));
        var mine = PlaceGansekiMine(1);
        engine.RNG.UpdateSeed(seed);
        var hit = new GansekiMineAttack(OriginalGame.X3, 25) { Alive = true };
        hit.Hurt(mine, 1);
        Assert.True(hit.HitNotified);
        Assert.False(mine.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        StepGansekiMine(mine);
        Assert.True(mine.MarkedToRemove);
        Assert.Equal(roll, engine.RNG.Value & 255);
        Assert.Equal(life ? 1 : 0, engine.Entities.OfType<LifeUp>().Count());
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(p => p.Index).ToArray();
        CompleteSpawns();
        Assert.Equal(new[] { 11, 12, 13, 13 }, pieces.Select(p => p.CurrentAnimation.CurrentFrame));
    }

    [Fact]
    public void GansekiMineRepeatedImpactsReuseTheSameTwoCameraClocks()
    {
        Floor();
        PlaceGansekiMine(1);
        engine.BeginX3ImpactShake(horizontal: true);
        engine.BeginX3ImpactShake(horizontal: true);
        var shake = Assert.Single(engine.Entities.OfType<X3MovieShake>());
        shake.NotifySpawn();
        shake.PostSpawn();
        shake.PreThink();
        shake.DoFrame();
        Assert.Equal(Vector.NULL_VECTOR, shake.CameraShakeOffset);
        shake.AdvancePulse();
        Assert.Equal(new Vector(3, 0), shake.CameraShakeOffset);
        engine.BeginX3ImpactShake(horizontal: false);
        Assert.Equal(new Vector(3, 0), shake.CameraShakeOffset);
        shake.AdvancePulse();
        Assert.Equal(new Vector(0, 3), shake.CameraShakeOffset);
        Assert.Same(shake, Assert.Single(engine.Entities.OfType<X3MovieShake>()));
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
