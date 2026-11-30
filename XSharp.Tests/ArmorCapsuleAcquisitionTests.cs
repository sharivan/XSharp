using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class ArmorCapsuleAcquisitionTests
{
    private static BaseEngine Host(string profile)
    {
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("capsule-test", new LevelDefinition("stage", () => new MemoryStream())));
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        return engine;
    }

    public static IEnumerable<object[]> Cases()
    {
        foreach (OriginalGame game in Enum.GetValues<OriginalGame>())
            foreach (string profile in new[] { "custom", "x1", "x2", "x3" })
                foreach (ArmorParts slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
                    yield return new object[] { game, profile, slot };
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void OrdinaryCapsulesGrantTheirOwnSourceAndNeverSelectOrReplaceOtherSlots(OriginalGame game, string profile, ArmorParts slot)
    {
        var engine = Host(profile);
        engine.EquipArmor(new ArmorLoadout { Body = new(OriginalGame.X1), Legs = new(OriginalGame.X2) }.With(slot, null));
        var before = engine.PlayerArmorEquipment;
        Assert.True(engine.TryAcquireArmorCapsule(game, slot));
        Assert.Equal(before.With(slot, new(game)), engine.PlayerArmorEquipment);
        Assert.False(engine.TryAcquireArmorCapsule(game, slot));
        Assert.Null(engine.SelectedSpecialWeapon);
    }

    [Theory]
    [InlineData(ArmorParts.Helmet, BaseEngine.ItemTracerWeaponId, 1)]
    [InlineData(ArmorParts.Body, BaseEngine.GigaCrushWeaponId, 0x1C00)]
    public void X2AcquisitionFillsItsNativeResourceOnceWithoutChangingItsSelection(ArmorParts slot, string id, int capacity)
    {
        var engine = Host("custom");
        engine.RegisterSpecialWeapon(new(id, "Native capsule reward", capacity, 0)
        {
            InitialEnergy = 0
        }, _ => false);
        Assert.True(engine.TryAcquireArmorCapsule(OriginalGame.X2, slot));
        Assert.Equal(capacity, engine.GetWeaponEnergy(id));
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.True(engine.TrySetWeaponEnergy(id, 0));
        Assert.False(engine.TryAcquireArmorCapsule(OriginalGame.X2, slot));
        Assert.Equal(0, engine.GetWeaponEnergy(id));
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    public void ChipRequestsAreRejectedForOtherGamesWithoutMutatingEquipment(OriginalGame game)
    {
        var engine = Host("x3");
        var before = engine.PlayerArmorEquipment;
        Assert.Throws<ArgumentException>(() => engine.TryAcquireArmorCapsule(game, ArmorParts.Arms, true));
        Assert.Equal(before, engine.PlayerArmorEquipment);
    }
}
