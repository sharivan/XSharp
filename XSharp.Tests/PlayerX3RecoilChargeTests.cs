using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X3RecoilChargeHoldsOnImpactAndAdvancesThroughTheIdleRequest(bool fang, bool arms)
    {
        var player = BeginX3SparkRecoil(left: false, airborne: false, firing: false);
        using var sheet = player.CurrentAnimation.SpriteSheet;
        if (arms)
            engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        Assert.True(engine.TrySelectWeapon(fang ? BaseEngine.TornadoFangWeaponId : null!));
        player.RestoreNativeBusterCharge(new(2, 2, 0, 0, 12));
        player.PushKeys(Keys.SHOT);
        for (int age = 1; age <= 31; age++)
        {
            player.Tick(Keys.SHOT);
            Assert.Equal(age <= 30, player.TakingDamage);
            Assert.Equal(age + 1, player.NativeBusterChargeState.Counter);
            Assert.False(player.Shooting);
        }
        Assert.True(player.Standing);
        Assert.Equal(new SnesBusterChargeControl.State(32, 4, 4, 2, 2), player.NativeBusterChargeState);
        Assert.Empty(FangShots());
        player.Tick(Keys.SHOT);
        Assert.Equal(33, player.NativeBusterChargeState.Counter);
    }

    [Fact]
    public void X3RecoilChargeCanReleaseTornadoFangBeforeControlReturns()
    {
        var player = BeginX3SparkRecoil(left: false, airborne: false, firing: false);
        using var sheet = player.CurrentAnimation.SpriteSheet;
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        Assert.True(engine.TrySelectWeapon(BaseEngine.TornadoFangWeaponId));
        player.RestoreNativeBusterCharge(new(2, 2, 0, 0, 12));
        player.PushKeys(Keys.SHOT);
        for (int i = 0; i < 8; i++) player.Tick(Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(9, 2, 0, 0, 12), player.NativeBusterChargeState);
        player.Tick(Keys.NONE);
        Assert.Equal(new SnesBusterChargeControl.State(9, 0, 0, 0, 12), player.NativeBusterChargeState);
        player.Tick(Keys.NONE);
        Assert.True(player.TakingDamage);
        Assert.Equal(new SnesBusterChargeControl.State(0, 0, 0, 0, 12), player.NativeBusterChargeState);
        Assert.Empty(FangShots());
    }

    [Fact]
    public void X3RecoilChargeConsumesOnlyTheFirstBusterStockOnRelease()
    {
        var player = BeginX3SparkRecoil(left: false, airborne: true, firing: false);
        using var sheet = player.CurrentAnimation.SpriteSheet;
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        Assert.True(engine.TrySelectWeapon(null!));
        player.RestoreNativeBusterCharge(new(140, 8, 1, 1, 12, 1, 1));
        player.Tick(Keys.NONE);
        Assert.Equal(new SnesBusterChargeControl.State(140, 8, 1, 2, 14, 1, 1), player.NativeBusterChargeState);
        player.Tick(Keys.NONE);
        Assert.True(player.TakingDamage);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(new SnesBusterChargeControl.State(140, 0, 1, 1, 14, 0, 1), player.NativeBusterChargeState);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3FrostChargeGateTracksBothEquippedAndDetachedChargedIce(bool detached)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.FrostShieldWeaponId);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        Assert.True(engine.SpawnFrostShield(player, true, detached, Direction.RIGHT, player.Origin));
        var shield = Assert.Single(FrostShots());
        shield.CreateResources();
        shield.NotifySpawn();
        shield.PostSpawn();
        var idle = new SnesBusterChargeControl.State(201, 0, 0, 0, 12);
        player.RestoreNativeBusterCharge(idle);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(idle, player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(idle, player.NativeBusterChargeState);
        shield.Kill();
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(0, 2, 0, 0, 12), player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(1, player.NativeBusterChargeState.Counter);
    }
}
