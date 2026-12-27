using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void GiveAmmoWeapon(string id, int energy, bool native = true)
    {
        engine.RegisterSpecialWeapon(new(id, id, 0x1C00, 256)
        {
            SourceGame = OriginalGame.X3, EnergyUnitsPerPoint = 256, NativeEnergyCosts = native
        }, _ => false);
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySetWeaponEnergy(id, energy));
    }

    private void CollectLaunchedAmmo(Player player, bool large)
    {
        var item = engine.DropX3AmmoRecover((144, 176), large);
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        for (int visit = 0; visit < 3; visit++) TickRecoveryActor(item);
        player.Origin = item.Origin;
        TickRecoveryActor(item);
        Assert.True(item.Collected);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3ImmediateAmmoUsesOwnedSlotsWithBusterOrFullSelection(bool fullSelection)
    {
        // Neons 206..207, X3 USA. Frost Shield is full, Tornado Fang is
        // at 24. The selector remains zero while large ammo is collected.
        PrepareX3EnemyAmmo(out var player, contact: 8);
        GiveAmmoWeapon(BaseEngine.FrostShieldWeaponId, 0x1C00);
        GiveAmmoWeapon(BaseEngine.TornadoFangWeaponId, 0x1800);
        if (fullSelection) Assert.True(engine.TrySelectWeapon(BaseEngine.FrostShieldWeaponId));
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        CollectLaunchedAmmo(player, true);
        Assert.Equal(0x1C00, engine.GetWeaponEnergy(BaseEngine.FrostShieldWeaponId));
        Assert.Equal(0x1C00, engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId));
        Assert.Equal(fullSelection ? BaseEngine.FrostShieldWeaponId : null, engine.SelectedSpecialWeapon?.Id);
        Assert.False(engine.Freezing);
        Assert.Equal(0x16, Assert.Single(sounds).Command);
    }

    [Theory]
    [InlineData(0x1A00, 0x1C00, 0x1060, 1)]
    [InlineData(0x1A40, 0x1C00, 0x10A0, 2)]
    [InlineData(0x1800, 0x1A00, 0x1060, 1)]
    [InlineData(0x1C00, 0x1C00, 0x1260, 1)]
    public void X3ImmediateAmmoCarriesOnlyTheSurplusInNativeOrder(int frost, int first, int second, int cues)
    {
        PrepareX3EnemyAmmo(out var player, contact: 8);
        GiveAmmoWeapon("custom", 0);
        GiveAmmoWeapon("acid_burst", 0, native: false);
        GiveAmmoWeapon(BaseEngine.TornadoFangWeaponId, 0x1060);
        GiveAmmoWeapon(BaseEngine.FrostShieldWeaponId, frost);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        CollectLaunchedAmmo(player, false);
        Assert.Equal(first, engine.GetWeaponEnergy(BaseEngine.FrostShieldWeaponId));
        Assert.Equal(second, engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId));
        Assert.Equal(0, engine.GetWeaponEnergy("custom"));
        Assert.Equal(0, engine.GetWeaponEnergy("acid_burst"));
        Assert.Equal(cues, sounds.Count);
        Assert.All(sounds, sound => Assert.Equal(0x16, sound.Command));
        Assert.False(engine.Freezing);
    }

    [Theory]
    [InlineData(0x1A00, 0x1B00, 0x1B00, 1)]
    [InlineData(0x1B00, 0x1AFF, 0x1BFF, 2)]
    [InlineData(0x1B00, 0x1B00, 0x1C00, 3)]
    [InlineData(0x1A40, 0x1BC0, 0x1C00, 3)]
    public void X3ImmediateAmmoKeepsTheContinuationFlagAcrossAnExactFit(
        int acid, int gravity, int expectedGravity, int cues)
    {
        // $01:D654 skips the increment on an exact fit. If Acid Burst
        // already overflowed, $D669 continues past a full Gravity Well.
        // Frost Shield receives a zero-credit write and $16, then stops.
        PrepareX3EnemyAmmo(out var player, contact: 8);
        GiveAmmoWeapon(BaseEngine.AcidBurstWeaponId, acid);
        GiveAmmoWeapon(BaseEngine.GravityWellWeaponId, gravity);
        GiveAmmoWeapon(BaseEngine.FrostShieldWeaponId, 0x1060);
        GiveAmmoWeapon(BaseEngine.TornadoFangWeaponId, 0x1800);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;

        CollectLaunchedAmmo(player, false);

        Assert.Equal(0x1C00, engine.GetWeaponEnergy(BaseEngine.AcidBurstWeaponId));
        Assert.Equal(expectedGravity, engine.GetWeaponEnergy(BaseEngine.GravityWellWeaponId));
        Assert.Equal(0x1060, engine.GetWeaponEnergy(BaseEngine.FrostShieldWeaponId));
        Assert.Equal(0x1800, engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId));
        Assert.Equal(cues, sounds.Count);
        Assert.All(sounds, sound => Assert.Equal(0x16, sound.Command));
        Assert.False(engine.Freezing);
    }

    [Fact]
    public void X3ImmediateAmmoDefersToAnIncompleteSelectedWeapon()
    {
        PrepareX3EnemyAmmo(out var player, contact: 8);
        GiveAmmoWeapon(BaseEngine.FrostShieldWeaponId, 0);
        GiveAmmoWeapon(BaseEngine.TornadoFangWeaponId, 0x1800);
        Assert.True(engine.TrySelectWeapon(BaseEngine.TornadoFangWeaponId));
        CollectLaunchedAmmo(player, true);
        Assert.True(engine.Freezing);
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.FrostShieldWeaponId));
        Assert.Equal(0x1800, engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId));
    }
}
