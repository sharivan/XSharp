using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private BusterLemon LaunchX1ContactLemon(bool slots, bool dash, out Flammingle body)
    {
        PrepareEventSpawning();
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UseOriginalObjectSlots = slots;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        body = PrepareNativeFlammingle((20, 100));
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var type = typeof(X1LemonImpact);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.Player.Direction = Direction.RIGHT;
        var shot = (BusterLemon)engine.ShootLemon(engine.Player, engine.Player.Origin, dash, 42).Target;
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        shot.CheckTouchingEntities = shot.KillOnOffscreen = false;
        return shot;
    }

    [Theory]
    [InlineData(true, true, 95, 108, 98)]  // base
    [InlineData(true, true, 93, 85, 96)]   // head
    [InlineData(true, true, 95, 92, 95)]   // both, head checked first
    [InlineData(false, true, 95, 108, 98)]
    [InlineData(false, false, 95, 108, 98)]
    public void X1LemonContactUsesTheActualFlammingleRegion(bool slots, bool dash, int x, int y, int impactX)
    {
        // Translated from the post-capsule contacts. The projectile keeps
        // its own origin, while the next $09 effect uses the recorded point.
        var shot = LaunchX1ContactLemon(slots, dash, out var body);
        var start = new Vector(x, y);
        shot.Origin = start;
        Assert.True(shot.CanHit(body));
        shot.Hit(body);
        Assert.Equal((FixedSingle)(dash ? 6 : 7), body.Health);
        Assert.Equal(start, shot.Origin);
        Assert.Equal(LemonState.EXPLODING, shot.State);
        var expected = new Vector(impactX, y);
        Assert.Equal<Vector?>(expected, shot.PendingX1Impact);
        if (slots)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
            Assert.Equal(impactX, pool.ReadRetainedWord(shot.Index, 0x33));
            Assert.Equal(y, pool.ReadRetainedWord(shot.Index, 0x35));
        }
        TickRecoveryActor(shot);
        Assert.Equal(expected, Assert.Single(engine.Entities.OfType<X1LemonImpact>()).Origin);
    }

    [Theory]
    [InlineData(2, 0)] // two lethal contacts
    [InlineData(4, 1)] // the later receiver survives
    public void X1LemonContactUsesTheLastReceiverBeforeReturningTheShotSlot(int health, int excluded)
    {
        // $1228 contacts the base in $0EE8, then the Jamminger in $0F28.
        // Translate by (-3241, -503) to stay inside the test camera.
        var shot = LaunchX1ContactLemon(true, true, out var body);
        body.Health = 2;
        shot.Origin = (93, 117);
        shot.Hit(body);
        Assert.Equal(FixedSingle.ZERO, body.Health);
        Assert.True(shot.Damage > 0);
        Assert.Equal<Vector?>(new Vector(97, 117), shot.PendingX1Impact);
        var later = new Jamminger { Health = health, Origin = (90.890625, 126.2109375) };
        Assert.True(shot.CanHit(later));
        shot.NotifyHit(later, 2);
        Assert.Equal(new Vector(93, 117), shot.Origin);
        Assert.Equal<Vector?>(new Vector(93, 121), shot.PendingX1Impact);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        Assert.Equal(93, pool.ReadRetainedWord(shot.Index, 0x33));
        Assert.Equal(121, pool.ReadRetainedWord(shot.Index, 0x35));
        Assert.Equal(excluded, pool.ReadRetainedByte(shot.Index, 0x30));
        Assert.Equal(excluded == 0, shot.Damage > 0);
        TickRecoveryActor(shot);
        var effect = Assert.Single(engine.Entities.OfType<X1LemonImpact>());
        Assert.Equal(new Vector(93, 121), effect.Origin);
        Assert.Equal(0x1228, effect.SourceShot);
    }
}
