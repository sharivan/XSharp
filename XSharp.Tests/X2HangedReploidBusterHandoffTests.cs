using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class X2SupportFollowUpTarget : Enemy
    {
        public Box Bounds { get; init; }
        protected override Box GetHitbox() => Bounds;
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2HangedReploidSupportHandsAnOwnedFullChargeToTheNextReceiver(bool ownsSlot)
    {
        PrepareX2CameraPool(true);
        var player = PrepareX2ArmSlotHost();
        player.Origin = (128, 100);
        Prepare(typeof(HangedReploid));
        var body = engine.Entities.Create<HangedReploid>(new { Origin = new Vector(155, 125) }).Target;
        body.Spawn();
        engine.CompleteGameplaySpawns();
        TickPlatformSprite(body);
        TickPlatformSprite(body);
        engine.AdvanceAfterCameraControllers(false);
        var support = Assert.Single(engine.Entities.OfType<HangedReploidSupport>());

        var shot = QueueX2FirstStock(player);
        StartArmWeapon(shot);
        TickPlatformSprite(shot);
        Assert.False(shot.OriginalState.CanDamage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickPlatformSprite(shot);
        Assert.Equal(3, shot.NativeWeaponIndex);
        Assert.Equal(0xD5AE, shot.OriginalState.AnimationScript);
        Assert.True(shot.CanHit(body));
        if (!ownsSlot)
            Assert.True(SnesObjectPoolController.TryReleaseX2BusterSlot(shot));
        Assert.Equal(ownsSlot, SnesObjectPoolController.HasX2PlayerWeaponSlot(shot));

        // The first live box meets the support. The body keeps its own
        // slot at zero effective HP until $01:BF83 restores eight.
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var published = shot.Hitbox;
        var changes = new List<int>();
        body.HealthChangedEvent += (_, hp) => changes.Add(hp.Floor());
        TickPlatformSprite(body);
        Assert.True(body.Released && body.Alive);
        Assert.False(body.Broke || body.MarkedToRemove || support.MarkedToRemove);
        Assert.Equal(0, body.Health.Floor());
        Assert.Equal(new[] { 0 }, changes);
        Assert.Equal(6, shot.OriginalState.Routine);
        Assert.Equal(ownsSlot, shot.OriginalState.CanDamage);

        // $08:D7AF checks a different receiver without advancing the shot.
        var next = new X2SupportFollowUpTarget { Bounds = published, Health = 48, Alive = true };
        Assert.Equal(ownsSlot, shot.CanHit(next));
        if (ownsSlot)
        {
            Assert.Equal(published, shot.Hitbox);
            Assert.Equal(8, shot.Damage.Floor());
            shot.Hit(next);
            Assert.Equal(40, next.Health.Floor());
            Assert.Equal(8, shot.OriginalState.Routine);
            Assert.False(shot.CanHit(next));
        }

        engine.AdvanceAfterCameraControllers(false);
        TickPlatformSprite(body);
        Assert.True(support.MarkedToRemove);
        Assert.Equal(8, body.Health.Floor());
        Assert.Equal(new[] { 0, 8 }, changes);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
    }
}
