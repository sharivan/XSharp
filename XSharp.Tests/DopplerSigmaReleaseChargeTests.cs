using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    [FinalRoom]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void KaiserReleasePrimesHeldOrFreshFireWithoutEmittingAPellet(bool previous, bool shoot)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        CapturedFight(stage, 3);
        var player = game.Player;
        player.PushKeys(previous ? Keys.SHOT : Keys.NONE);
        for (int t = 1; t <= 2; t++)
        {
            stage.Tick(shoot ? Keys.SHOT : Keys.NONE);
            Assert.False(player.InputLocked);
            Assert.False(player.Shooting);
            var state = player.NativeBusterChargeState;
            Assert.Equal(shoot ? 2 : 0, state.Phase);
            Assert.Equal(shoot ? t - 1 : 0, state.Counter);
            Assert.DoesNotContain(game.Entities.OfType<NativeX3Buster>(), e => e.Alive);
        }
    }

    [FinalRoom]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X3, false)]
    [InlineData(OriginalGame.X3, true)]
    public void KaiserReleaseLeavesUpgradedArmsAndTheirStockAlone(OriginalGame arms, bool stored)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        CapturedFight(stage, 3);
        var player = game.Player;
        var session = game.GameManager.Context;
        session.ArmorEquipment = new ArmorLoadout { Arms = new ArmorPartEquipment(arms) };
        if (stored) player.RestoreNativeBusterCharge(new(201, 0, 1, 2, 4, 0, 2));
        var before = player.NativeBusterChargeState;
        stage.Tick(Keys.SHOT);
        Assert.Equal(before, player.NativeBusterChargeState);
        Assert.DoesNotContain(game.Entities.OfType<NativeX3Buster>(), e => e.Alive);
    }

    [FinalRoom]
    [InlineData(20)]
    public void LiftReleaseKeepsChargeAndBlinkAlignedThroughTheWallShot(int shift)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        CapturedFight(stage, 3);
        RestoreLiftSlots(game);
        for (int t = 1; t <= 185; t++)
        {
            stage.Tick(WallRoute(t, shift));
            var state = game.Player.NativeBusterChargeState;
            Assert.Equal(System.Math.Min(t - 1, 183), state.Counter);
            Assert.Equal(t < 21 ? 2 : t < 81 ? 4 : t < 185 ? 6 : 0, state.Phase);
            Assert.Equal(t < 21 ? 0 : t < 81 ? 4 : t < 185 ? 2 : 0, state.PaletteLevel);
            Assert.Equal(t < 21 || t == 185 ? 0 : t < 25 ? 25 - t : 1 + (t & 1), state.PaletteTimer);
            bool white = t is >= 25 and < 185 && t % 4 is 1 or 2;
            Assert.Equal(white ? "chargeLevel1Palette" : "x1NormalPalette", game.Player.PaletteName);
            var shots = game.Entities.OfType<NativeX3Buster>().Where(e => e.Alive);
            if (t < 185) Assert.Empty(shots);
            else Assert.Equal(3, Assert.Single(shots).WeaponId);
        }
    }
}
