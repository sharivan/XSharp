using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GroundSaberCancelsDashVelocityAndReturnsControlWithoutAnEndlessSlide(bool right)
    {
        var player = PrepareSaberContactHost();
        for (int x = 0; x < 256; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 128), XSharp.Engine.Collision.CollisionData.SOLID);
        player.Origin = (128, 128 - Consts.HITBOX.Bottom);
        Assert.True(player.Landed);
        player.Dash(right ? Direction.RIGHT : Direction.LEFT);
        player.Velocity = (right ? player.Physics.DashSpeed : -player.Physics.DashSpeed, 0);
        var begin = typeof(Player).GetMethod("BeginSaber", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var advance = typeof(Player).GetMethod("AdvanceSaber", BindingFlags.NonPublic | BindingFlags.Instance)!;
        begin.Invoke(player, null);
        Assert.False(player.Dashing);
        Assert.Equal(0, player.Velocity.X);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
        // Use the actual action and cached device-free sword resources.
        for (int i = 0; player.SaberSlashing && i < 120; i++) advance.Invoke(player, null);
        Assert.False(player.SaberSlashing);
        Assert.True(player.Standing);
        var stopped = player.Origin;
        for (int i = 0; i < 10; i++) player.Tick(Keys.NONE);
        Assert.Equal(stopped.X, player.Origin.X);
        player.Tick(right ? Keys.RIGHT : Keys.LEFT);
        Assert.False(player.SaberSlashing);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
    }

    [Fact]
    public void UnarmoredAirSaberRestoresItsNativeFallStateThroughTheExistingRuntimeEnvelope()
    {
        var manager = new DemoGameManager("saber", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        var player = PrepareNativeChargeHost();
        engine.PlayerHasZSaber = true;
        player.Fall();
        player.Velocity = (0, -1);
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        typeof(Player).GetMethod("BeginSaber", flags)!.Invoke(player, null);
        typeof(Player).GetMethod("AdvanceSaber", flags)!.Invoke(player, null);
        Assert.True(player.SaberSlashing);
        Assert.True(player.NativeArmFallRemainder);
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", flags)!;
        string saved = Assert.IsType<string>(capture.Invoke(engine, null));
        restore.Invoke(engine, [null]);
        Assert.False(player.NativeArmFallRemainder);
        restore.Invoke(engine, [saved]);
        Assert.True(player.NativeArmFallRemainder);
    }

    [Theory]
    [InlineData(PlayerState.LADDER)]
    [InlineData(PlayerState.WALL_SLIDE)]
    public void SupportSaberRequestEntersTheDeferredGroundActionInsteadOfAnIndependentInPlaceSlash(PlayerState state)
    {
        var player = PrepareNativeChargeHost();
        player.State = state;
        typeof(Player).GetMethod("BeginSaber", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(player, null);
        Assert.True(player.SaberSlashing);
        Assert.False(player.OnLadder);
        Assert.False(player.WallSliding);
        Assert.False(player.SaberPresentationAir);
        Assert.Empty(engine.Entities.OfType<X3SaberWeapon>());
    }

    [Fact]
    public void AcceptedSaberDamageContinuesThroughInvulnerabilityWithoutReapplyingContactResistance()
    {
        PrepareNativeChargeHost();
        var source = new SaberPulseSource { Alive = true };
        var victim = new SaberPulseVictim { Alive = true, Health = 20 };
        source.Hurt(victim, 48);
        Assert.Equal(18, victim.Health);
        victim.Invincible = true;
        source.Hurt(victim, 48);
        Assert.Equal(18, victim.Health);
        source.HurtAfterAcceptedContact(victim, 4);
        Assert.Equal(14, victim.Health);
        Assert.Equal(2, victim.Notifications);
        Assert.True(victim.Invincible);
    }

    private sealed class SaberPulseSource : Sprite { }

    private sealed class SaberPulseVictim : Enemy
    {
        public int Notifications { get; private set; }
        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            damage = 2;
            return !Invincible;
        }
        protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
        {
            Notifications++;
        }
    }
}
