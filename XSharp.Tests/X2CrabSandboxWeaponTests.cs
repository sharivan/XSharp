using XSharp.Engine;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CrabSandboxWeaponTests
{
    [Theory]
    [InlineData("x2", 3, BaseEngine.SilkShotWeaponId)]
    [InlineData("x2", 5, BaseEngine.SonicSlicerWeaponId)]
    [InlineData("x2", 7, BaseEngine.MagnetMineWeaponId)]
    [InlineData("all", 3, BaseEngine.SilkShotWeaponId)]
    [InlineData("all", 5, BaseEngine.SonicSlicerWeaponId)]
    [InlineData("all", 7, BaseEngine.MagnetMineWeaponId)]
    public void StartupGrantAllowsMenuSelectionAndFire(string inventory, int slot, string id)
    {
        using var stage = new PackagedStage(originalSlots: false);
        var game = stage.Game;
        game.PauseMenu = PauseMenuProfile.X2;
        const string option = "XSHARP_WEAPONS";
        string? previous = Environment.GetEnvironmentVariable(option);
        try
        {
            Environment.SetEnvironmentVariable(option, inventory);
            stage.LoadX2(3, 0, levelTest: true);
        }
        finally
        {
            Environment.SetEnvironmentVariable(option, previous);
        }

        // Use the sandbox input path. Unlocking or selecting by ID here would
        // mask missing rows because the cursor skips unavailable weapons.
        for (int i = 0; i < 500; i++) stage.Tick();
        stage.Tick(Keys.START);
        for (int i = 0; i < 90 && game.NativePausePhase != NativePauseMenuPhase.Active; i++) stage.Tick();
        Assert.Equal(NativePauseMenuPhase.Active, game.NativePausePhase);
        for (int i = 0; i < slot; i++)
        {
            stage.Tick(Keys.DOWN);
            stage.Tick();
        }
        stage.Tick(Keys.START);
        for (int i = 0; i < 90 && game.Paused; i++) stage.Tick();
        Assert.False(game.Paused);
        Assert.Equal(id, game.SelectedSpecialWeapon?.Id);
        Assert.Equal(0x1C00, game.GetWeaponEnergy(id));
        stage.Tick(Keys.SHOT);
        stage.Tick();
        Assert.Contains(game.ActivePlayerWeapons(game.Player), shot => shot.InventoryFamily == id);
        Assert.True(game.GetWeaponEnergy(id) < 0x1C00);
    }
}
