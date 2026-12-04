using Moq;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

public sealed class WeaponOptionsTests
{
    private static BaseEngine Engine()
    {
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("weapon-options", new("test", () => new MemoryStream())));
        engine.ConsoleAutoConfig = false;
        engine.RegisterSpecialWeapon(new("alpha", "Alpha", 28, 1), _ => false);
        engine.RegisterSpecialWeapon(new("beta", "Beta", 0x1C00, 0x100)
            { EnergyUnitsPerPoint = 256, InitialEnergy = 0 }, _ => false);
        return engine;
    }
    private static void Execute(BaseEngine engine, string command)
    {
        engine.Console.Enqueue(command); engine.Console.AdvanceFrame();
    }
    [Fact]
    public void ListingIsReadOnlyWhileGivingAndRefillingRequireCheats()
    {
        var engine = Engine();
        Execute(engine, "weapon_list; weapon_give all");
        Assert.Empty(engine.UnlockedSpecialWeapons);
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("alpha: Alpha; unowned"));
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("without sv_cheats 1"));
        Execute(engine, "sv_cheats 1; weapon_give all; weapon_select beta; weapon_energy beta 2.5");
        Assert.Equal(2, engine.UnlockedSpecialWeapons.Count());
        Assert.Equal(640, engine.GetWeaponEnergy("beta"));
        Assert.Equal("beta", engine.SelectedSpecialWeapon.Id);
        Execute(engine, "weapon_give beta; weapon_list");
        Assert.Equal(0x1C00, engine.GetWeaponEnergy("beta"));
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("beta: Beta; selected; energy 28/28"));
    }
    [Fact]
    public void UnknownConsoleIdsNeverGiveOtherWeaponsAsASideEffect()
    {
        var engine = Engine();
        Execute(engine, "sv_cheats 1; weapon_give alpha,unknown");
        Assert.Empty(engine.UnlockedSpecialWeapons);
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("Unknown weapon 'unknown'"));
    }
    [Fact]
    public void StartupGrantsAndSelectsAfterRegistrationWithoutNeedingLiveCheats()
    {
        var engine = Engine();
        engine.ApplyInitialWeaponOptions(name => name == "XSHARP_WEAPONS" ? "alpha,beta,alpha" : "beta");
        Assert.False(engine.Console.Cheats);
        Assert.Equal(2, engine.UnlockedSpecialWeapons.Count());
        Assert.Equal("beta", engine.SelectedSpecialWeapon.Id);
        Assert.Equal(0x1C00, engine.GetWeaponEnergy("beta"));
        engine.TrySetWeaponEnergy("beta", 123);
        engine.ApplyInitialWeaponOptions(_ => "all");
        Assert.Equal(123, engine.GetWeaponEnergy("beta")); // map loads cannot refill startup stock.
    }
    [Theory]
    [InlineData("alpha,unknown", "alpha")]
    [InlineData("alpha", "beta")]
    [InlineData("all", "unknown")]
    public void InvalidStartupRequestsAreAtomicAndWarnOnlyOnce(string inventory, string selection)
    {
        var engine = Engine();
        string Read(string name) => name == "XSHARP_WEAPONS" ? inventory : selection;
        engine.ApplyInitialWeaponOptions(Read);
        Assert.Empty(engine.UnlockedSpecialWeapons); Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Single(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Warning);
        engine.ApplyInitialWeaponOptions(Read);
        Assert.Single(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Warning);
    }
    [Fact]
    public void AllIncludesOnlyRegisteredContentAndBusterSelectionKeepsExistingOwnership()
    {
        var engine = Engine();
        engine.ApplyInitialWeaponOptions(name => name == "XSHARP_WEAPONS" ? "all" : "buster");
        Assert.Equal(2, engine.UnlockedSpecialWeapons.Count()); Assert.Null(engine.SelectedSpecialWeapon);
        string saved = engine.GameManager.CaptureState();
        engine.TrySelectWeapon("alpha"); engine.TrySetWeaponEnergy("beta", 0);
        engine.GameManager.RestoreState(saved);
        Assert.Null(engine.SelectedSpecialWeapon); Assert.Equal(0x1C00, engine.GetWeaponEnergy("beta"));
    }
}
