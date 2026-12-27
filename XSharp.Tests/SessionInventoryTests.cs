using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private GameManager InventoryManager(bool demo)
    {
        var level = new LevelDefinition("inventory-stage", () => new MemoryStream());
        GameManager manager = demo ? new DemoGameManager("inventory-demo", level) : new LevelTestGameManager(level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        return manager;
    }

    private Probe PrepareInventoryPause(OriginalGame game)
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        engine.HealthCapacity = player.Health = 16;
        engine.PauseMenu = PauseMenuProfile.FromName(game.ToString());
        Set("nativePauseController", game switch
        {
            OriginalGame.X1 => (INativePauseMenuController) new X1PauseMenuController(),
            OriginalGame.X2 => new X2PauseMenuController(),
            _ => new X3PauseMenuController()
        });
        return player;
    }

    private NativePauseMenuView InventoryPauseView() => (NativePauseMenuView) typeof(BaseEngine)
        .GetMethod("GetNativePauseView", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null)!;

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void NativePausePreservesEveryArmorMaskFromEquipmentAndLegacyInventory(OriginalGame game)
    {
        var inventory = InventoryManager(false).Context;
        PrepareInventoryPause(game);
        for (byte mask = 0; mask < 16; mask++)
        {
            var equipment = BizHawkStart.DecodeArmor(game, mask, 0);
            inventory.ArmorEquipment = equipment;
            Assert.Equal(mask, InventoryPauseView().ArmorMask);
            inventory.Armor = equipment.Parts;
            Assert.Null(inventory.ArmorEquipment);
            Assert.Equal(mask, InventoryPauseView().ArmorMask);
            if (game == OriginalGame.X3)
            {
                inventory.ArmorEquipment = BizHawkStart.DecodeArmor(game, (byte)(0xF0 | mask), (byte)(mask << 4));
                Assert.Equal(mask, InventoryPauseView().ArmorMask);
            }
        }
    }

    [Theory]
    [InlineData(true, OriginalGame.X1)]
    [InlineData(false, OriginalGame.X1)]
    [InlineData(true, OriginalGame.X2)]
    [InlineData(false, OriginalGame.X2)]
    [InlineData(true, OriginalGame.X3)]
    [InlineData(false, OriginalGame.X3)]
    public void SessionInventoryFillsDisplaysAndUsesReservesWithoutCampaignProgress(bool demo, OriginalGame game)
    {
        var manager = InventoryManager(demo);
        var player = PrepareInventoryPause(game);
        Assert.True(manager.TryCollect(PersistentItemKind.SubTank, "tank"));
        Assert.True(engine.TryStoreSubTankHealth(3, out bool full));
        Assert.False(full);
        Assert.Equal(3, manager.Context.GetSubTankEnergy("tank"));
        var view = InventoryPauseView();
        Assert.Equal(new[] { 3, -1, -1, -1 }, view.TankEnergy);
        player.Health = 10;
        Assert.False(engine.TryStoreSubTankHealth(1, out _));
        Assert.False(engine.TryUseSubTank("tank"));
        Set("paused", true);
        Assert.True(engine.TryUseSubTank("tank"));
        Assert.False(engine.TryUseSubTank("tank"));
        for (int tick = 0; tick < 80; tick++)
            engine.UpdatePauseMenu(Keys.NONE);
        Assert.Equal(13, player.Health.Floor());
        Assert.Equal(0, manager.Context.GetSubTankEnergy("tank"));
        Assert.Null(manager.Context.ActiveSubTank);
        Assert.IsNotType<CampaignContext>(manager.Context);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SessionInventoryRoundTripsAndHeartsRestoreCapacityAfterReload(bool demo)
    {
        var manager = InventoryManager(demo);
        Assert.True(manager.TryCollect(PersistentItemKind.HeartTank, "heart"));
        Assert.True(manager.TryCollect(PersistentItemKind.SubTank, "tank"));
        Assert.False(manager.TryCollect(PersistentItemKind.HeartTank, "heart"));
        manager.Context.SubTankEnergy["tank"] = 7;
        manager.Context.ActiveSubTank = new("tank", OriginalGame.X2, false, 7, 2);
        string saved = manager.CaptureState();
        manager.Context.SubTankEnergy["tank"] = 0;
        manager.RestoreState(saved);
        Assert.Single(manager.Context.HeartTanks);
        Assert.Equal(7, manager.Context.GetSubTankEnergy("tank"));
        Assert.Equal("tank", manager.Context.ActiveSubTank!.TankId);
        manager.OnLevelLoaded(engine, manager.InitialLevel);
        Assert.Equal(18, engine.HealthCapacity.Floor());
        manager.CompleteStage(manager.InitialLevel.Id);
        Assert.IsNotType<CampaignContext>(manager.Context);
        Assert.DoesNotContain("CompletedStages", manager.CaptureState());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void InvalidSessionReserveInventoryCannotReplaceTheActiveContext(bool demo)
    {
        var manager = InventoryManager(demo);
        var original = manager.Context;
        manager.Context.SubTankEnergy["unowned"] = 4;
        Assert.Throws<InvalidDataException>(() => manager.RestoreState(manager.CaptureState()));
        Assert.Same(original, manager.Context);
    }
}
