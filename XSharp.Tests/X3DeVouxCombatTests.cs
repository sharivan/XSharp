using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DeVouxCombinedActorUsesTheShortShellPosesAndStopsOnExposedCore(bool iwan)
    {
        DeVoux body = iwan ? PlaceIwanDeVoux(0x80) : SpawnIceDeVoux(0x80);
        body.Origin = (100, -320);
        for (int tick = 1; tick <= 52; tick++)
        {
            TickIceDeVoux(body);
            int pose = tick switch { < 48 => tick / 6 % 2, 50 or 51 => 1, _ => 0 };
            Assert.Equal(6 * pose, body.CurrentAnimation.CurrentFrame);
        }
        body.Hurt(body, 9);
        TickIceDeVoux(body, 47);
        Assert.Equal("Original", body.CurrentAnimationName);
        Assert.Equal(2, body.CurrentAnimation.CurrentFrame);
        foreach (int frame in new[] { 6, 0, 12, 0 })
        {
            TickIceDeVoux(body);
            Assert.Equal("Attack", body.CurrentAnimationName);
            Assert.Equal(frame, body.CurrentAnimation.CurrentFrame);
        }
    }

    [Fact]
    public void DeVouxShellTakesTheFirstHitAndReleasesItsRecordAfterDebris()
    {
        Floor();
        var pool = EnableX3ProjectileSlots(1);
        var body = SpawnIceDeVoux(0x80);
        PrepareVictoroidEffects();
        CompleteSpawns();
        var shell = DeVouxShellActor();
        TickIceDeVoux(shell);
        var player = CreateX3ContactTarget();
        player.Origin = body.Origin;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var shot = ArmNotorProbe(body.Origin, 13);
        TickIceDeVoux(body);
        Assert.Empty(player.Contacts);
        Assert.Equal(0, shot.Hits);
        TickIceDeVoux(shell);
        Assert.Equal(6, Assert.Single(player.Contacts));
        Assert.Equal(1, shot.Hits);
        Assert.Equal(10, body.Health.Floor());
        Assert.Equal(DeVouxState.Shattering, body.State);
        Assert.Empty(engine.Entities.OfType<DeVouxFragment>());
        shot.Kill();
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        TickIceDeVoux(shell);
        Assert.Equal(0, draws);
        Assert.Equal(0, pool.FreeCount);
        CompleteSpawns();
        Assert.Equal(new[] { 5, 5, 6, 7 },
            engine.Entities.OfType<DeVouxFragment>().Select(p => p.CurrentAnimation.CurrentFrame));
        Assert.Equal(8, draws);
        TickIceDeVoux(shell);
        Assert.Equal(1, pool.FreeCount);
        player.Contacts.Clear();
        TickIceDeVoux(body);
        Assert.Equal(2, Assert.Single(player.Contacts));
        Assert.Equal(47, body.Timer);
    }

    [Fact]
    public void DeVouxOffscreenReleaseDoesNotShatterTheShellOrDestroyTheCore()
    {
        EnableX3ProjectileSlots(1);
        var body = SpawnIceDeVoux(0x80);
        CompleteSpawns();
        var shell = DeVouxShellActor();
        TickIceDeVoux(shell);
        body.KillOnOffscreen = true;
        body.Origin = engine.WorldCameraLeftTop + (-64, 80);
        TickIceDeVoux(body);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        body.Origin = engine.WorldCameraLeftTop + (-65, 80);
        TickIceDeVoux(body);
        TickIceDeVoux(shell);
        Assert.False(body.MarkedToRemove);
        Assert.False(shell.MarkedToRemove);
        TickIceDeVoux(body);
        TickIceDeVoux(shell);
        Assert.True(body.KilledOnOffscreen);
        Assert.True(shell.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<DeVouxFragment>());
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        Assert.Empty(engine.Entities.OfType<Item>());
    }

    [Fact]
    public void DeVouxReturningShardHitsOnArrivalButNotDuringSettle()
    {
        var body = SpawnIceDeVoux(0x80);
        body.Hurt(body, 9);
        TickIceDeVoux(body, 80);
        CompleteSpawns();
        var shard = engine.Entities.OfType<DeVouxShard>().First();
        TickIceDeVoux(shard, 65);
        var player = CreateX3ContactTarget();
        player.Origin = shard.Origin + shard.Velocity;
        TickIceDeVoux(shard);
        Assert.Equal(2, Assert.Single(player.Contacts));
        Assert.Equal(0, shard.ContactDamage.Floor());
        TickIceDeVoux(shard, 15);
        Assert.Single(player.Contacts);
    }

    [Theory]
    [InlineData(1036, 190, null)]
    [InlineData(1037, 191, typeof(SmallHealthRecover))]
    [InlineData(522, 230, typeof(SmallHealthRecover))]
    [InlineData(523, 231, typeof(SmallAmmoRecover))]
    [InlineData(423, 254, typeof(SmallAmmoRecover))]
    [InlineData(424, 255, typeof(LifeUp))]
    public void DeVouxCoreUsesRowZeroAfterFourDeniedFragments(ushort seed, int roll, Type expected)
    {
        var body = SpawnIceDeVoux(0x80);
        body.Hurt(body, 9);
        EnableX3ProjectileSlots();
        PrepareVictoroidEffects();
        if (expected != null) PrepareDropSheet(expected);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        engine.RNG.UpdateSeed(seed);
        new Receiver02Shot(OriginalGame.X3, 13, true) { Alive = true }.Hurt(body, 1);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(seed, engine.RNG.Value);
        TickIceDeVoux(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(roll, engine.RNG.Value & 255);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        var items = engine.Entities.OfType<Item>();
        if (expected == null) Assert.Empty(items);
        else Assert.IsType(expected, Assert.Single(items));
    }
}
