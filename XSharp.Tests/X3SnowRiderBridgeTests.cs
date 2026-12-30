using XSharp.Engine;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3SnowRiderBridgeTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheFirstBridgePilotEntersOnFootAndShootsFromTheLedge(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX3(2, 0, levelTest: true);
        var game = stage.Game;
        var player = game.Player;
        for (int i = 0; i < 400 && !(player.Alive && !player.PlayerSpawning && player.Landed && !player.InputLocked); i++)
            stage.Tick();
        Assert.True(player.Alive && player.Landed && !player.InputLocked);

        // Start before the camera reaches the admission column. Jumping
        // straight to the reported view would skip the column starting at 4160.
        var pilot = Assert.Single(game.Entities.OfType<SnowRiderPilot>(), p => p.Origin == new Vector(4184, 878));
        Assert.False(pilot.Alive);
        player.Invincible = true;
        game.NoCameraConstraints = true;
        player.Origin = (3984, 927);
        var camera = game.Camera;
        camera.SetOrigin((3984, 880), false);

        for (int i = 0; i <= 221; i++)
        {
            int x = player.PixelOrigin.X.Floor();
            var keys = x < 4092 ? Keys.RIGHT : Keys.NONE;
            if (x is >= 4046 and < 4076 || i is >= 89 and <= 110) keys |= Keys.JUMP;
            if (i == 130)
            {
                // Align the view for the terrain check after the wall jump.
                camera.FocusOn = null!;
                camera.SetOrigin((4090, 880), false);
            }
            stage.Tick(keys);
            if (i == 42) Assert.Equal(3904, camera.Left.Floor());
            if (i < 43) continue;
            Assert.True(pilot.Alive);
            Assert.Equal(i - 42, pilot.ControllerAge);
            Assert.Equal(new Vector(4184, 878), pilot.PixelOrigin);
            Assert.False(pilot.Ejected);
            Assert.Equal(2, (int)pilot.Subtype);
            Assert.DoesNotContain(game.Entities.OfType<SnowRider>(), bike => bike.Alive);

            if (i == 130)
            {
                Assert.Equal(new Vector(3962, 752), camera.LeftTop);
                Assert.Equal(new Vector(4092, 879), player.PixelOrigin);
                Assert.True(player.Landed);
            }

            if (pilot.ControllerAge is 76 or 77 or 177 or 178)
            {
                Assert.Equal(13, pilot.CurrentAnimation.CurrentFrame);
                Assert.DoesNotContain(game.Entities.OfType<SnowRiderPilotBullet>(), b => b.Alive);
            }
            if (pilot.ControllerAge is 78 or 179)
            {
                var shot = Assert.Single(game.Entities.OfType<SnowRiderPilotBullet>(), b => b.Alive);
                Assert.Equal(new Vector(4159, 874), shot.PixelOrigin);
                Assert.Equal(new Vector(-3, 0), shot.LaunchVelocity);
            }
        }
    }
}
