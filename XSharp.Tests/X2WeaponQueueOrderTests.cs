using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WeaponQueueOrdersTheCrystalAndChargedAuraByOwnedSlot(bool crystalFirst)
    {
        PrepareX2CameraPool(true);
        PrepareFacingSprite<X2CrystalHunterWeapon>(BaseEngine.CrystalHunterSheet, "Original", 16);
        PrepareFacingSprite<X2SpeedBurnerWeapon>(BaseEngine.SpeedBurnerAuraSheet, "Original", 3);
        var crystal = engine.Entities.Create<X2CrystalHunterWeapon>().Target;
        var aura = engine.Entities.Create<X2SpeedBurnerWeapon>(new { Charged = true }).Target;
        Assert.Null(crystal.ReleasedQueue);
        Assert.Null(aura.ReleasedQueue);
        X2SpecialWeapon first = crystalFirst ? crystal : aura;
        X2SpecialWeapon second = crystalFirst ? aura : crystal;
        var slots = SnesObjectPoolController.X2PlayerWeapons(engine);
        Assert.True(slots.TryReserveUntilDeath(first, out var lower));
        Assert.True(slots.TryReserveUntilDeath(second, out var higher));
        Assert.True(lower.Address < higher.Address);
        var dust = new NativeDashDust();
        dust.AssignSlot(new(0x1838, 0, 0));
        Assert.Equal(0, dust.GetSpawnPriority([first, second]));
        Assert.Equal(-1, first.GetSpawnPriority([dust]));
        Assert.Equal((byte)0, first.ReleasedQueue);
        Assert.Equal((byte)0, second.ReleasedQueue);
        Assert.Equal(0, second.GetSpawnPriority([first]));
        Assert.Equal(-1, first.GetSpawnPriority([second]));

        engine.UseOriginalObjectSlots = false;
        Assert.Null(first.ReleasedQueue);
        Assert.Null(second.ReleasedQueue);
    }

    [Fact]
    public void X2WeaponQueueDoesNotAssignTheChargedSelectorToAnOrdinaryFlame()
    {
        PrepareX2CameraPool(true);
        PrepareFacingSprite<X2SpeedBurnerWeapon>(BaseEngine.SpeedBurnerSheet, "Original", 17);
        var ordinary = engine.Entities.Create<X2SpeedBurnerWeapon>().Target;
        var slots = SnesObjectPoolController.X2PlayerWeapons(engine);
        Assert.True(slots.TryReserveUntilDeath(ordinary, out _));
        Assert.Null(ordinary.ReleasedQueue);
    }
}
