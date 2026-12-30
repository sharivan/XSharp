using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2QuartzStageTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ASharedPelletReachesTheNewSatelliteOnlyOnDepletion(bool lethal)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(6, 1);
        var game = stage.Game;
        game.StageSize = (256, 224);
        var x = game.Player;
        for (int tick = 0; tick <= 444; tick++)
            stage.Tick(tick < 440 ? Keys.RIGHT : Keys.RIGHT | Keys.JUMP);

        var core = Assert.Single(game.Entities.OfType<MagnaQuartz>());
        var drone = Assert.Single(game.Entities.OfType<QuartzSatellite>());
        Assert.True(drone.ControllerPriority > core.ControllerPriority);
        Assert.Equal(1279, core.NextAttack);
        Assert.Equal(new Vector(2994, 910), drone.PixelOrigin);
        Assert.True(drone.Visible);

        // Prepare the overlap used by test_x2_quartz_contact.py. Keep the
        // jump, gun attachment, slot allocation and both scans in the game.
        if (lethal) core.Health = 1;
        x.Origin = (2966, x.Origin.Y);
        stage.Tick(Keys.RIGHT | Keys.JUMP | Keys.SHOT);
        var pellet = Assert.Single(game.Entities.OfType<BusterLemon>());
        Assert.Equal(new Vector(2967, 916), x.PixelOrigin);
        Assert.Equal(new Vector(2992, 908), pellet.PixelOrigin);
        Assert.Equal((byte?)4, pellet.X2LaunchPose);
        Assert.Equal(new Vector(2998, 913), drone.PixelOrigin);
        Assert.Equal(127, drone.Health.Floor());
        Assert.Equal(0, drone.Signal);
        Assert.Equal(lethal ? 0 : 19, core.Health.Floor());
        Assert.Equal(lethal ? QuartzPhase.Defeat : QuartzPhase.Reaction, core.Phase);
        Assert.Equal(lethal ? 4 : 8, pellet.X2OriginalState!.Value.Routine);
        Assert.False(pellet.X2OriginalState.Value.CanDamage);

        stage.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.Equal(new Vector(3001, 915), drone.PixelOrigin);
        Assert.Equal(lethal ? 1 : 0, drone.Signal);
        if (!lethal)
        {
            Assert.False(pellet.Alive && !pellet.MarkedToRemove);
            return;
        }

        Assert.Equal(2, pellet.X2OriginalState!.Value.Routine);
        Assert.Equal(new Vector(2992, 908), pellet.PixelOrigin);
        Assert.Equal(new Vector(-4, -3), pellet.Velocity);
        for (int i = 1; i <= 3; i++)
        {
            stage.Tick(Keys.RIGHT | Keys.JUMP);
            Assert.Equal(new Vector(2992 - 4 * i, 908 - 3 * i), pellet.PixelOrigin);
            Assert.Equal(new Vector(3001, 915), drone.PixelOrigin);
            Assert.Equal(127, drone.Health.Floor());
        }
    }
}
