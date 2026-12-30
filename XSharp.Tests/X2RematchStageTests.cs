using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2RematchStageTests
{
    [Theory]
    [InlineData(true, true, 38)]
    [InlineData(false, true, 38)]
    [InlineData(true, false, 33)]
    [InlineData(false, false, 33)]
    public void ChargedBurnerYieldsToPadBeforeTheFirstShake(bool limited, bool fromFloor, int release)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(12, 1, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 340; i++) stage.Tick();
        var player = game.Player;
        const string weapon = BaseEngine.SpeedBurnerWeaponId;
        game.TryUnlockWeapon(weapon);
        Assert.True(game.TrySelectWeapon(weapon));
        Assert.True(game.TrySetWeaponEnergy(weapon, 12 * 256));
        for (int i = 0; i < release; i++)
            stage.Tick(Keys.LEFT | (i is >= 19 and < 26 ? Keys.JUMP : Keys.NONE));

        Assert.Equal(fromFloor, player.Landed);
        Assert.True(game.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(game.Entities.OfType<X2SpeedBurnerWeapon>(), s => s.Charged);
        for (int i = 0; i < 12 && !player.InputLocked; i++) stage.Tick(Keys.LEFT);

        // $2A:F06E requests $1E after the player and weapon visits.
        Assert.True(player.InputLocked && shot.Burning && shot.Visible);
        Assert.Equal(PlayerState.DASH, player.State);
        Assert.Equal(new Vector(440, 922), player.PixelOrigin);
        stage.Tick();
        Assert.False(shot.Burning || shot.Visible || shot.ProtectsFromEnemyContact);
        Assert.Equal(0, shot.Damage.Floor());
        Assert.True(shot.Alive && !shot.MarkedToRemove);
        Assert.Equal(PlayerState.FALL, player.State);
        Assert.Equal(new Vector(440, fromFloor ? 927 : 922), player.PixelOrigin);
        stage.Tick();
        Assert.True(!shot.Alive || shot.MarkedToRemove);
        Assert.Equal(fromFloor ? PlayerState.STAND : PlayerState.FALL, player.State);
        Assert.True(player.InputLocked);
        Assert.Equal(9 * 256, game.GetWeaponEnergy(weapon));
        for (int i = 0; i < 85 && game.Player == player; i++)
        {
            stage.Tick();
            Assert.DoesNotContain(game.Entities.OfType<X2SpeedBurnerWeapon>(), w => w.Alive && w.Visible);
        }
        Assert.NotSame(player, game.Player);
        Assert.Equal(5, game.CurrentCheckpoint.Point);
        Assert.Null(game.SelectedSpecialWeapon);
        Assert.Equal(9 * 256, game.GetWeaponEnergy(weapon));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FifthPadResetsTheSelectionAndStagWaitsForBothBeamSteps(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(12, 1, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 340; i++) stage.Tick();
        var departing = game.Player;
        Assert.True(departing.Standing);
        const string weapon = BaseEngine.SpeedBurnerWeaponId;
        game.TryUnlockWeapon(weapon);
        Assert.True(game.TrySelectWeapon(weapon));
        Assert.True(game.TrySetWeaponEnergy(weapon, 12));
        var cues = new List<byte>();
        game.NativeMusicRequested += (g, c) => { if (g == OriginalGame.X2) cues.Add(c); };
        for (int i = 0; i < 180 && game.Player == departing; i++)
        {
            Assert.Equal(weapon, game.SelectedSpecialWeapon?.Id);
            stage.Tick(departing.InputLocked ? Keys.NONE :
                Keys.LEFT | (i is >= 19 and < 26 ? Keys.JUMP : Keys.NONE));
        }
        Assert.Equal(5, game.CurrentCheckpoint.Point);
        Assert.NotSame(departing, game.Player);
        Assert.Null(game.SelectedSpecialWeapon);
        Assert.Equal(12, game.GetWeaponEnergy(weapon));
        bool beam = false, arrival = false, firstJump = false;
        for (int i = 0; i < 390; i++)
        {
            stage.Tick();
            var player = game.Player;
            var boss = game.Boss as FlameStag;
            if (player.State is PlayerState.SPAWN or PlayerState.SPAWN_END)
            {
                beam |= player.State == PlayerState.SPAWN;
                arrival |= player.State == PlayerState.SPAWN_END;
                Assert.False(player.InputLocked || boss is { Visible: true });
                Assert.Empty(cues);
            }
            if (boss is not { Visible: true }) continue;
            Assert.True(beam && arrival && player.Standing);
            Assert.Equal(new Vector(1280, 1280), game.Camera.LeftTop);
            if (!firstJump)
            {
                Assert.Equal(new Vector(1328, 1327), boss.PixelOrigin);
                Assert.Equal([0x27], cues);
                firstJump = true;
            }
            if (player.InputLocked) continue;
            Assert.True(game.BossBattle);
            Assert.Equal(32, boss.Health.Floor());
            Assert.Equal([0x27, 0x1A], cues);
            return;
        }
        Assert.Fail("The fifth pad did not lead to a playable Flame Stag battle.");
    }
}
