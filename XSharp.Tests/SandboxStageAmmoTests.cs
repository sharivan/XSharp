using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public sealed class SandboxStageAmmoTests
{
    private static BaseEngine Host(string mode, LevelDefinition first)
    {
        var engine = new Mock<BaseEngine>().Object;
        GameManager manager = mode switch
        {
            "sandbox" => new LevelTestGameManager(first),
            "demo" => new DemoGameManager("demo", first),
            _ => new CampaignGameManager("campaign", [first], first.Id)
        };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.RegisterSpecialWeapon(new("fractional", "Fractional", 7168, 128) { EnergyUnitsPerPoint = 256 }, _ => true);
        engine.RegisterSpecialWeapon(new("custom", "Custom", 13, 2) { InitialEnergy = 5 }, _ => true);
        engine.RegisterSpecialWeapon(new("locked", "Locked", 28, 1), _ => true);
        Assert.True(engine.TryUnlockWeapon("fractional"));
        Assert.True(engine.TryUnlockWeapon("custom"));
        Assert.True(engine.TrySetWeaponEnergy("fractional", 1));
        Assert.True(engine.TrySetWeaponEnergy("custom", 0));
        Assert.True(engine.TrySelectWeapon("custom"));
        manager.OnLevelLoaded(engine, first);
        return engine;
    }

    private static void AssertSavedAmmo(BaseEngine engine)
    {
        Assert.Equal(1, engine.GetWeaponEnergy("fractional"));
        Assert.Equal(0, engine.GetWeaponEnergy("custom"));
        Assert.Equal("custom", engine.SelectedSpecialWeapon!.Id);
        Assert.DoesNotContain("locked", engine.GameManager.Context.WeaponEnergy.Keys);
    }

    [Theory]
    [InlineData("sandbox")]
    [InlineData("campaign")]
    [InlineData("demo")]
    public void DeathReturnsToBusterWithoutGrantingExtraAmmo(string mode)
    {
        var first = new LevelDefinition("X2/02", () => Stream.Null);
        var engine = Host(mode, first);
        var channel = new Mock<SoundChannel>(new object[] { 0f });
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        typeof(BaseEngine).GetField("soundChannels", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(engine, Enumerable.Repeat(channel.Object, 4).ToList());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        engine.StartDyingEffect();
        AssertSavedAmmo(engine);
        engine.ReloadLevelTransition();
        engine.GameManager.OnLevelLoaded(engine, first);
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Null(engine.GameManager.Context.SelectedWeaponId);
        Assert.Equal(1, engine.GetWeaponEnergy("fractional"));
        Assert.Equal(0, engine.GetWeaponEnergy("custom"));
        Assert.True(engine.TrySelectWeapon("custom"));
    }

    [Fact]
    public void SandboxClearRestartsOnBusterWithEveryUnlockedWeaponFullExactlyOnce()
    {
        var first = new LevelDefinition("X2/09", () => Stream.Null);
        var engine = Host("sandbox", first);
        var manager = engine.GameManager;
        var before = manager.CaptureState();
        manager.CompleteStage(first.Id);
        AssertSavedAmmo(engine);
        var victory = manager.CaptureState();

        // Loading a pre-victory save discards the pending reward.
        manager.RestoreState(before);
        manager.OnLevelLoaded(engine, first);
        Assert.Equal(1, engine.GetWeaponEnergy("fractional"));
        Assert.Null(engine.SelectedSpecialWeapon);

        manager.RestoreState(victory);
        manager.OnLevelLoaded(engine, first);
        Assert.Equal(7168, engine.GetWeaponEnergy("fractional"));
        Assert.Equal(13, engine.GetWeaponEnergy("custom"));
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Null(manager.Context.SelectedWeaponId);
        Assert.DoesNotContain("locked", manager.Context.WeaponEnergy.Keys);

        Assert.True(engine.TrySetWeaponEnergy("fractional", 23));
        Assert.True(engine.TrySelectWeapon("custom"));
        manager.OnLevelLoaded(engine, first);
        Assert.Equal(23, engine.GetWeaponEnergy("fractional"));
        Assert.Null(engine.SelectedSpecialWeapon);
    }

    [Theory]
    [InlineData("sandbox", true)]
    [InlineData("demo", false)]
    [InlineData("campaign", false)]
    public void SandboxRetriesSelectBusterAndStageChangesAlsoRefillOwnedWeapons(string mode, bool refill)
    {
        var first = new LevelDefinition("X1/02", () => Stream.Null);
        var engine = Host(mode, first);
        var manager = engine.GameManager;
        var inventory = manager.Context;
        AssertSavedAmmo(engine);
        string saved = manager.CaptureState();
        manager.OnLevelLoaded(engine, new(first.Id, () => Stream.Null));
        if (refill)
        {
            Assert.Null(engine.SelectedSpecialWeapon);
            Assert.Equal(1, engine.GetWeaponEnergy("fractional"));
            Assert.Equal(0, engine.GetWeaponEnergy("custom"));
            Assert.True(engine.TrySelectWeapon("custom"));
        }
        else AssertSavedAmmo(engine);
        manager.OnLevelLoaded(engine, new("X2/02", () => Stream.Null));
        Assert.Same(inventory, manager.Context);
        if (refill)
        {
            Assert.Equal(7168, engine.GetWeaponEnergy("fractional"));
            Assert.Equal(13, engine.GetWeaponEnergy("custom"));
            Assert.Null(engine.SelectedSpecialWeapon);
            Assert.Null(inventory.SelectedWeaponId);
            Assert.DoesNotContain("locked", inventory.WeaponEnergy.Keys);
        }
        else AssertSavedAmmo(engine);
        manager.RestoreState(saved);
        AssertSavedAmmo(engine);
    }
}
