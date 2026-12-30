using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Bosses.X2.MorphMothControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2MorphMothRematchTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheCocoonLocksTheLowerScreenAndWingsReleaseOnlyTheCeiling(bool native)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: native);
        var game = stage.Game;
        stage.LoadX2(12, 1, levelTest: true);
        for (int i = 0; i < 330; i++) stage.Tick();
        Assert.True(game.TryReloadRoom(2));

        var lower = new Box(1024, 1280, 256, 224);
        var opened = new Box(1024, 1024, 256, 480);
        bool split = false, wings = false;
        int flight = 0, jump = -1;
        bool wall = false;
        for (int t = 0; t < 1000; t++)
        {
            var boss = game.Boss as MorphMoth;
            if (boss?.Control.State == Phase.StartSwing)
            {
                game.Player.Invincible = true;
                jump = 0;
                // Shorten the damage phase. The controller still lifts
                // the cocoon, opens the roof and loads its wing child.
                typeof(MorphMothControl).GetProperty(nameof(MorphMothControl.Health))!.SetValue(boss.Control, (byte)11);
            }
            stage.Tick(jump is >= 2 and < 92 ? Keys.LEFT | Keys.JUMP : Keys.NONE);
            if (jump >= 0) jump++;
            wall |= game.Player.WallSliding && !wings;
            split |= boss?.Control.State == Phase.Split;
            wings |= boss?.Control.State == Phase.StartFlight;
            Assert.Equal(wings ? opened : lower, X2BossRoom.Requested);
            Assert.Equal(1024, game.Camera.Left.Floor());
            if (!wings)
            {
                Assert.Equal(lower.LeftTop, game.Camera.LeftTop);
                continue;
            }
            Assert.True(split && boss!.Control.Adult);
            Assert.InRange(game.Camera.Top.Floor(), 1024, 1280);
            if (++flight == 120) break;
        }
        Assert.True(wall);
        Assert.Equal(120, flight);
    }
}
