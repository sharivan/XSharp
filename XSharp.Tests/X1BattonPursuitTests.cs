using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 14)]
    [InlineData(true, 15)]
    public void X1BattonPursuitSamplesTheLandingStepBeforeFloorPushout(bool earlyMotion, byte sector)
    {
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        engine.UpdatePlayerPhysicsBeforeActors = earlyMotion;
        engine.World.ForegroundLayout.AddMap((128, 160), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(engine.PlayerPhysics);
        player.Fall();

        // Translate the measured positions by whole tiles. The next step
        // crosses the 3/8 sector boundary only if we use the snapped Y.
        var speed = FixedSingle.FromSubpixels(376);
        player.Origin = new Vector(FixedSingle.FromSubpixels(35016), FixedSingle.FromSubpixels(36559));
        player.SetAirSpeed(speed);
        player.Velocity = (speed, FixedSingle.FromSubpixels(1408));
        player.ClearFloorContact();
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        player.Tick(Keys.RIGHT);

        var settled = new Vector(138.25, 143.55859375);
        var integrated = settled + (0, 5);
        Assert.Equal(settled, player.Origin);
        Assert.Equal(integrated, player.RequestedPhysicsOrigin);
        var aim = player.X1PursuitTarget;
        Assert.Equal(earlyMotion ? integrated : settled, aim);
        Assert.Equal(sector, NativeAim32.SelectX1(110, 69, (ushort)aim.X.Floor(), (ushort)aim.Y.Floor()));

        // Reading the previous phase must not move the player or persist
        // after the next grounded visit.
        Assert.Equal(settled, player.Origin);
        player.Tick(Keys.RIGHT);
        Assert.Equal(player.Origin, player.X1PursuitTarget);
    }
}
