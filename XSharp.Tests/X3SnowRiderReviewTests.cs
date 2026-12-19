using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SnowRider StartSnowRider(int playerX = 150)
    {
        Prepare(typeof(SnowRider));
        Floor();
        Target().Origin = (playerX, 100);
        return (SnowRider) Spawn(typeof(SnowRider));
    }

    private static void StepSnowRider(Sprite sprite, int count = 1)
    {
        for (int tick = 0; tick < count; tick++)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    [Theory]
    [InlineData(100, 112, 96, 1, 1)]
    [InlineData(150, 112, 112, 2, 1)]
    [InlineData(50, 64, 96, 3, -1)]
    [InlineData(50, 64, 112, 1, -1)]
    public void X3SnowRiderChecksBothForwardCellsAfterMoving(int playerX, int mapX, int mapY, int data, int sign)
    {
        var rider = StartSnowRider(playerX);
        engine.World.ForegroundLayout.AddMap((mapX, mapY), (CollisionData) data);
        Assert.False(rider.UsesGenericController);
        Assert.Equal(0, rider.CurrentAnimation.CurrentFrame);
        StepSnowRider(rider);
        Assert.Equal(new Vector(100 + FixedSingle.FromSubpixels(sign * 0x280), 100), rider.Origin);
        Assert.Equal(0, rider.CurrentAnimation.CurrentFrame);
        StepSnowRider(rider);
        Assert.Equal(new Vector(100 + sign * 5, 100), rider.Origin);
        Assert.Equal(1, rider.CurrentAnimation.CurrentFrame);
        StepSnowRider(rider, 2);
        Assert.Equal(0, rider.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void X3SnowRiderWaitsForSignedUnderflowThenIntegratesBeforeAccelerating()
    {
        var rider = StartSnowRider();
        // Both probes miss even though the lower cell has bit 2 set.
        engine.World.ForegroundLayout.AddMap((112, 112), (CollisionData) 4);
        StepSnowRider(rider);
        Vector edge = new(102.5, 100);
        Assert.Equal(edge, rider.Origin);
        StepSnowRider(rider, 128);
        Assert.Equal(edge, rider.Origin);
        Assert.Equal(Direction.RIGHT, rider.Direction);
        Assert.Equal(new Vector(2.5, 0), rider.Velocity);
        StepSnowRider(rider);
        Assert.Equal(Direction.LEFT, rider.Direction);
        Assert.Equal(Vector.NULL_VECTOR, rider.Velocity);
        StepSnowRider(rider);
        Assert.Equal(edge, rider.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-16), 0), rider.Velocity);
        StepSnowRider(rider, 39);
        Assert.Equal(new Vector(53.75, 100), rider.Origin);
        Assert.Equal(new Vector(-2.5, 0), rider.Velocity);
        // Full speed gets one final acceleration-state move before the two probes resume.
        StepSnowRider(rider, 3);
        Assert.Equal(new Vector(48.75, 100), rider.Origin);
        Assert.Equal(173, rider.ControllerAge);
    }

    [Theory]
    [InlineData(150, 70, -2)]
    [InlineData(50, 129, 2)]
    public void X3SnowRiderFiresBackwardsEvery48TicksIncludingDuringTheStop(int targetX, int muzzle, int dx)
    {
        var rider = StartSnowRider(targetX);
        StepSnowRider(rider, 47);
        Assert.Empty(engine.Entities.OfType<SnowRiderPellet>());
        StepSnowRider(rider);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        pellet.NotifySpawn();
        pellet.PostSpawn();
        Assert.Equal(new Vector(muzzle, 92), pellet.Origin);
        Assert.Equal(new Vector(dx, -4), pellet.Velocity);
        Assert.Equal(2, pellet.CurrentAnimation.CurrentFrame);
        StepSnowRider(pellet);
        Assert.Equal(new Vector(muzzle + dx, 88.25), pellet.Origin);
        Assert.Equal(new Vector(dx, -3.75), pellet.Velocity);
        StepSnowRider(rider, 47);
        Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        StepSnowRider(rider);
        Assert.Equal(2, engine.Entities.OfType<SnowRiderPellet>().Count());
    }

    [Theory]
    [InlineData(335, false)]
    [InlineData(336, true)]
    public void X3SnowRiderChecksPlayerRangeBeyondTheCameraWithoutEjecting(int separation, bool retired)
    {
        var rider = StartSnowRider();
        rider.Origin = (150 + separation, 100);
        StepSnowRider(rider);
        Assert.Equal(retired, rider.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<SnowRiderPilot>());
    }

    [Theory]
    [InlineData(287, false)]
    [InlineData(288, true)]
    public void X3SnowRiderPelletRetiresAtTheOuterCameraBoundary(int x, bool retired)
    {
        var rider = StartSnowRider();
        StepSnowRider(rider, 48);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        pellet.NotifySpawn();
        pellet.PostSpawn();
        pellet.Origin = (engine.Camera.Left + x, 100);
        StepSnowRider(pellet);
        Assert.Equal(retired, pellet.MarkedToRemove);
        Assert.Equal(0, pellet.ContactDamage.Floor());
    }

    [Fact]
    public void X3SnowRiderEjectsOnlyOnePilotAtVehicleBreak()
    {
        Prepare(typeof(SnowRiderPilot));
        PrepareEnemyExplosion();
        var rider = StartSnowRider();
        rider.SmallHealthDropOdd = rider.SmallAmmoDropOdd = 0;
        rider.NothingDropOdd = 100;
        StepSnowRider(rider);
        Vector position = rider.Origin;
        rider.Break();
        var pilot = Assert.Single(engine.Entities.OfType<SnowRiderPilot>());
        Assert.True(pilot.Ejected);
        Assert.Equal(position, pilot.Origin);
        Assert.True(rider.MarkedToRemove);
    }
}
