using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ArmorCapsuleTests
{
    private static BaseEngine Host(string profile = "x3")
    {
        var engine = new Mock<BaseEngine>().Object;
        var manager = new DemoGameManager("capsule-test", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        return engine;
    }

    public static IEnumerable<object[]> Slots()
    {
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            foreach (var profile in new[] { "custom", "x1", "x2", "x3" })
                yield return new object[] { slot, profile };
    }

    [Theory]
    [MemberData(nameof(Slots))]
    public void BlueThenPinkGrantMatchingPartsIndependentlyOfTheBasePlayer(ArmorParts slot, string profile)
    {
        var engine = Host(profile);
        Assert.Equal(ArmorCapsuleAdmission.RequiresBasePart, engine.InspectX3ArmorCapsule(slot, true));
        Assert.False(engine.TryAcquireX3ArmorCapsule(slot, true));
        Assert.True(engine.TryAcquireX3ArmorCapsule(slot));
        Assert.Equal(new(OriginalGame.X3), engine.PlayerArmorEquipment.Get(slot));
        Assert.False(engine.TryAcquireX3ArmorCapsule(slot));
        Assert.True(engine.TryAcquireX3ArmorCapsule(slot, true));
        Assert.Equal(new(OriginalGame.X3, true), engine.PlayerArmorEquipment.Get(slot));
        Assert.False(engine.TryAcquireX3ArmorCapsule(slot, true));
        Assert.False(X3ArmorCapsulePolicy.IsPresent(engine.InspectX3ArmorCapsule(slot, true)));
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    public void AForeignPartDoesNotQualifyForItsX3ChipButCanBeReplacedByTheBlueReward(OriginalGame game)
    {
        var engine = Host();
        engine.EquipArmor(new ArmorLoadout { Arms = new(game), Body = new(OriginalGame.X1), Legs = new(OriginalGame.X2) });
        var before = engine.PlayerArmorEquipment;
        Assert.False(engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms, true));
        Assert.Equal(before, engine.PlayerArmorEquipment);
        Assert.True(engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms));
        Assert.Equal(new(OriginalGame.X3), engine.PlayerArmorEquipment.Arms);
        Assert.Equal(before.Body, engine.PlayerArmorEquipment.Body);
        Assert.Equal(before.Legs, engine.PlayerArmorEquipment.Legs);
    }

    [Fact]
    public void NativeChipRefusalsPreserveTheCapsuleAndDoNotRestrictExplicitCustomLoadouts()
    {
        var engine = Host();
        engine.EquipArmor(new ArmorLoadout { Helmet = new(OriginalGame.X3, true), Arms = new(OriginalGame.X3) });
        var before = engine.PlayerArmorEquipment;
        var admission = engine.InspectX3ArmorCapsule(ArmorParts.Arms, true);
        Assert.Equal(ArmorCapsuleAdmission.AnotherChipInstalled, admission);
        Assert.True(X3ArmorCapsulePolicy.IsPresent(admission));
        Assert.Equal(2, X3ArmorCapsulePolicy.NativeRefusalReason(admission));
        Assert.False(engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms, true));
        Assert.Equal(before, engine.PlayerArmorEquipment);
        Assert.Equal(1, X3ArmorCapsulePolicy.NativeRefusalReason(engine.InspectX3ArmorCapsule(ArmorParts.Body, true)));
        Assert.True(engine.TryEnhanceArmor(ArmorParts.Arms)); // Authoring intentionally bypasses capsule policy.
    }

    [Fact]
    public void NativeArmChipFillsItsAlreadyPrecachedResourceWithoutSelectingIt()
    {
        var engine = Host();
        engine.RegisterSpecialWeapon(new(BaseEngine.HyperChargeWeaponId, "Hyper Charge", 0x1C00, 0x400)
        {
            InitialEnergy = 0
        }, _ => false);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        Assert.True(engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms, true));
        Assert.Equal(0x1C00, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 0x100));
        Assert.False(engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms, true));
        Assert.Equal(0x100, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
    }

    [Fact]
    public void CombinedSlotsAndMissingSessionsDoNotChangeEquipment()
    {
        var engine = new Mock<BaseEngine>().Object;
        Assert.False(engine.TryAcquireX3ArmorCapsule(ArmorParts.Legs));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms | ArmorParts.Legs));
    }
}
