using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Engine.Players.X2ShoryukenActionControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2ShoryukenFinishTests
{
    [Fact]
    public void ViolenLosesTheLastHitPointOnTheRise()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(9, 2);
        var game = stage.Game;
        var boss = Assert.Single(game.Entities.OfType<Violen>());
        for (int i = 0; i < 860 && boss.WeaponPart is not { Alive: true }; i++)
            stage.Tick(Keys.RIGHT);
        var player = game.Player;
        for (int i = 0; i < 430 && (player.InputLocked || boss.Health < 32); i++)
            stage.Tick();
        for (int i = 0; i < 100 && boss.Control.Receiver != 0x1F; i++)
            stage.Tick();
        Assert.Equal(0x1F, boss.Control.Receiver);
        game.PlayerHasShoryuken = true;
        player.Health = 32;
        player.Invincible = true;
        player.Origin = (boss.Origin.X - 12, player.Origin.Y);
        foreach (var input in new[] { Keys.RIGHT, Keys.DOWN, Keys.DOWN | Keys.RIGHT, Keys.SHOT })
            stage.Tick(input);

        var start = player.Origin;
        for (int t = 1; t <= 7; t++)
        {
            if (t == 6) boss.Health = 1;
            stage.Tick();
        }
        Assert.Equal(0, boss.Health);
        Assert.True(player.InputLocked && player.Shoryukening);
        Check(Phase.Diagonal, 109, 1559, 2163);
        Assert.Equal(start + player.Velocity, player.Origin);
        stage.Tick();
        Check(Phase.Diagonal, 109, 1485, 2099);
        var held = (player.Origin, player.Velocity, player.TechniqueSnapshot.ShoryukenAction);
        // $08:DC9C restores the action on the last held visit. Movement resumes on the next one.
        for (int i = 0; i < 60; i++)
        {
            stage.Tick(Keys.LEFT | Keys.JUMP | Keys.DASH);
            Assert.Equal(held, (player.Origin, player.Velocity, player.TechniqueSnapshot.ShoryukenAction));
        }
        stage.Tick(Keys.LEFT);
        Check(Phase.Diagonal, 109, 1411, 2035);
        Assert.Equal(held.Origin + player.Velocity, player.Origin);
        bool rising = false, falling = false, landing = false;
        for (int i = 0; i < 110 && player.Shoryukening; i++)
        {
            stage.Tick(Keys.LEFT);
            Assert.True(player.InputLocked);
            var state = player.TechniqueSnapshot;
            rising |= state.ShoryukenAction?.Phase == Phase.Rise && state.ShoryukenImage == 109;
            falling |= state.ShoryukenAction?.Phase == Phase.Fall && state.ShoryukenImage == 110;
            landing |= state.ShoryukenAction?.Phase == Phase.Land && state.ShoryukenImage == 111 && player.Landed;
        }
        Assert.True(rising && falling && landing);
        Assert.True(player.Standing && player.Landed && !player.Shoryukening);
        var dialogue = Assert.Single(game.Entities.OfType<X2CapsuleDialogueHUD>());
        Assert.Equal(0x39, dialogue.InitialMessageId);
        Assert.False(boss.Exploding);
        Assert.False(game.ShoryukenWeaponActive);

        void Check(Phase phase, int image, int vx, int vy)
        {
            var snapshot = player.TechniqueSnapshot;
            Assert.Equal(phase, snapshot.ShoryukenAction?.Phase);
            Assert.Equal(image, snapshot.ShoryukenImage);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy)), player.Velocity);
        }
    }
}
