using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 1, 15)]   // USA Rev 1, translated by (-1620, -2166).
    [InlineData(false, 1, 15)]  // No native slot pool.
    [InlineData(true, -1, 15)]  // Mirrored muzzle.
    [InlineData(true, 1, 24)]   // First overlap on the visible visit, inclusive edge.
    public void X1FullChargeMuzzleAdmitsAnAlreadyOverlappingReceiver(bool slots, int sign, int gap)
    {
        PrepareEventSpawning();
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UseOriginalObjectSlots = slots;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        Prepare(typeof(LadderYadder));
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var player = Target();
        player.Direction = sign > 0 ? Direction.RIGHT : Direction.LEFT;
        player.Origin = (100 - 27 * sign, 108 + gap);
        var body = (LadderYadder)Spawn(typeof(LadderYadder));
        body.UpdatePartition(true);
        var shot = Assert.IsType<X1FullCharge>(engine.ShootCharged(player, player.Origin, 6).Target);
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        var pool = slots ? SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool : null;
        var hits = new List<FixedSingle>();
        body.TakeDamageEvent += (_, attacker, damage) =>
        {
            Assert.Same(shot, attacker);
            hits.Add(damage);
        };

        // $83:8C52 suppresses the hidden muzzle. Exercise the real touch
        // dispatcher rather than calling Hit or NotifyHit on the receiver.
        TickRecoveryActor(shot);
        Assert.Equal(new Vector(100 - 2 * sign, 100 + gap), shot.Origin);
        Assert.False(shot.Visible);
        Assert.False(shot.CanHit(body));
        Assert.Equal((FixedSingle)3, body.Health);
        Assert.Empty(hits);
        if (slots)
            Assert.Equal(2, pool!.ReadRetainedByte(shot.Index, 0x30));

        // Both positions advance. The gun tracks integer X and keeps its Y.
        player.Origin += (3 * sign, -2);
        body.Origin += (0, 1);
        body.UpdatePartition(true);
        TickRecoveryActor(shot);
        Assert.Equal(new Vector(100 + sign, 100 + gap), shot.Origin);
        Assert.True(shot.Visible);
        Assert.Equal(FixedSingle.ZERO, body.Health);
        Assert.Equal((FixedSingle)4, Assert.Single(hits));
        Assert.True(body.MarkedToRemove);
        Assert.True(shot.Damage > 0);
        Assert.False(shot.Hitting);
        if (slots)
        {
            Assert.Equal(0, pool!.ReadRetainedByte(shot.Index, 0x30));
            Assert.Equal(100 + sign, pool.ReadRetainedWord(shot.Index, 0x33));
            Assert.Equal(gap == 15 ? 108 : 113, pool.ReadRetainedWord(shot.Index, 0x35));
        }
        TickRecoveryActor(shot);
        Assert.Single(hits);
        Assert.True(shot.Firing);
    }
}
