using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeWeaponEnergyTests
{
    [Theory]
    [InlineData(1, false, false, 256, 768)] [InlineData(1, true, false, 256, 768)]
    [InlineData(1, false, true, 256, 768)] [InlineData(1, true, true, 256, 768)]
    [InlineData(2, false, false, 256, 768)] [InlineData(2, true, false, 256, 512)]
    [InlineData(2, false, true, 256, 768)] [InlineData(2, true, true, 128, 384)]
    [InlineData(3, false, false, 256, 768)] [InlineData(3, true, false, 256, 512)]
    [InlineData(3, false, true, 256, 768)] [InlineData(3, true, true, 128, 384)]
    public void SharedEmissionSeparatesTheBaseAndAdditionalChargeDiscounts(int game, bool helmet, bool body, int normal, int charged)
    {
        Assert.Equal(normal, NativeWeaponEnergyCost.Calculate(game, 256, 512, false, helmet, body));
        Assert.Equal(charged, NativeWeaponEnergyCost.Calculate(game, 256, 512, true, helmet, body));
    }
    [Fact]
    public void NativeLogicalShiftsRoundEachParcelDownSeparately()
    {
        Assert.Equal(2, NativeWeaponEnergyCost.Calculate(2, 3, 3, true, true, true));
        Assert.Equal(4, NativeWeaponEnergyCost.Calculate(3, 3, 3, true, true, false));
        Assert.Equal(6, NativeWeaponEnergyCost.Calculate(1, 3, 3, true, true, true));
    }
    [Theory]
    [InlineData(OriginalGame.X2)] [InlineData(OriginalGame.X3)]
    public void OnlyMatchingHeadAndBodyDiscountTheBaseAndArmsBootsAreNotRequired(OriginalGame game)
    {
        var engine = Engine();
        var other = game == OriginalGame.X2 ? OriginalGame.X3 : OriginalGame.X2;
        engine.EquipArmor(ArmorParts.Helmet, new(game)); engine.EquipArmor(ArmorParts.Body, new(other));
        Assert.Equal(256, engine.GetNativeWeaponEnergyCost(game, 256));
        Assert.Equal(512, engine.GetNativeWeaponEnergyCost(game, 256, 512, true));
        engine.EquipArmor(ArmorParts.Body, new(game));
        Assert.Equal(128, engine.GetNativeWeaponEnergyCost(game, 256));
        Assert.Equal(384, engine.GetNativeWeaponEnergyCost(game, 256, 512, true));
        engine.EquipArmor(ArmorParts.Arms, new(game)); engine.EquipArmor(ArmorParts.Legs, new(game));
        Assert.Equal(384, engine.GetNativeWeaponEnergyCost(game, 256, 512, true));
    }
    [Fact]
    public void EmissionIntegratesThePolicyWithoutDiscountingCustomWeaponsOrRejectedShots()
    {
        var engine = Engine(); bool accept = true;
        foreach (bool native in new[] { true, false })
        {
            string id = native ? "native" : "custom";
            engine.RegisterSpecialWeapon(new(id, id, 7168, 256) { ChargedShotCost = 768,
                SourceGame = OriginalGame.X2, ChargeGame = OriginalGame.X2, EnergyUnitsPerPoint = 256,
                MinimumShotEnergy = 256, NativeEnergyCosts = native },
                new(_ => accept) { ChargedFire = _ => accept });
            engine.TryUnlockWeapon(id);
        }
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X2));
        engine.TrySelectWeapon("native");
        Assert.True(engine.TryFireSelectedWeapon(new Player(), true)); Assert.Equal(6656, engine.GetWeaponEnergy("native"));
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        Assert.True(engine.TryFireSelectedWeapon(new Player(), true)); Assert.Equal(6272, engine.GetWeaponEnergy("native"));
        accept = false; Assert.False(engine.TryFireSelectedWeapon(new Player(), true)); Assert.Equal(6272, engine.GetWeaponEnergy("native"));
        accept = true; engine.TrySetWeaponEnergy("native", 255);
        Assert.False(engine.TryFireSelectedWeapon(new Player(), false)); Assert.Equal(255, engine.GetWeaponEnergy("native"));
        engine.TrySetWeaponEnergy("native", 256); Assert.True(engine.TryFireSelectedWeapon(new Player(), true));
        Assert.Equal(0, engine.GetWeaponEnergy("native"));
        engine.TrySelectWeapon("custom"); Assert.True(engine.TryFireSelectedWeapon(new Player(), true));
        Assert.Equal(6400, engine.GetWeaponEnergy("custom"));
    }
    [Fact]
    public void NativeCostOptInRequiresAnOriginalSourceAndAValidAdditionalCost()
    {
        Assert.Throws<ArgumentException>(() => new SpecialWeaponDefinition("bad", "Bad", 28, 1) { NativeEnergyCosts = true }.Validate());
        Assert.Throws<ArgumentException>(() => new SpecialWeaponDefinition("bad", "Bad", 28, 2)
            { SourceGame = OriginalGame.X2, NativeEnergyCosts = true, ChargedShotCost = 1, ChargeGame = OriginalGame.X2 }.Validate());
    }
    private static BaseEngine Engine()
    {
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("weapon-energy", new("test", () => new MemoryStream())));
        return engine;
    }
}
