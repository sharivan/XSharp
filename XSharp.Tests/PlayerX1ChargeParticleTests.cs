using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1-strict", false)] [InlineData("x1-strict", true)]
    [InlineData("x1", false)] [InlineData("x1", true)]
    public void ActualX1ChargeEffectHonorsArmsAndTheSelectedClock(string profile, bool arms)
    {
        var player = PrepareEquippedX3Arms(profile);
        engine.EquipArmor(ArmorParts.Arms, arms ? new(OriginalGame.X1) : null);
        var update = typeof(Player).GetMethod("UpdateBusterChargeEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int frame = 0; frame < 400; frame++)
        {
            TickOnlyWeaponInput(player, Keys.SHOT);
            update.Invoke(player, null);
            if (player.ChargingEffect is not { } effect) continue;
            if (!arms) Assert.InRange(effect.NativeParticleStage, 1, 2);
            if (player.X1BusterChargeState.PaletteLevel == 1) Assert.Equal(3, effect.NativeParticleStage);
        }
        Assert.NotNull(player.ChargingEffect);
        Assert.Equal(arms ? 3 : 2, player.ChargingEffect.NativeParticleStage);
        TickOnlyWeaponInput(player, Keys.NONE);
        if (arms) Assert.Single(engine.Entities.OfType<X1ArmBusterWeapon>());
        else Assert.Single(engine.Entities.OfType<BusterCharged>());
    }
}
