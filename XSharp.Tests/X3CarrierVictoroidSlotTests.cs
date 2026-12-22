using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void GansekiCarrierReservesTheAttachmentBeforeTheFirstCannonShot(int free)
    {
        var pool = EnableX3ProjectileSlots(free);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var carrier = PrepareGansekiCarrier(2);
        Assert.Equal(System.Math.Max(0, free - 1), pool.FreeCount);
        CompleteSpawns();
        StepGansekiCarrier(carrier);
        Assert.False(pool.HasFree);
        Assert.Equal(free == 2 ? 1 : 0, cues.Count);
        if (free == 0)
        {
            Assert.Empty(engine.Entities.OfType<GansekiCarrierShot>());
            pool.Release(2000, (0, 0));
            StepGansekiCarrier(carrier, 46);
            Assert.Empty(cues);
            StepGansekiCarrier(carrier);
            Assert.Equal(0x13, Assert.Single(cues).Command);
            return;
        }

        var mount = Assert.Single(engine.Entities.OfType<GansekiCarrierAttachment>());
        Assert.Equal(-92 - free, mount.ControllerPriority);
        StepGansekiCarrier(mount);
        Assert.False(mount.Visible);
        StepGansekiCarrier(mount);
        Assert.Equal(15, mount.CurrentAnimation.CurrentFrame);
        Assert.False(mount.CheckTouchingEntities);
        if (free == 2)
        {
            Assert.Equal(0x13, Assert.Single(cues).Command);
            var shot = Assert.Single(engine.Entities.OfType<GansekiCarrierShot>());
            CompleteSpawns();
            StepGansekiCarrier(shot);
            Assert.Equal(-93, shot.ControllerPriority);
            Assert.Equal(new Vector(128.25, 143.75), shot.Origin);
            Assert.False(shot.Visible);
            Assert.Equal(0, shot.ControllerAge);
            StepGansekiCarrier(shot, 59);
            Assert.Equal(new Vector(305.25, 143.75), shot.Origin);
            Assert.False(shot.Visible);
            Assert.False(shot.MarkedToRemove);
            StepGansekiCarrier(shot);
            Assert.Equal(new Vector(305.25, 143.75), shot.Origin);
            Assert.False(pool.HasFree);
            StepGansekiCarrier(shot);
            Assert.Equal(1, pool.FreeCount);
        }
        carrier.Kill();
        StepGansekiCarrier(mount);
        Assert.False(mount.MarkedToRemove);
        StepGansekiCarrier(mount);
        Assert.Equal(free, pool.FreeCount);
    }

    [Fact]
    public void GansekiCarrierLastCannonPoseIsSubmittedBeforeTheExpiryCheck()
    {
        var pool = EnableX3ProjectileSlots(2);
        var carrier = PrepareGansekiCarrier(2);
        StepGansekiCarrier(carrier);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<GansekiCarrierShot>());
        StepGansekiCarrier(shot, 60);
        shot.Origin = (128, 100);
        StepGansekiCarrier(shot);
        Assert.True(shot.Visible);
        Assert.False(shot.CheckTouchingEntities);
        Assert.Equal(new Vector(128, 100), shot.Origin);
        Assert.False(pool.HasFree);
        StepGansekiCarrier(shot);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void VictoroidNormalBulletUsesTheLastSlotForAll96MovingUpdates()
    {
        Floor();
        Prepare(typeof(Victoroid));
        var bulletType = typeof(VictoroidBullet);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[bulletType.AssemblyQualifiedName!] =
            new(bulletType) { Called = true };
        Target().Origin = (170, 100);
        var pool = EnableX3ProjectileSlots(1);
        var body = (Victoroid)Spawn(typeof(Victoroid));
        StepVictoroid(body, 64);
        var shot = Assert.Single(engine.Entities.OfType<VictoroidBullet>());
        shot.CreateResources();
        CompleteSpawns();
        StepVictoroid(shot, 96);
        Assert.Equal(new Vector(149.25 + 95 * 3, 82.75), shot.Origin);
        Assert.False(pool.HasFree);
        StepVictoroid(shot, 1);
        Assert.Equal(new Vector(149.25 + 96 * 3, 82.75), shot.Origin);
        Assert.False(shot.MarkedToRemove);
        StepVictoroid(shot, 1);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void GansekiCarrierDiveAbortsWhenItsAttachmentCannotSpawn()
    {
        var pool = EnableX3ProjectileSlots(0);
        var carrier = PrepareGansekiCarrier(4);
        StepGansekiCarrier(carrier);
        Assert.True(carrier.MarkedToRemove);
        Assert.False(pool.HasFree);
    }

    [Fact]
    public void GansekiCarrierRetractsTheAttachmentWithItsPayload()
    {
        EnableX3ProjectileSlots(1);
        var carrier = PrepareLoadedRockCarrier(160);
        var mount = Assert.Single(engine.Entities.OfType<GansekiCarrierAttachment>());
        StepGansekiCarrier(mount, 2);
        Assert.Equal(12, mount.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(carrier);
        Assert.Equal(new Vector(128.25, 80.75), mount.Origin);
        StepGansekiCarrier(mount);
        StepGansekiCarrier(mount, 5);
        Assert.Equal(13, mount.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(mount, 12);
        Assert.Equal(15, mount.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void VictoroidCustomerHoldsAReceiverAndDebitsTheShotTimerAfterMotion(int side)
    {
        var pool = EnableX3ProjectileSlots(2);
        var body = SpawnVictoroidCustomer(50 * side);
        Assert.Equal(1, pool.FreeCount);
        StepVictoroid(body, 64);
        var bullet = Assert.Single(engine.Entities.OfType<VictoroidBullet>());
        bullet.CreateResources();
        CompleteSpawns();
        Assert.False(pool.HasFree);
        var start = new Vector(100.25 + 49 * side, 82.75);
        StepVictoroid(bullet, 1);
        Assert.False(bullet.Visible);
        Assert.Equal(start, bullet.Origin);
        Assert.Equal(new Vector(4 * side, 0), bullet.Velocity);
        StepVictoroid(bullet, 2);
        Assert.Equal(28, bullet.CurrentAnimation.CurrentFrame);
        Assert.Equal(start + (8 * side, 0), bullet.Origin);
        for (int left = 77; left >= 0; left--)
        {
            // Keep the projectile in the submission window to isolate the blink clock.
            bullet.Origin = (100, 80);
            StepVictoroid(bullet, 1);
            Assert.Equal(new Vector(100 + 4 * side, 80), bullet.Origin);
            int period = left >= 48 ? 1 : left >= 32 ? 2 : 8;
            Assert.Equal(left > 0 && left % period == 0, bullet.Visible);
            Assert.False(pool.HasFree);
        }
        Assert.False(bullet.Visible);
        StepVictoroid(bullet, 1);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void VictoroidCustomerConsumesFailedLaunchesAndKeepsTheNextGrenadePort()
    {
        var pool = EnableX3ProjectileSlots(1);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var body = SpawnVictoroidCustomer(50);
        TickVictoroidCustomer(body, 253);
        Assert.Empty(cues);
        Assert.Empty(engine.Entities.OfType<VictoroidBullet>());
        Assert.Empty(engine.Entities.OfType<VictoroidGrenade>());
        pool.Release(2000, (0.25, 0.75));
        TickVictoroidCustomer(body, 19);
        Assert.Equal(0x42, Assert.Single(cues).Command);
        var grenade = Assert.Single(engine.Entities.OfType<VictoroidGrenade>());
        grenade.CreateResources();
        CompleteSpawns();
        TickVictoroidCustomer(grenade);
        Assert.Equal(new Vector(114.25, 74.75), grenade.Origin);
        Assert.False(grenade.Visible);
        TickVictoroidCustomer(grenade);
        Assert.Equal(new Vector(115.8125, 71), grenade.Origin);
        Assert.True(grenade.Visible);
        grenade.Origin = engine.WorldCameraLeftTop + (-33, 100);
        TickVictoroidCustomer(grenade);
        Assert.False(grenade.Visible);
        Assert.False(grenade.MarkedToRemove);
        grenade.Origin = engine.WorldCameraLeftTop + (-65, 100);
        TickVictoroidCustomer(grenade);
        Assert.False(pool.HasFree);
        TickVictoroidCustomer(grenade);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void VictoroidCustomerAndGansekiCarrierKeepTheirHelpersWithoutTheSlotLimit()
    {
        Assert.False(engine.UseOriginalObjectSlots);
        var body = SpawnVictoroidCustomer(50);
        var carrier = PrepareGansekiCarrier(2);
        CompleteSpawns();
        var armor = Assert.Single(engine.Entities.OfType<VictoroidArmor>());
        var mount = Assert.Single(engine.Entities.OfType<GansekiCarrierAttachment>());
        Assert.Same(body, armor.Owner.Target);
        Assert.Same(carrier, mount.Owner.Target);
        Assert.True(body.IgnoreShots);
        Assert.Equal(0, armor.ControllerPriority);
        Assert.Equal(0, mount.ControllerPriority);
        StepGansekiCarrier(mount);
        Assert.Equal(15, mount.CurrentAnimation.CurrentFrame);
        body.Kill();
        StepVictoroid(armor, 2);
        Assert.True(armor.MarkedToRemove);
    }

    [Fact]
    public void VictoroidCustomerRemainsDamageableIfItsReceiverIsRemovedDirectly()
    {
        var body = SpawnVictoroidCustomer(50);
        CompleteSpawns();
        var armor = Assert.Single(engine.Entities.OfType<VictoroidArmor>());
        armor.Kill();
        Assert.True(body.AcceptShots);
        Assert.Equal(0, body.Script);
    }

    [Fact]
    public void VictoroidCustomerLosesTheArmoredVariantAfterTheReceiverCountdown()
    {
        var pool = EnableX3ProjectileSlots(1);
        var body = SpawnVictoroidCustomer(50);
        CompleteSpawns();
        var receiver = Assert.Single(engine.Entities.OfType<VictoroidArmor>());
        StepVictoroid(receiver, 2);
        Assert.False(receiver.Visible);
        Assert.Equal(10, receiver.Health.Floor());
        Assert.True(body.IgnoreShots);
        body.Hurt(receiver, 10);
        Assert.False(receiver.MarkedToRemove);
        PrepareVictoroidEffects();
        for (int tick = 1; tick <= 95; tick++)
        {
            engine.Player.AlignX3LogicClock((byte) tick);
            StepVictoroid(receiver, 1);
            int pieces = tick < 17 ? 0 : tick < 49 ? 1 : tick < 81 ? 2 : 3;
            Assert.Equal(pieces, engine.Entities.OfType<VictoroidArmorFragment>().Count());
        }
        engine.Player.AlignX3LogicClock(96);
        Assert.True(body.IgnoreShots);
        Assert.False(pool.HasFree);
        StepVictoroid(receiver, 1);
        Assert.Equal(12, engine.Entities.OfType<XSharp.Engine.Entities.Effects.X3SmallExplosionEffect>().Count());
        Assert.True(body.AcceptShots);
        Assert.Equal(0, body.Script);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        Assert.False(pool.HasFree);
        StepVictoroid(body, 1);
        StepVictoroid(receiver, 1);
        Assert.Equal(1, body.ControllerAge);
        Assert.Equal(1, pool.FreeCount);
    }
}
