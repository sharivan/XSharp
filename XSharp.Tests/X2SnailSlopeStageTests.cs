using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SnailSlopeStageTests
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void DescendTheFirstIceRampFromReadyWithPadInput(bool originalSlots, bool burner)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(6, 0);
        var game = stage.Game;
        for (int t = 0; t < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; t++)
            stage.Tick();
        var player = game.Player;
        Assert.True(player.Landed && !player.InputLocked);
        game.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        const string weapon = BaseEngine.SpeedBurnerWeaponId;
        game.TryUnlockWeapon(weapon);
        Assert.True(game.TrySelectWeapon(weapon));
        Assert.True(game.TrySetWeaponEnergy(weapon, 12 * 256));

        // Hold through the opening shot and jump over the first step.
        // Let terrain contact build the drift without injecting a speed.
        Keys charge = burner ? Keys.SHOT : Keys.NONE;
        for (int t = 0; t < 580 && player.Origin.X < 715; t++)
        {
            player.Invincible = true;
            stage.Tick(charge | (t >= 120 ? Keys.RIGHT : Keys.NONE) |
                       (t is >= 311 and < 331 ? Keys.JUMP : Keys.NONE));
        }
        Assert.InRange(player.PixelOrigin.X.Floor(), 715, 720);
        Assert.True(player.Landed);
        Assert.Equal((burner ? 11 : 12) * 256, game.GetWeaponEnergy(weapon));
        X2SpeedBurnerWeapon flame = null;
        if (burner)
        {
            // The release creates the flame. The next player pass uses its motion.
            stage.Tick(Keys.RIGHT);
            flame = Assert.Single(game.Entities.OfType<X2SpeedBurnerWeapon>(), w => w.Charged && w.Alive);
            Assert.True(flame.GroundedStart && flame.Burning && flame.Visible);
        }

        int speed = burner ? 1141 : 885;
        int edge = burner ? 5 : 7;
        for (int i = 0; i <= edge + 2; i++)
        {
            int previous = player.Origin.X.RawValue;
            stage.Tick(Keys.RIGHT | (burner ? Keys.NONE : Keys.DASH));
            // $08:C624 adds the previous slope velocity less eight. On
            // entering fall the slope alone moves X for one visit.
            int expected = i <= edge ? speed + 1016 : i == edge + 1 ? 1008 : speed + 1000;
            Assert.Equal(expected << 8, player.Origin.X.RawValue - previous);
            Assert.Equal(speed << 8, player.Velocity.X.RawValue);
            Assert.Equal(i < edge, player.Landed);
            Assert.Equal(i > edge, player.Falling);
            if (burner)
            {
                Assert.Equal(i <= edge, flame.Burning && flame.Visible);
                if (i <= edge) Assert.Equal(47 - i, (int)flame.BurningTimer);
            }
        }
        Assert.Equal((burner ? 8 : 12) * 256, game.GetWeaponEnergy(weapon));
    }
}
