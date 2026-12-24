using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(OriginalGame.X1, false)]
    [InlineData(OriginalGame.X1, true)]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, false)]
    [InlineData(OriginalGame.X3, true)]
    public void ForeignWeaponPauseDistinguishesExplicitBusterFromUnchangedCursor(OriginalGame game, bool selectBuster)
    {
        var session = InventoryManager(demo: false).Context;
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.HealthCapacity = player.Health = 16;
        engine.PauseMenu = PauseMenuProfile.FromName(game.ToString());
        engine.RegisterSpecialWeapon(new("homing_torpedo", "Torpedo", 28, 1) { SourceGame = OriginalGame.X1 }, _ => false);
        engine.RegisterSpecialWeapon(new("crystal_hunter", "Crystal", 28, 1) { SourceGame = OriginalGame.X2 }, _ => false);
        engine.RegisterSpecialWeapon(new("acid_burst", "Acid", 28, 1) { SourceGame = OriginalGame.X3 }, _ => false);
        string foreign = game == OriginalGame.X3 ? "crystal_hunter" : "acid_burst";
        engine.ApplyInitialWeaponOptions(name => name switch
        {
            "XSHARP_WEAPONS" => "all",
            "XSHARP_WEAPON" => foreign,
            _ => null
        });
        Assert.True(engine.TrySetWeaponEnergy(foreign, 11));
        var energy = session.WeaponEnergy.ToArray();

        engine.PauseGame();
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        var clock = (NativePauseMenuClock) typeof(BaseEngine).GetField("nativePauseClock", hidden)!.GetValue(engine)!;
        clock.Restore(new(NativePauseMenuPhase.Active, 1));
        var controller = (INativePauseMenuController) typeof(BaseEngine).GetField("nativePauseController", hidden)!.GetValue(engine)!;
        Assert.Equal(0, controller.Cursor);
        if (selectBuster)
        {
            engine.UpdatePauseMenu(Keys.DOWN);
            Assert.Equal(1, controller.Cursor);
            engine.UpdatePauseMenu(Keys.UP);
            Assert.Equal(0, controller.Cursor);
        }
        Assert.Equal(foreign, engine.SelectedSpecialWeapon?.Id);
        var saved = typeof(BaseEngine).GetMethod("CaptureNativePauseMenuSnapshot", hidden)!.Invoke(engine, null);
        if (!selectBuster)
            engine.UpdatePauseMenu(Keys.DOWN);
        typeof(BaseEngine).GetMethod("RestoreNativePauseMenuSnapshot", hidden)!.Invoke(engine, [saved]);
        engine.UpdatePauseMenu(Keys.START);
        Assert.Equal(NativePauseMenuPhase.Closing, engine.NativePausePhase);
        Assert.Equal(selectBuster ? null : foreign, session.SelectedWeaponId);
        Assert.Equal(energy, session.WeaponEnergy.ToArray());
    }
}
