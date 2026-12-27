using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe StartArmedGigaCrush()
    {
        var player = PrepareGigaPlayer();
        PrepareNativeChargeResources();
        engine.PlayerBuster = BusterProfile.X2;
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        Assert.True(engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId));
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 7168));
        player.Tick(Keys.SHOT);
        Assert.True(player.GigaCrushing);
        Assert.Equal(2, player.NativeBusterChargeState.Phase);
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
        return player;
    }

    [Fact]
    public void X2GigaCrushTicksChargeAcrossEntryFreezeAndRecoveryWithoutSwitching()
    {
        var player = StartArmedGigaCrush();
        player.Tick(Keys.NONE);
        Assert.Equal(0, player.NativeBusterChargeState.Phase);
        Assert.Equal(24, player.GigaCrushState.Phase);

        // $08:9602 calls $BBD1 before the state-$58 pass, including the
        // world freeze. Shoulder and firing requests remain unavailable.
        player.Tick(Keys.SHOT | Keys.LWS);
        Assert.Equal(BaseEngine.GigaCrushWeaponId, engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(2, player.NativeBusterChargeState.Phase);
        Assert.Equal(0, player.NativeBusterChargeState.Counter);
        for (int elapsed = 1; elapsed <= 200; elapsed++)
        {
            player.Tick(Keys.SHOT);
            Assert.Equal(elapsed, player.NativeBusterChargeState.Counter);
            if (elapsed == 20)
                Assert.Equal(new SnesBusterChargeControl.State(20, 4, 4, 4, 0), player.NativeBusterChargeState);
            if (elapsed == 80)
            {
                Assert.True(player.GigaCrushState.WorldFrozen);
                Assert.Equal(new SnesBusterChargeControl.State(80, 6, 2, 2, 2), player.NativeBusterChargeState);
            }
            if (elapsed == 140)
                Assert.Equal(new SnesBusterChargeControl.State(140, 8, 1, 1, 4, 1, 1), player.NativeBusterChargeState);
        }
        Assert.False(player.GigaCrushState.WorldFrozen);
        Assert.Equal(new SnesBusterChargeControl.State(200, 10, 1, 1, 4, 2, 2), player.NativeBusterChargeState);
        player.Tick(Keys.NONE);
        Assert.True(player.GigaCrushing);
        Assert.False(player.Shooting);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(new SnesBusterChargeControl.State(200, 0, 0, 0, 6), player.NativeBusterChargeState);
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2GigaCrushStillChecksChargeInputAndProjectileGates(bool inputLock)
    {
        var player = StartArmedGigaCrush();
        var before = new SnesBusterChargeControl.State(19, 2, 0, 0, 4);
        player.RestoreNativeBusterCharge(before);
        player.InputLocked = inputLock;
        player.shootingCharged = !inputLock;
        player.Tick(Keys.SHOT);
        Assert.Equal(before, player.NativeBusterChargeState);
        player.InputLocked = player.shootingCharged = false;
        player.Tick(Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(20, 4, 4, 4, 0), player.NativeBusterChargeState);
    }
}
