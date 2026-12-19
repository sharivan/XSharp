using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Caterkiller PrepareCaterkiller(int dx, int dy, bool leftWall = false)
    {
        Prepare(typeof(Caterkiller));
        var type = typeof(CaterkillerShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Floor();
        Target().Origin = (96 + dx, 100 + dy);
        Caterkiller actor = engine.Entities.Create<Caterkiller>(new
        {
            Origin = new Vector(96, 100),
            WallOnLeft = leftWall
        });
        actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();
        return actor;
    }

    private static void StepCaterkiller(Sprite sprite, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    [Theory]
    [InlineData(-48, -64, false, true)]
    [InlineData(47, 63, false, true)]
    [InlineData(-49, 0, true, false)]
    [InlineData(48, 0, true, false)]
    [InlineData(0, -65, false, false)]
    [InlineData(0, 64, false, false)]
    public void CaterkillerSamplesHalfOpenPlayerWindowsAfterItsFirstStep(int dx, int dy, bool shoots, bool dives)
    {
        var body = PrepareCaterkiller(dx, dy);
        Assert.False(body.UsesGenericController);
        Assert.Equal(6, body.CurrentAnimation.CurrentFrame);
        StepCaterkiller(body, 24);
        Assert.Equal(6, body.CurrentAnimation.CurrentFrame);
        StepCaterkiller(body);
        Assert.Equal(7, body.CurrentAnimation.CurrentFrame);
        StepCaterkiller(body, 7);
        Assert.Equal(new Vector(96, 100), body.Origin);
        Assert.Empty(engine.Entities.OfType<CaterkillerShot>());
        StepCaterkiller(body);
        Assert.Equal(new Vector(96, FixedSingle.FromSubpixels(100 * 256 + 192)), body.Origin);
        Assert.Equal(shoots ? 2 : 0, engine.Entities.OfType<CaterkillerShot>().Count());
        Assert.Equal(dives ? 40 : shoots ? 288 : 0, body.RemainingTicks);
        Assert.Equal(dives ? 0 : shoots ? 192 : -192, body.Velocity.Y * 256);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CaterkillerUsesPairedChargesThenTwoTickFlightPauseAndReturn(bool leftWall)
    {
        var body = PrepareCaterkiller(50, 0, leftWall);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        int sign = leftWall ? 1 : -1;
        Assert.Equal(leftWall ? Direction.RIGHT : Direction.LEFT, body.Direction);
        StepCaterkiller(body, 33);
        CompleteSpawns();
        var shots = engine.Entities.OfType<CaterkillerShot>().ToArray();
        Assert.Equal(2, shots.Length);
        foreach (bool lower in new[] { true, false })
        {
            var shot = Assert.Single(shots, candidate => candidate.Lower == lower);
            Assert.Same(body, shot.Owner.Target);
            Assert.Equal(5, shot.NativeProjectileId);
            Assert.Equal(3, (int)shot.ContactDamage);
            Assert.Equal(9, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
            StepCaterkiller(shot, 67);
            Assert.Equal(13, shot.CurrentAnimation.CurrentFrame);
            StepCaterkiller(shot);
            Assert.Equal(9, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
            int sy = lower ? 1 : -1;
            Vector start = new(96 + sign * 16, 100 + sy * 16 + (leftWall ? 0 : 1));
            Vector velocity = new(FixedSingle.FromSubpixels(sign * 425), FixedSingle.FromSubpixels(sy * 284));
            StepCaterkiller(shot);
            Assert.Equal(start, shot.Origin);
            Assert.Equal(velocity, shot.Velocity);
            Assert.Equal(67, shot.RemainingTicks);
            foreach (int frame in new[] { 17, 19, 19, 18, 18, 17, 17, 20, 20, 18, 18, 17 })
            {
                Assert.Equal(frame, shot.CurrentAnimation.CurrentFrame);
                var (width, height) = frame switch
                {
                    17 => (8, 8),
                    19 => (15, 31),
                    20 => (31, 15),
                    _ => (15, 15)
                };
                Assert.Equal((FixedSingle)width, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
                Assert.Equal((FixedSingle)height, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
                StepCaterkiller(shot);
            }
            StepCaterkiller(shot, 54);
            Assert.Equal(1, shot.RemainingTicks);
            Assert.Equal(start + velocity * 66, shot.Origin);
            StepCaterkiller(shot);
            Assert.Equal(48, shot.RemainingTicks);
            StepCaterkiller(shot, 47);
            Assert.Equal(start + velocity * 67, shot.Origin);
            Assert.Equal(velocity, shot.Velocity);
            StepCaterkiller(shot);
            Assert.Equal(start + velocity * 67, shot.Origin);
            Assert.Equal(Vector.NULL_VECTOR - velocity, shot.Velocity);
            StepCaterkiller(shot, 76);
            Assert.False(shot.MarkedToRemove);
            StepCaterkiller(shot);
            Assert.True(shot.MarkedToRemove);
        }
        Assert.Empty(cues);
        StepCaterkiller(body, 287);
        Assert.Equal(1, body.RemainingTicks);
        StepCaterkiller(body);
        Assert.Equal(-192, body.Velocity.Y * 256);
        StepCaterkiller(body);
        Assert.Equal(new Vector(96, 100), body.Origin);
        Assert.Equal(16, body.RemainingTicks);
        StepCaterkiller(body, 16);
        Assert.Equal(new Vector(96, 100), body.Origin);
    }

    [Theory]
    [InlineData(false, 112)]
    [InlineData(true, 64)]
    public void CaterkillerProbesTheWallAndAcceleratesOnlyAfterTheWindup(bool leftWall, int wallX)
    {
        var body = PrepareCaterkiller(0, 0, leftWall);
        for (int y = 64; y < 160; y += 16)
            engine.World.ForegroundLayout.AddMap((wallX, y), CollisionData.SOLID);
        StepCaterkiller(body, 33);
        Vector start = body.Origin;
        StepCaterkiller(body, 40);
        Assert.Equal(start, body.Origin);
        Assert.Equal(0, body.RemainingTicks);
        StepCaterkiller(body);
        Assert.Equal(5, body.Velocity.Y * 256);
        Assert.Equal(start + (0, FixedSingle.FromSubpixels(5)), body.Origin);
        StepCaterkiller(body, 3);
        Assert.Equal(4, body.GetAnimation(1).CurrentFrame);
        Assert.Equal(start + (0, FixedSingle.FromSubpixels(50)), body.Origin);
        Assert.Empty(engine.Entities.OfType<CaterkillerShot>());
    }

    [Fact]
    public void CaterkillerChargeFollowsOwnerAndRetiresAtTheDrawBoundary()
    {
        var body = PrepareCaterkiller(50, 0);
        StepCaterkiller(body, 33);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<CaterkillerShot>(), s => s.Lower);
        body.Origin = (engine.Camera.Left - 32, 100);
        StepCaterkiller(shot);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(body.Origin, shot.Origin);
        body.Origin -= (1, 0);
        StepCaterkiller(shot);
        Assert.True(shot.MarkedToRemove);
    }

    [Fact]
    public void CaterkillerLosesWallDuringDiveThenRestoresItsCruiseSpeed()
    {
        var body = PrepareCaterkiller(0, 0);
        StepCaterkiller(body, 74);
        Vector stopped = body.Origin;
        Assert.Equal(40, body.RemainingTicks);
        StepCaterkiller(body, 39);
        Assert.Equal(1, body.RemainingTicks);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        StepCaterkiller(body);
        Assert.Equal(stopped, body.Origin);
        Assert.Equal(-192, body.Velocity.Y * 256);
        StepCaterkiller(body);
        Assert.Equal(new Vector(96, 100), body.Origin);
        Assert.Equal(16, body.RemainingTicks);
    }

    [Theory]
    [InlineData(0x7f, false)]
    [InlineData(0x80, true)]
    [InlineData(0xff, true)]
    public void CaterkillerImportReadsOnlyTheWallSide(ushort placement, bool wallOnLeft)
    {
        Prepare(typeof(Caterkiller));
        var body = Assert.IsType<Caterkiller>(ContentEnemyRegistration.Create(engine, Caterkiller.Data, placement, (96, 100)));
        Assert.Equal(wallOnLeft, body.WallOnLeft);
        Assert.Equal((ushort)0, body.Subtype);
    }

    private sealed class CaterkillerAttack(byte weaponIndex) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex => weaponIndex;
        public bool UsesOriginalWeaponDamage => true;
    }

    [Theory]
    [InlineData(7)]
    [InlineData(16)]
    [InlineData(24)]
    public void CaterkillerSpecialHitReplacesLethalDamageAndLeavesOneHpAfterCountdown(byte index)
    {
        var body = PrepareCaterkiller(50, 0);
        var attack = new CaterkillerAttack(index) { Alive = true };
        Assert.Equal((FixedSingle)3, body.ResolvePersistentWeaponDamage(new CaterkillerAttack(0), 1));
        Assert.Equal((FixedSingle)5, body.ResolvePersistentWeaponDamage(new CaterkillerAttack(1), 1));
        attack.Hurt(body, 1);
        Assert.Equal(32, (int)body.Health);
        StepCaterkiller(body, 48);
        Assert.Equal(new Vector(96, 100), body.Origin);
        Assert.Equal(32, (int)body.Health);
        Assert.Equal(0, body.RemainingTicks);
        StepCaterkiller(body);
        Assert.Equal(1, (int)body.Health);
        Assert.Equal(27, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<CaterkillerShot>());
    }

    [Fact]
    public void CaterkillerOrphansDisappearOnBodyDeathWithoutExtraExplosions()
    {
        var body = PrepareCaterkiller(50, 0);
        PrepareEnemyExplosion();
        StepCaterkiller(body, 33);
        CompleteSpawns();
        var shots = engine.Entities.OfType<CaterkillerShot>().ToArray();
        Assert.Equal(2, shots.Length);
        StepCaterkiller(shots[0], 70);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        body.Break();
        foreach (var shot in shots)
        {
            StepCaterkiller(shot);
            Assert.True(shot.MarkedToRemove);
        }
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        Assert.Equal(0x23, Assert.Single(cues).Command);
    }
}
