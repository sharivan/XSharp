using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Player PrepareX2AmmoDrop()
    {
        PrepareX2Health(out var player);
        foreach (var type in new[] { typeof(SmallAmmoRecover), typeof(BigAmmoRecover) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        return player;
    }

    [Fact]
    public void X2TiranosTakesTheDashShotAfterMovingAndDefersItsDeathUntilTheNextVisit()
    {
        var player = PrepareX2AmmoDrop();
        PrepareSlidameDestruction();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        Prepare(typeof(Tiranos));
        engine.PlayerProfile = PlayerProfile.FromName("x2");
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName("x2");
        engine.PlayerBuster = BusterProfile.X2;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        player.CapturePhysics(engine.PlayerPhysics);
        var body = (Tiranos)Spawn(typeof(Tiranos));
        void TickBody()
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        for (int i = 0; i < 35; i++) TickBody();
        Assert.Equal(new Vector(100, 175.75), body.Origin);
        Assert.Equal(new Box(body.Origin, (-12, -12), (12, 12)), body.Hitbox);
        Assert.True(body.OwnsWeaponCollisionPass);

        // Place a live projectile just outside the old body. Its flight
        // has finished for this tick when the receiver is dispatched.
        body.Health = 2;
        var shot = Assert.IsType<BusterLemon>(engine.ShootLemon(player, (83, 175), true).Target);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.Origin = (83, 175);
        Assert.False(shot.CanHit(body));
        Assert.Equal(5, shot.Damage.Floor());
        engine.RNG.UpdateSeed(14587);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        TickBody();
        Assert.Equal(new Vector(98.5, 175.75), body.Origin);
        Assert.Equal(0, body.Health.Floor());
        Assert.Equal(0, body.ContactDamage.Floor());
        Assert.False(body.MarkedToRemove);
        Assert.False(body.Visible);
        Assert.Equal(0, draws);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        TickBody();
        Assert.True(body.MarkedToRemove);
        Assert.Equal(1, draws);
        Assert.Equal(43685, engine.RNG.Value);
        var explosion = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(new Vector(98, 175), explosion.Origin);
        Assert.Empty(engine.Entities.OfType<Item>());
    }

    [Theory]
    [InlineData(217, 0)] // 219
    [InlineData(218, 3)] // 220
    [InlineData(241, 3)] // 243
    [InlineData(242, 4)] // 244
    [InlineData(253, 4)] // 255
    public void X2RowThreeDrawsOnceAtEachAmmoBoundary(ushort seed, byte kind)
    {
        PrepareX2AmmoDrop();
        engine.RNG.UpdateSeed(seed);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        Assert.Equal(kind, X2RowThreeDrop.Spawn(engine, (137.5, 142.5)));
        Assert.Equal(1, draws);
        var drops = engine.Entities.OfType<Item>();
        if (kind == 0)
            Assert.Empty(drops);
        else
        {
            var drop = Assert.Single(drops);
            Assert.Equal(kind == 3 ? typeof(SmallAmmoRecover) : typeof(BigAmmoRecover), drop.GetType());
            Assert.Equal(new Vector(137, 142), drop.Origin);
            Assert.True(drop.Spawning);
            Assert.Equal(0x1518, drop.CameraEventSlotAddress);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RowThreeTestsCapacityAfterTheRollAndLaunchesFromTheFirstVacantSlot(bool full)
    {
        PrepareX2AmmoDrop();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        for (int i = 0; i < (full ? 16 : 1); i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        engine.RNG.UpdateSeed(60707);
        Assert.Equal(3, X2RowThreeDrop.Spawn(engine, (144.25, 143.75)));
        Assert.Equal(51178, engine.RNG.Value);
        if (full)
        {
            Assert.Empty(engine.Entities.OfType<Item>());
            Assert.Equal(0, pool.FreeCount);
            return;
        }

        // Gator Capsule's sixth Tiranos rolls 234. Position translated
        // into the test room, with the same fractional residue at the apex.
        var item = Assert.Single(engine.Entities.OfType<SmallAmmoRecover>());
        Assert.Equal(0x1548, item.CameraEventSlotAddress);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        TickRecoveryActor(item);
        Assert.Equal(new Vector(144, 143), item.Origin);
        TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(-757), item.Velocity.Y);
        for (int i = 0; i < 14; i++) TickRecoveryActor(item);
        Assert.Equal(new Vector(144, 124 + FixedSingle.FromSubpixels(41)), item.Origin);
        Assert.Equal(FixedSingle.ZERO, item.Velocity.Y);
        TickRecoveryActor(item);
        Assert.Equal(new Vector(144, 124 + FixedSingle.FromSubpixels(96)), item.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(55), item.Velocity.Y);
    }
}
