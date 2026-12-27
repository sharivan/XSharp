using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void MovieStartupWaitsForX2TeleportLandingWithoutUsingMovieInput()
    {
        // X2 greenhouse checkpoint, translated to camera-local coordinates.
        // The beam spawns at (128,0), above solid tiles beginning at y=176.
        for (int x = 112; x <= 144; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 176), CollisionData.SOLID);
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        Probe player = engine.Entities.Create<Probe>(new { Origin = new Vector(128, 0) });
        player.Prepare(engine.PlayerPhysics);
        player.Origin = (128, 0);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.BeginTeleport(18);
        int ticks = 0;
        Mock.Get(engine).Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            Assert.False(player.Standing);
            Assert.Equal(DemoMode.Idle, engine.Demo.Mode);
            player.Tick(Keys.NONE, true);
            ticks++;
            return false;
        });

        MovieSceneTrace.WaitForStand(engine, 60);
        Assert.True(player.Standing);
        Assert.True(player.Landed);
        Assert.Equal(new Vector(128, 159), player.Origin);
        Assert.InRange(ticks, 21, 60);
        Assert.Equal(0, engine.Demo.Position);
        int startupTicks = ticks;
        MovieSceneTrace.WaitForStand(engine, 0);
        Assert.Equal(startupTicks, ticks);
    }
}
