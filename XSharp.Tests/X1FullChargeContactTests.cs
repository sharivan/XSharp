using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1FullChargeUsesTheOverlappingReceiverAndDefersImpactUntilTheNextUpdate(bool slots)
    {
        PrepareEventSpawning();
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UseOriginalObjectSlots = slots;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var body = PrepareNativeFlammingle((20, 100));
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        engine.Player.Direction = Direction.RIGHT;
        var shot = (X1FullCharge)engine.ShootCharged(engine.Player, engine.Player.Origin, 42).Target;
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        shot.CheckTouchingEntities = shot.KillOnOffscreen = false;
        var pool = slots ? SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool : null;
        for (int i = 0; i <= 6; i++)
        {
            TickRecoveryActor(shot);
            if (slots)
                Assert.Equal(i == 0 ? 2 : 0, pool!.ReadRetainedByte(shot.Index, 0x30));
        }

        // A lethal hit sets the contact words but leaves this projectile
        // available to the next receiver. Keep the same launch speed.
        shot.Origin = (98, 148);
        var target = new Jamminger { Health = 2, Origin = (98, 124) };
        Assert.True(shot.CanHit(target));
        shot.NotifyHit(target, 4);
        Assert.True(shot.Damage > 0);
        if (slots)
        {
            Assert.Equal(0, pool!.ReadRetainedByte(shot.Index, 0x30));
            Assert.Equal(98, pool.ReadRetainedWord(shot.Index, 0x33));
            Assert.Equal(134, pool.ReadRetainedWord(shot.Index, 0x35));
        }
        for (int i = 0; i < 3; i++)
            TickRecoveryActor(shot);
        Assert.Equal(new Vector(122, 148), shot.Origin);

        // The projectile's wide cell touches only the lower part. The union
        // extends two pixels farther left and would give an X one pixel short.
        body.Origin = (100.484375, 100.73828125);
        Vector start = (78, 148);
        shot.Origin = start;
        Assert.True(shot.CanHit(body));
        shot.Hit(body);
        Assert.Equal((FixedSingle)4, body.Health);
        Assert.Equal(start, shot.Origin);
        Assert.False(shot.Hitting);
        if (slots)
        {
            Assert.Equal(1, pool!.ReadRetainedByte(shot.Index, 0x30));
            Assert.Equal(97, pool.ReadRetainedWord(shot.Index, 0x33));
            Assert.Equal(133, pool.ReadRetainedWord(shot.Index, 0x35));
        }

        body.Origin += (30, 10);
        for (int i = 0; i < 8; i++)
        {
            TickRecoveryActor(shot);
            Assert.True(shot.Hitting);
            Assert.False(shot.MarkedToRemove);
            Assert.Equal(new Vector(97, 133), shot.Origin);
            if (slots)
                Assert.Equal(2, pool!.ReadRetainedByte(shot.Index, 0x30));
        }
        TickRecoveryActor(shot);
        Assert.True(shot.MarkedToRemove);
    }
}
