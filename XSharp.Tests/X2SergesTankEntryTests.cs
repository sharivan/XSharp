using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SergesTankEntryTests
{
    [Theory]
    [InlineData(true, 818, 16, false, true, 13)]
    [InlineData(false, 818, 16, false, true, 13)]
    [InlineData(true, 806, 32, true, false, 21)]
    [InlineData(true, 782, 32, false, true, 21)]
    [InlineData(true, 9999, 0, false, true, 0)]
    public void CameraLockSamplesTheCurrentSupportAndFinishesLandingBeforeTheGauge(
        bool slots, int jump, int length, bool dash, bool charge, int landing)
    {
        using var stage = new PackagedStage(slots, nativeCameraBounds: true);
        stage.LoadX2(10, 1, true);
        var game = stage.Game;
        game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)15, OriginalGame.X2));
        game.HealthCapacity = 32;
        var player = game.Player;
        var tank = game.Entities.OfType<SergesTank>().Single();
        int t = 0;
        while (tank.Control.Phase == SergesTankPhase.Waiting && t < 950)
        {
            Keys key = t >= 370 ? Keys.RIGHT : Keys.NONE;
            if (t is >= 739 and < 771 || t >= jump && t < jump + length) key |= Keys.JUMP;
            if (t is >= 738 and < 746 || dash && t >= jump - 1 && t < jump + 7) key |= Keys.DASH;
            if (charge) key |= Keys.SHOT;
            stage.Tick(key);
            t++;
        }
        Assert.Equal(SergesTankPhase.Approaching, tank.Control.Phase);
        Assert.True(player.InputLocked && game.BossIntroducing && player.Invincible);
        Assert.Equal(landing == 0, player.Landed);
        var entry = player.Origin;
        var speed = player.Velocity;
        var chargeAtLock = player.NativeBusterChargeState.Counter;
        Assert.Equal(charge, chargeAtLock > 0);
        int y = entry.Y.RawValue >> 8, vy = 0;
        // $08:A749 resets motion on the first airborne visit. Gravity
        // starts on the next one and $08:CC7F pushes up by at most two
        // integer pixels per visit, retaining the original fraction.
        for (int i = 1; i <= 60; i++)
        {
            stage.Tick(Keys.LEFT | Keys.JUMP);
            if (i > 1 && i <= landing)
            {
                vy += 64;
                y += vy;
            }
            if (i >= landing && landing != 0)
                y = System.Math.Max(361, (y >> 8) - 2) * 256 + (y & 255);
            Assert.Equal(entry.X, player.Origin.X);
            Assert.Equal(y, player.Origin.Y.RawValue >> 8);
            Assert.Equal(landing == 0 ? speed.X.RawValue : 0, player.Velocity.X.RawValue);
            Assert.Equal(vy, player.Velocity.Y.RawValue >> 8);
            Assert.Equal(i <= landing ? "Falling" : "Stand", player.CurrentAnimationName);
            Assert.Equal(chargeAtLock, player.NativeBusterChargeState.Counter);
        }
        Assert.True(player.Landed);
        Assert.True(player.InputLocked && player.Invincible);
        Assert.Equal(SergesTankPhase.Approaching, tank.Control.Phase);
        var landed = player.Origin;
        while (game.BossIntroducing && ++t < 1330)
        {
            stage.Tick(Keys.LEFT | Keys.JUMP);
            Assert.Equal(landed, player.Origin);
        }
        Assert.Equal(SergesTankPhase.Cannons, tank.Control.Phase);
        Assert.False(player.InputLocked || player.Invincible || game.BossIntroducing || player.Dying);
    }
}
