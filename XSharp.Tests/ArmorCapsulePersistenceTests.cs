using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class ArmorCapsulePersistenceTests
{
    private static readonly ArmorParts[] Slots = [ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs];
    private static BaseEngine Host(string manager)
    {
        var level = new LevelDefinition("stage", () => new MemoryStream());
        GameManager game = manager switch
        {
            "campaign" => new CampaignGameManager("capsule", [level], level.Id),
            "sandbox" => new LevelTestGameManager(level),
            _ => new DemoGameManager("capsule", level)
        };
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, game);
        return engine;
    }
    public static IEnumerable<object[]> Acquisitions =>
        from manager in new[] { "demo", "sandbox", "campaign" }
        from game in Enum.GetValues<OriginalGame>()
        from slot in Slots
        select new object[] { manager, game, slot };

    [Theory, MemberData(nameof(Acquisitions))]
    public void CollectedPartsStayAcquiredWhenUnequippedAndAfterSessionRestore(string manager, OriginalGame game, ArmorParts slot)
    {
        var engine = Host(manager);
        Assert.True(engine.TryAcquireArmorCapsule(game, slot));
        Assert.True(engine.GameManager.OwnsArmorUpgrade(game, slot));
        engine.EquipArmor(ArmorLoadout.Empty);
        string saved = engine.GameManager.CaptureState();
        engine.GameManager.Context.CollectedItems.Clear();
        engine.GameManager.RestoreState(saved);
        Assert.Equal(ArmorLoadout.Empty, engine.PlayerArmorEquipment);
        Assert.Equal(ArmorCapsuleAdmission.AlreadyAcquired, engine.InspectArmorCapsule(game, slot));
        Assert.False(engine.TryAcquireArmorCapsule(game, slot));
        Assert.Equal(ArmorLoadout.Empty, engine.PlayerArmorEquipment);
        Assert.False(engine.GameManager.OwnsArmorUpgrade(game == OriginalGame.X1 ? OriginalGame.X2 : OriginalGame.X1, slot));
    }

    [Theory]
    [InlineData("demo")]
    [InlineData("sandbox")]
    [InlineData("campaign")]
    public void UnequippingAnAcquiredX3ChipDoesNotAllowAnotherNativeChip(string manager)
    {
        var engine = Host(manager);
        Assert.True(engine.TryAcquireArmorCapsule(OriginalGame.X3, ArmorParts.Arms));
        Assert.True(engine.TryAcquireArmorCapsule(OriginalGame.X3, ArmorParts.Arms, true));
        Assert.True(engine.TryAcquireArmorCapsule(OriginalGame.X3, ArmorParts.Body));
        engine.EquipArmor(ArmorLoadout.Empty);
        string saved = engine.GameManager.CaptureState();
        engine.GameManager.RestoreState(saved);
        Assert.Equal(ArmorCapsuleAdmission.AnotherChipInstalled, engine.InspectX3ArmorCapsule(ArmorParts.Body, true));
        Assert.False(engine.TryAcquireX3ArmorCapsule(ArmorParts.Body, true));
        Assert.Equal(ArmorCapsuleAdmission.AlreadyAcquired, engine.InspectX3ArmorCapsule(ArmorParts.Arms, true));
        Assert.Equal(ArmorLoadout.Empty, engine.PlayerArmorEquipment);
    }

    [Theory]
    [InlineData("demo")]
    [InlineData("sandbox")]
    [InlineData("campaign")]
    public void AnOwnedNormalPartCanReceiveItsChipWhileAForeignPartIsEquipped(string manager)
    {
        var engine = Host(manager);
        Assert.True(engine.TryAcquireArmorCapsule(OriginalGame.X3, ArmorParts.Legs));
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
        Assert.Equal(ArmorCapsuleAdmission.Available, engine.InspectX3ArmorCapsule(ArmorParts.Legs, true));
        Assert.True(engine.TryAcquireX3ArmorCapsule(ArmorParts.Legs, true));
        Assert.Equal(new(OriginalGame.X3, true), engine.PlayerArmorEquipment.Legs);
    }

    [Fact]
    public void AuthoredMultipleChipsDoNotCreateCollectionProgress()
    {
        var engine = Host("sandbox");
        engine.EquipArmor(new ArmorLoadout { Arms = new(OriginalGame.X3, true), Body = new(OriginalGame.X3, true) });
        Assert.Empty(engine.GameManager.Context.CollectedItems);
        engine.EquipArmor(ArmorLoadout.Empty);
        Assert.Equal(ArmorCapsuleAdmission.Available, engine.InspectArmorCapsule(OriginalGame.X3, ArmorParts.Arms));
        Assert.Equal(ArmorCapsuleAdmission.RequiresBasePart, engine.InspectArmorCapsule(OriginalGame.X3, ArmorParts.Arms, true));
    }

    [Fact]
    public void DuplicateUnequippedCapsulesCannotRefillSpentNativeResources()
    {
        var engine = Host("demo");
        engine.RegisterSpecialWeapon(new(BaseEngine.GigaCrushWeaponId, "Giga", 0x1C00, 0)
        {
            InitialEnergy = 0
        }, _ => false);
        Assert.True(engine.TryAcquireArmorCapsule(OriginalGame.X2, ArmorParts.Body));
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 0));
        engine.EquipArmor(ArmorLoadout.Empty);
        Assert.False(engine.TryAcquireArmorCapsule(OriginalGame.X2, ArmorParts.Body));
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId));
    }

    [Theory]
    [InlineData(ArmorParts.Helmet)]
    [InlineData(ArmorParts.Arms)]
    [InlineData(ArmorParts.Body)]
    [InlineData(ArmorParts.Legs)]
    public void AChipCollectedWithAStartupPartAlsoPersistsOwnershipOfThatBasePart(ArmorParts slot)
    {
        var engine = Host("sandbox");
        engine.EquipArmor(slot, new(OriginalGame.X3));
        Assert.False(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, slot));
        Assert.True(engine.TryAcquireX3ArmorCapsule(slot, true));
        engine.EquipArmor(ArmorLoadout.Empty);
        Assert.True(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, slot));
        Assert.True(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, slot, true));
        Assert.False(engine.TryAcquireArmorCapsule(OriginalGame.X3, slot));
    }
}
